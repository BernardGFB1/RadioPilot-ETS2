using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using System.IO.MemoryMappedFiles;
using System.Threading.Tasks;

namespace RadioPilot {
    static class Native {
        const string Dll = @"files\WheelAudio.dll";
        [DllImport(Dll)] internal static extern int Scan();
        [DllImport(Dll, CharSet=CharSet.Unicode, ExactSpelling=true)]
        internal static extern void Info(int index, out Guid instance, out Guid product, StringBuilder name);
        [DllImport(Dll)] internal static extern int Connect(IntPtr window, ref Guid instance);
        [DllImport(Dll)] internal static extern void Disconnect();
        [DllImport(Dll)] internal static extern int ReadWheel([Out] byte[] buttons, [Out] uint[] hats);
        [DllImport(Dll)] internal static extern int GameActive();
        [DllImport(Dll, CharSet=CharSet.Unicode, ExactSpelling=true)]
        internal static extern int Mixer(string file, int delta, out int muted);
    }

    class Device {
        public Guid Id, Product;
        public string Name;
        public override string ToString() => Name;
        public static List<Device> Scan() {
            int count = Native.Scan();
            if (count < 0) throw new IOException(L.NoDirect);
            var list = new List<Device>();
            for (int i=0; i<count; i++) {
                var name = new StringBuilder(260);
                var d = new Device();
                Native.Info(i, out d.Id, out d.Product, name);
                d.Name = name.ToString();
                list.Add(d);
            }
            return list;
        }
    }

    enum Cmd { Previous, Next, Play, Down, Up }
    sealed class RadioPlugin : IDisposable {
        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr handle, out uint pid);
        [DllImport("kernel32.dll")] static extern long GetTickCount64();
        MemoryMappedFile map;
        MemoryMappedViewAccessor link;
        uint owner;
        long lastRequest;
        public bool Connected => link!=null;
        public bool Music => link!=null && link.ReadInt64(40)==1;
        public bool Stopped => link==null || link.ReadInt64(0)==0;
        public bool Alive => link!=null && link.ReadInt64(0)>0 && GetTickCount64()-link.ReadInt64(0)<1000;
        public void KeepAlive() { link?.Write(24,GetTickCount64()); }
        public void Dispose() {
            link?.Write(24,0L);
            link?.Dispose(); link=null;
            map?.Dispose(); map=null;
        }
        public static uint GamePid() {
            uint pid;
            GetWindowThreadProcessId(GetForegroundWindow(),out pid);
            return Native.GameActive()==0 ? 0 : pid;
        }
        public async Task<bool> SendTo(uint pid, int command) {
            if (pid==0) return false;
            try {
                if (owner!=pid || !Alive) {
                    Dispose();
                    owner=pid;
                    map=MemoryMappedFile.OpenExisting(@"Local\RadioPilot_ETS2_radio_v2_"+pid);
                    link=map.CreateViewAccessor(0,48);
                }
                if (!Alive) { Dispose(); return false; }
                var current=link;
                KeepAlive();
                long stamp=Math.Max(lastRequest+1,GetTickCount64());
                lastRequest=stamp;
                current.Write(32,(long)command);
                System.Threading.Thread.MemoryBarrier();
                current.Write(8,stamp);
                for(int i=0;i<50;i++) {
                    await Task.Delay(20);
                    if (current!=link) return false;
                    if (current.ReadInt64(16)==stamp) return command==2 || Music==(command==1);
                }
            } catch (IOException) {} catch (UnauthorizedAccessException) {}
            Dispose();
            return false;
        }
    }

    public class Settings {
        public string Language;
        public int Player, Step = 5;
        public bool OnlyGame, Overlay = true;
        public Guid Instance, Product;
        public int[] Bindings = { -1, -1, -1, -1, -1 };
        public bool Imported;
        [XmlIgnore] public bool Split;
        public bool Installed;
        public string ProfilePath, GameDirectory;
        public List<SourceButton> Sources=new List<SourceButton>();
        [XmlIgnore] internal Layout LayoutInUse;
        public void Remember(int key) {
            Sources.RemoveAll(x=>x.Profile==ProfilePath && x.Controller==Instance);
            Sources.Add(new SourceButton{Profile=ProfilePath,Controller=Instance,Key=key});
            Bindings[2]=key;
        }
        internal void Select(Layout layout) {
            LayoutInUse=layout;
            int preferred=Sources.FirstOrDefault(x=>x.Profile==ProfilePath && x.Controller==layout.Id)?.Key??-1;
            Instance=layout.Id;
            Product=layout.Product;
            Bindings=(int[])layout.Keys.Clone();
            Split=Installed=layout.Protected;
            if (layout.Ready) Bindings[2]=layout.FreeButton(preferred);
            Imported=true;
        }
        public void Bind(int action, int key) {
            for (int i=0; i<Bindings.Length; i++)
                if (Bindings[i] == key) Bindings[i] = -1;
            Bindings[action] = key;
        }

        public static Settings Load(string path) {
            using (var stream = File.OpenRead(path)) {
                var s = (Settings)new XmlSerializer(typeof(Settings)).Deserialize(stream);
                if (s.Player < 0 || s.Player > 1 || !new[]{2,5,10}.Contains(s.Step)
                    || s.Bindings == null || s.Bindings.Length != 5
                    || s.Bindings.Any(k => k < -1 || k >= 144)
                    || s.Bindings.Where(k => k >= 0).GroupBy(k => k).Any(g => g.Count()>1))
                    throw new InvalidDataException();
                return s;
            }
        }
        public void Save(string path) {
            var temp = path+".tmp";
            using (var stream = File.Create(temp)) new XmlSerializer(typeof(Settings)).Serialize(stream, this);
            if (File.Exists(path)) File.Replace(temp, path, null);
            else File.Move(temp, path);
        }
        public static string LatestProfile() => Profiles.All().FirstOrDefault();
        public int Import(string data) {
            var choice=Layout.Parse(data).FirstOrDefault();
            if (choice==null || choice.Count==0) return 0;
            Select(choice);
            return Bindings.Count(k=>k>=0);
        }
    }

    class Wheel {
        public readonly byte[] Buttons = new byte[128];
        public readonly uint[] Hats = new uint[4];
        readonly bool[] previous = new bool[144];
        readonly long[] repeat = new long[144];
        bool first = true;
        bool armed, held;
        long pressedAt;
        public void Reset() { first=true; armed=held=false; }
        public void SplitTick(long now, Settings s, bool enabled, bool music, Action<Cmd> send, Action change, Action correct) {
            bool button=Down(s.Bindings[2]);
            bool other=Down(s.Bindings[0])||Down(s.Bindings[1])||Down(s.Bindings[3])||Down(s.Bindings[4]);
            if (first || !enabled || other) {
                armed=false;
            } else {
                if (button && !held) { pressedAt=now; armed=true; }
                if (!button && held && armed) {
                    armed=false;
                    if (now-pressedAt<600) change();
                    else if (music && now-pressedAt<1700) send(Cmd.Play);
                    else correct();
                }
            }
            held=button;
            Tick(now,s,enabled && music,false,null,cmd=>{ if (cmd!=Cmd.Play) send(cmd); });
        }
        public bool Down(int key) => key>=0 && key<144 && (key<128?(Buttons[key]&128)!=0:Hats[(key-128)/4]==(key%4)*9000);
        public static string Label(int k) => k < 0 ? L.Assign :
            k < 128 ? L.Button+(k+1) : L.Hat+(1+(k-128)/4)+"   "+new[]{"↑","→","↓","←"}[k%4];

        // Suppress diagonals, initial held keys and repeats after focus changes.
        public void Tick(long now, Settings s, bool enabled, bool learning, Action<int> learn, Action<Cmd> send) {
            for (int k=0; k<144; k++) {
                bool down=Down(k);
                bool pressed = !first && !previous[k] && down;
                previous[k] = down;
                if (!down || first || !enabled || learning) repeat[k] = 0;
                if (learning && pressed) {
                    learn(k);
                    first = true;
                    return;
                }
                if (!enabled || learning || !down || first) continue;
                int idx = Array.IndexOf(s.Bindings,k);
                if (idx == -1) continue;
                var cmd = (Cmd)idx;
                if (pressed || (repeat[k] != 0 && now >= repeat[k])) {
                    send(cmd);
                    if (cmd == Cmd.Up || cmd == Cmd.Down) repeat[k] = now + (pressed ? 430 : 145);
                }
            }
            first = false;
        }
    }
}
