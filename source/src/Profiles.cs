using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace RadioPilot {
    public class SourceButton {
        public string Profile;
        public Guid Controller;
        public int Key;
    }

    // Only top-level alternatives in the four radio mixes may be wrapped.
    // Unknown expressions are left alone, never interpreted as simple buttons.
    internal class Layout {
        public Guid Id,Product;
        public string Alias;
        public int[] Keys={-1,-1,-1,-1,-1};
        public HashSet<int> Busy=new HashSet<int>();
        Func<string> problem;
        public string Problem => problem?.Invoke();
        public int Count => Keys.Count(k=>k>=0);
        public bool Ready => Problem==null && Missing==0;
        public int Missing => new[]{0,1,3,4}.Count(i=>Keys[i]<0);
        public bool Protected => parts.Count==4 && parts.All(p=>p.Guarded);
        readonly Dictionary<int,int> insertAt=new Dictionary<int,int>();
        public bool CanAdd(int action) => Problem==null && insertAt.ContainsKey(action);
        public bool TryAdd(int action,int key) {
            if (!CanAdd(action) || key<0 || key>=144 || Busy.Contains(key)) return false;
            Busy.Remove(Keys[action]);
            Keys[action]=key;
            Busy.Add(key);
            return true;
        }
        public static string Input(int k) => k<128?"b"+(k+1):
            "pov"+(1+(k-128)/4)+"_"+new[]{"up","right","down","left"}[k%4];
        internal static readonly string[] Names={"radioprev","radionext","radiotoggle","radiodown","radioup"};
        const string KeyPattern=@"(?:b(?:[1-9]\d{0,2})|pov[1-4]_(?:up|right|down|left))";
        const string Prefix=@"modifier\s*\(\s*!\s*\(\s*semantical\.radiotoggle\?0\s*\)\s*,\s*";
        class Part { public int Start; public string Original, Input; public bool Guarded, Added; }
        readonly List<Part> parts=new List<Part>();
        string text;
        public bool SameDocument(string value) => text==value;
        public static bool HasGuards(string value) => Regex.IsMatch(value,Prefix);
        static int Index(string key) {
            if (key[0]=='b') { int i=int.Parse(key.Substring(1)); return i<=128?i-1:-1; }
            return 128+(key[3]-'1')*4+Array.IndexOf(new[]{"up","right","down","left"},key.Substring(5));
        }
        public static List<Layout> Parse(string data) {
            var list=new List<Layout>();
            foreach (Match d in Regex.Matches(data,@"\bdevice\s+(joy\d*)\s+\x60di8\.'\{([0-9A-Fa-f-]+)\}\|\{([0-9A-Fa-f-]+)\}'\x60")) {
                var layout=new Layout{Alias=d.Groups[1].Value,text=data};
                if (!Guid.TryParse(d.Groups[2].Value,out layout.Id) || !Guid.TryParse(d.Groups[3].Value,out layout.Product)) continue;
                layout.Read();
                list.Add(layout);
            }
            return list.OrderByDescending(x=>x.Protected).ThenByDescending(x=>x.Ready).ThenByDescending(x=>x.Count).ToList();
        }
        void Read() {
            string token=@"\b"+Alias+@"\.("+KeyPattern+@")\b";
            foreach (Match k in Regex.Matches(text,token)) Busy.Add(Index(k.Groups[1].Value));
            var plain=new Regex("^"+token+@"(?:\?0)?$");
            var guarded=new Regex("^"+Prefix+"("+token+@"(?:\?0)?)\s*\)$");
            for (int i=0;i<Names.Length;i++) {
                var lines=Regex.Matches(text,@"\bmix\s+"+Names[i]+@"\s+\x60([^\x60\r\n]*)\x60");
                if (lines.Count!=1) {
                    if (i!=2) problem=()=>L.UnknownRadio;
                    continue;
                }
                var body=lines[0].Groups[1];
                foreach (Match item in Regex.Matches(body.Value,@"[^|]+")) {
                    string value=item.Value.Trim();
                    // RadioPilot-added alternatives use a separate outer pair of
                    // brackets and full OR. Undo only removes those alternatives.
                    int start=body.Index+item.Index+item.Value.IndexOf(value,StringComparison.Ordinal);
                    bool added=value.StartsWith("(modifier(") && value.EndsWith("))") &&
                        start>=body.Index+4 && text.Substring(start-4,4)==" || ";
                    Match match=guarded.Match(added?value.Substring(1,value.Length-2):value);
                    bool wrapped=match.Success;
                    if (!wrapped) match=plain.Match(value);
                    if (!match.Success) {
                        if (i!=2 && Regex.IsMatch(value,token)) problem=()=>L.Complex;
                        continue;
                    }
                    int key=Index(match.Groups[wrapped?2:1].Value);
                    if (key<0 || Keys[i]!=-1 || Keys.Contains(key)) {
                        problem=()=>L.Unique;
                        continue;
                    }
                    Keys[i]=key;
                    if (i!=2) parts.Add(new Part{Start=added?start-4:start, Added=added,
                        Guarded=wrapped, Original=added?" || "+value:value, Input=wrapped?match.Groups[1].Value:value});
                }
                if (i!=2 && Keys[i]<0) {
                    if (!Regex.IsMatch(body.Value,@"^(?:(?:unbound|keyboard\.\w+|semantical\.\w+|joy\d*\."+KeyPattern+@")(?:\?0)?(?:\s*\|{1,2}\s*|$))+$"))
                        problem=()=>L.CustomRadio;
                    else insertAt[i]=body.Index+body.Length;
                }
            }
            // A second use may trigger e.g. a turn signal or horn while changing tracks.
            foreach (var p in parts)
                if (Regex.Matches(text,@"\b"+Regex.Escape(p.Input.Split('?')[0])+@"\b").Count!=1)
                    problem=()=>L.Conflict;
        }
        public int FreeButton(int preferred) {
            if (preferred>=0 && preferred<128 && !Busy.Contains(preferred)) return preferred;
            return Enumerable.Range(0,128).Where(i=>!Busy.Contains(i)).DefaultIfEmpty(-1).First();
        }
        public string Rewrite(bool undo) {
            if (!Ready && !(undo && Protected)) throw new InvalidDataException(Problem??L.Incomplete);
            if (!undo && !Regex.IsMatch(text,@"\bmix\s+radiotoggle\s+\x60[^\x60]*\bsemantical\.radiotoggle\?0\b"))
                throw new InvalidDataException(L.Unsupported);
            string result=text;
            var edits=new List<Part>(parts);
            if (!undo) foreach(var kv in insertAt)
                edits.Add(new Part{Start=kv.Value,Original="",Added=true,Input=Alias+"."+Input(Keys[kv.Key])+"?0"});
            foreach (var p in edits.OrderByDescending(x=>x.Start)) {
                if (p.Guarded!=undo) continue;
                string guard="modifier(!(semantical.radiotoggle?0), "+p.Input+")";
                string replace=undo?(p.Added?"":p.Input):(p.Added?" || ("+guard+")":guard);
                result=result.Remove(p.Start,p.Original.Length).Insert(p.Start,replace);
            }
            return result;
        }
    }

    internal static class Profiles {
        public static readonly string Home=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),"Euro Truck Simulator 2");
        public static string[] All() {
            return new[]{"steam_profiles","profiles"}.Select(p=>Path.Combine(Home,p))
                .Where(Directory.Exists).SelectMany(p=>Directory.GetDirectories(p))
                .Select(p=>Path.Combine(p,"controls.sii")).Where(File.Exists)
                .OrderByDescending(File.GetLastWriteTimeUtc).ToArray();
        }
        public static string Name(string path) {
            if (string.IsNullOrEmpty(path)) return L.ChooseProfile;
            var dir=new FileInfo(path).Directory;
            string name=dir.Name;
            if (Regex.IsMatch(name,@"^(?:[0-9A-Fa-f]{2})+$")) {
                try {
                    byte[] data=Enumerable.Range(0,name.Length/2).Select(i=>Convert.ToByte(name.Substring(i*2,2),16)).ToArray();
                    var decoded=new UTF8Encoding(false,true).GetString(data);
                    if (!decoded.Any(char.IsControl)) name=decoded;
                } catch (DecoderFallbackException) {}
            }
            return name+"  ·  "+(dir.Parent.Name=="steam_profiles"?"Steam":L.Local);
        }
        public static string GameBin() {
            try {
                using(var fs=new FileStream(Path.Combine(Home,"game.log.txt"),FileMode.Open,FileAccess.Read,FileShare.ReadWrite))
                using(var input=new StreamReader(fs)) {
                    string line;
                    while ((line=input.ReadLine())!=null) {
                        var m=Regex.Match(line,@"Command line:\s*""?(.+?[\\/]win_x64)[\\/]eurotrucks2\.exe",RegexOptions.IgnoreCase);
                        if (m.Success && File.Exists(Path.Combine(m.Groups[1].Value,"eurotrucks2.exe"))) return m.Groups[1].Value;
                    }
                }
            } catch(IOException) {} catch(UnauthorizedAccessException) {}
            return null;
        }
        public static string Plugin(string bin) => Path.Combine(bin,"plugins","RadioPilotInput.dll");
        public static bool Running => Process.GetProcessesByName("eurotrucks2").Length!=0;
        // Byte-preserving conversion even with non-ASCII comments or UTF-8 BOM.
        static readonly Encoding bytes=Encoding.GetEncoding(28591);
        public static string Read(string path) => bytes.GetString(File.ReadAllBytes(path));
        public static string Apply(string file,Layout layout,string bin,string dll,bool undo,IEnumerable<string> profiles,Func<bool> gameRunning=null) {
            if (gameRunning==null) gameRunning=()=>Running;
            if (gameRunning()) throw new InvalidOperationException(L.CloseGame);
            if (!File.Exists(Path.Combine(bin,"eurotrucks2.exe")) || Path.GetFileName(file)!="controls.sii")
                throw new InvalidDataException(L.VerifyPaths);
            var before=Read(file);
            var controller=layout.Id;
            if (!layout.SameDocument(before)) throw new IOException(L.Changed);
            var after=layout.Rewrite(undo);
            if (Layout.Parse(after).Single(l=>l.Id==controller).Protected==undo)
                throw new InvalidDataException(L.InvalidBindings);
            string target=Plugin(bin);
            var exists=File.Exists(target);
            if (exists && !File.ReadAllBytes(dll).SequenceEqual(File.ReadAllBytes(target)))
                throw new InvalidOperationException(L.OtherVersion);
            bool remove=undo && exists && !Layout.HasGuards(after) &&
                !profiles.Where(p=>!string.Equals(file,p,StringComparison.OrdinalIgnoreCase)).Any(p=>Layout.HasGuards(Read(p)));
            string backup=file+".RadioPilot."+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff")+".bak";
            string temp=file+"."+Guid.NewGuid().ToString("N")+".tmp";
            bool added=false;
            try {
                if (!undo && !exists) {
                    Directory.CreateDirectory(Path.GetDirectoryName(target));
                    File.Copy(dll,target,false);
                    added=true;
                }
                if (before!=after) {
                    File.WriteAllBytes(temp,bytes.GetBytes(after));
                    if (Read(file)!=before || gameRunning()) throw new IOException(L.Retry);
                    File.Replace(temp,file,backup);
                }
            } catch { if (added) File.Delete(target); throw; }
            finally { if (File.Exists(temp)) File.Delete(temp); }
            if (remove) File.Delete(target);
            return before==after?null:backup;
        }
    }
}
