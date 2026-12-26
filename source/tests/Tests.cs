using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Media;
using System.Threading.Tasks;
using Windows.Media;
using Windows.Media.Playback;
using Windows.Media.Control;
using RadioPilot;

class Tests {
    static int checks;
    static void Check(bool yes,string message) {
        if (!yes) throw new Exception("FAIL: "+message);
        ++checks;
    }
    static void Logic() {
        string profile = "device joy \x60" + "di8.'{11111111-2222-3333-4444-555555555555}|{C26E046D-0000-0000-0000-504944564944}'\x60\n"+
            "mix radioprev \x60keyboard.pgup?0 | joy.pov1_left?0 | semantical.radioprev?0\x60\n"+
            "mix radionext \x60joy.pov1_right?0\x60\nmix radiotoggle \x60joy.b128?0\x60\n"+
            "mix radioup \x60joy.pov1_up?0\x60\nmix radiodown \x60joy.pov1_down?0\x60";
        var s=new Settings();
        Check(s.Import(profile)==5,"import");
        Check(s.LayoutInUse.Keys.SequenceEqual(new[]{131,129,127,130,128}),"directions");
        Check(s.Bindings[2]!=127,"do not reuse radio toggle for source selection");
        s.Bind(2,127);
        Check(s.Import("")==0 && s.Bindings[0]==131,"safe empty profile");
        var w=new Wheel();
        for(int i=0;i<4;i++) w.Hats[i]=65535;
        List<Cmd> sent=new List<Cmd>();
        Action<long,bool> step=(t,active)=>w.Tick(t,s,active,false,k=>{},sent.Add);
        w.Buttons[127]=128;
        step(0,true); step(50,true);
        Check(sent.Count==0,"ignore held at launch");
        w.Buttons[127]=0; step(100,true);
        w.Buttons[127]=128; step(110,true); step(3000,true);
        Check(sent.SequenceEqual(new[]{Cmd.Play}),"hold play");
        w.Hats[0]=4500; step(3100,true);
        Check(sent.Count==1,"diagonal");
        w.Hats[0]=9000; step(3110,true); step(4100,true);
        Check(sent.Count==2 && sent[1]==Cmd.Next,"single skip");
        w.Hats[0]=0; step(4200,true); step(4300,true); step(4630,true); step(4775,true);
        Check(sent.Count==5 && sent.Skip(2).All(c=>c==Cmd.Up),"volume repeat");
        step(5000,false); step(6000,true);
        Check(sent.Count==5,"cancel repeats on focus loss");
        int learned=-1;
        w.Buttons[8]=128;
        w.Tick(6500,s,true,true,k=>learned=k,sent.Add);
        Check(learned==8 && sent.Count==5,"bind without action");
        s.Bind(1,127);
        Check(s.Bindings[2]<0 && s.Bindings[1]==127,"unique");
        var path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"test-settings.xml");
        s.Save(path); s.Step=10; s.Save(path);
        var copy=Settings.Load(path);
        Check(copy.Step==10 && copy.Instance==s.Instance && copy.Bindings.SequenceEqual(s.Bindings),"settings");
        File.Delete(path);
        Check(Player.Matches(@"C:\Some path\Spotify.exe",0) && Player.Matches("SpotifyAB.SpotifyMusic_zpdnekdrzrea0!Spotify",0),"Spotify");
        Check(Player.Matches("AppleInc.AppleMusic_nzyj5cx40ttqa!App",1),"Apple Music");
        const string appleWin="AppleInc.AppleMusicWin_nzyj5cx40ttqa!App";
        Check(Player.Matches(appleWin,1) && !Player.Matches(appleWin,0),"Apple Music Windows Store");
        Check(!Player.Matches("AppleInc.AppleMusicWinPreview_nzyj5cx40ttqa!App",1)
           && !Player.Matches("AppleInc.AppleTVWin_nzyj5cx40ttqa!App",1),"unrelated Apple apps");
        Check(!Player.Matches("Chrome.exe",0) && !Player.Matches("Spotify.exe",1) && !Player.Matches("mySpotify.exe",0),"isolation");
    }
    static void DualControls() {
        var s=new Settings();
        const string profile="device joy \x60"+"di8.'{11111111-2222-3333-4444-555555555555}|{C26E046D-0000-0000-0000-504944564944}'\x60\n";
        var lines=string.Join("\n",new[]{"prev:left","next:right","down:down","up:up"}.Select(pair=>
            "mix radio"+pair.Split(':')[0]+" \x60modifier(!(semantical.radiotoggle?0), joy.pov1_"+pair.Split(':')[1]+"?0)\x60"));
        Check(s.Import(profile+lines)==5 && s.Split,"installed profile import");
        var w=new Wheel();
        for(int i=0;i<4;i++) w.Hats[i]=65535;
        var actions=new List<Cmd>();
        int changes=0, corrections=0;
        bool music=false;
        Action<long,bool,int> frame=(t,button,pov)=>{
            w.Buttons[0]=(byte)(button?128:0);
            w.Hats[0]=(uint)pov;
            w.SplitTick(t,s,true,music,actions.Add,()=>{ changes++; music=!music; },()=>corrections++);
        };
        const int center=65535;
        frame(0,false,center);
        foreach (int dir in new[]{0,9000,18000,27000}) {
            frame(10,false,dir); frame(20,false,center);
        }
        Check(actions.Count==0,"radio owns POV");
        frame(40,true,center); frame(140,false,center);
        Check(changes==1 && music && actions.Count==0,"one click selects streaming");
        frame(200,false,9000); frame(250,false,9000); frame(300,false,center);
        frame(450,false,27000); frame(700,false,center);
        Check(actions.SequenceEqual(new[]{Cmd.Next,Cmd.Previous}),"no modifier needed");
        frame(750,false,0); frame(1200,false,0); frame(1300,false,center);
        frame(1350,false,18000); frame(1400,false,center);
        Check(actions.Count==5 && actions[2]==Cmd.Up && actions[3]==Cmd.Up && actions[4]==Cmd.Down,"volume repeat");
        frame(1500,true,center); frame(2500,false,center);
        Check(actions.Count==6 && actions.Last()==Cmd.Play && music,"pause without switching");
        frame(2600,true,center); frame(4600,false,center);
        Check(corrections==1 && music,"resync without switching");
        frame(4700,true,center); frame(4800,false,center);
        frame(4900,false,9000); frame(5000,false,center);
        Check(changes==2 && !music && actions.Count==6,"second click restores radio");
        frame(5100,true,center); w.Reset(); frame(5150,false,center);
        Check(changes==2,"disconnect cancels tap");
    }
    static void ProfilesAndButtons() {
        string prefix="device joy \x60"+"di8.'{AAAAAAAA-2222-3333-4444-555555555555}|{AAAAAAAA-2222-3333-4444-555555555555}'\x60\r\n"+
            "device joy2 \x60"+"di8.'{BBBBBBBB-2222-3333-4444-555555555555}|{BBBBBBBB-2222-3333-4444-555555555555}'\x60\r\n"+
            "mix horn \x60joy2.b1?0\x60\r\nmix radiotoggle \x60semantical.radiotoggle?0\x60\r\n";
        string[] names={"radioprev","radionext","radiodown","radioup"};
        string[] keys={"b128","b4","pov3_down","pov3_up"};
        string profile=prefix+string.Join("\r\n",names.Select((name,i)=>"mix "+name+" \x60keyboard.a?0 | joy2."+keys[i]+"?0 | semantical."+name+"?0\x60"));
        var layout=Layout.Parse(profile).First();
        Check(layout.Alias=="joy2" && layout.Ready && !layout.Protected,"second device with mixed button types");
        Check(layout.FreeButton(0)==1,"occupied b1 skipped");
        var patch=layout.Rewrite(false);
        var guarded=Layout.Parse(patch).First();
        Check(guarded.Protected && guarded.Rewrite(false)==patch && guarded.Rewrite(true)==profile,"reversible alternative assignments");
        var s=new Settings{ProfilePath="test"};
        s.Select(guarded);
        Check(s.Bindings.SequenceEqual(new[]{127,3,1,138,136}),"custom inputs parsed");
        s.Remember(18);
        s.Select(guarded);
        Check(s.Bindings[2]==18,"source key survives import");
        var w=new Wheel(); w.Hats[2]=65535;
        int switched=0;
        var commands=new List<Cmd>();
        Action<long> tick=t=>w.SplitTick(t,s,true,true,commands.Add,()=>switched++,()=>{});
        tick(1); w.Buttons[18]=128; tick(2); w.Buttons[18]=0; tick(50);
        w.Hats[2]=18000; tick(70); w.Hats[2]=65535; tick(90); w.Buttons[127]=128; tick(100);
        Check(switched==1 && commands.SequenceEqual(new[]{Cmd.Down,Cmd.Previous}),"source b19, POV3, b128");
        var blank=prefix+string.Join("\r\n",names.Select(name=>"mix "+name+" \x60semantical."+name+"?0\x60"));
        var empty=Layout.Parse(blank).Single(x=>x.Alias=="joy2");
        Check(empty.Missing==4 && !empty.TryAdd(0,0),"missing bindings and conflicts");
        Check(empty.TryAdd(0,131) && !empty.TryAdd(1,131) && empty.TryAdd(1,129)
            && empty.TryAdd(3,130) && empty.TryAdd(4,128) && empty.Ready,"manual input learning");
        var after=Layout.Parse(empty.Rewrite(false)).First();
        Check(after.Protected && after.Rewrite(true)==blank,"added buttons undo");
        Check(!Layout.Parse(profile.Replace("joy2.b4?0","joy2.b128?0")).First().Ready,"duplicate key blocked");
        Check(!Layout.Parse(profile.Replace("joy2.b4?0","joy2.b4?0 & joy2.b5?0")).First().Ready,"complex expressions blocked");
        Check(Profiles.Name(Path.Combine("steam_profiles","44656D6F","controls.sii"))=="Demo  ·  Steam","profile name");
        var dir=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"fixture-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(dir);
        string file=Path.Combine(dir,"controls.sii"), second=Path.Combine(dir,"other.sii"), dll=Path.Combine(dir,"fixture.dll");
        File.WriteAllText(Path.Combine(dir,"eurotrucks2.exe"),"empty");
        File.WriteAllText(dll,"placeholder"); File.WriteAllText(second,patch);
        File.WriteAllText(file,"// ąęść\r\n"+profile,new System.Text.UTF8Encoding(true));
        var original=File.ReadAllBytes(file);
        var install=Layout.Parse(Profiles.Read(file)).First();
        var files=new[]{file,second};
        bool refused=false;
        try {Profiles.Apply(file,install,dir,dll,false,files,()=>true);} catch (InvalidOperationException) {refused=true;}
        Check(refused && !File.Exists(Profiles.Plugin(dir)),"installation blocked while driving");
        var backup=Profiles.Apply(file,install,dir,dll,false,files,()=>false);
        Check(File.Exists(Profiles.Plugin(dir)) && File.ReadAllBytes(backup).SequenceEqual(original),"plugin and exact backup");
        bool stopped=false;
        try {Profiles.Apply(file,install,dir,dll,false,files,()=>false);} catch(IOException) {stopped=true;}
        Check(stopped,"changed profile blocked");
        Profiles.Apply(file,Layout.Parse(Profiles.Read(file)).First(),dir,dll,true,files,()=>false);
        Check(original.SequenceEqual(File.ReadAllBytes(file)) && File.Exists(Profiles.Plugin(dir)),"undo preserves other profile and encoding");
        File.WriteAllText(second,"");
        Profiles.Apply(file,install,dir,dll,false,files,()=>false);
        Profiles.Apply(file,Layout.Parse(Profiles.Read(file)).First(),dir,dll,true,files,()=>false);
        Check(!File.Exists(Profiles.Plugin(dir)),"last profile removes matching plugin");
    }
    static async Task Live() {
        var devices=Device.Scan();
        Console.WriteLine("DirectInput: "+devices.Count+" controller(s)");
        foreach(var d in devices) Console.WriteLine(d.Name);
        var path=Settings.LatestProfile();
        if (path!=null) {
            var s=new Settings();
            Console.WriteLine("ETS2 bindings: "+s.Import(File.ReadAllText(path))+" ["+string.Join(",",s.Bindings)+"]");
            Console.WriteLine("Wheel present: "+devices.Any(d=>d.Id==s.Instance));
        }
        var remote=new Player();
        for(int p=0;p<2;p++) {
            var t=await remote.Now(p);
            var v=await remote.Volume(p,0);
            Console.WriteLine(Player.Names[p]+" session: "+t.Available+", audio: "+(v.Item1>=0));
        }
        int muted;
        Check(Native.Mixer("RadioPilot-no-such-process.exe",5,out muted)==-1,"no global fallback");
        using(var audio=new MemoryStream()) {
            using(var writer=new BinaryWriter(audio,System.Text.Encoding.ASCII,true)) {
                writer.Write("RIFF".ToCharArray()); writer.Write(32036);
                writer.Write("WAVEfmt ".ToCharArray()); writer.Write(16); writer.Write((short)1);
                writer.Write((short)1); writer.Write(16000); writer.Write(32000);
                writer.Write((short)2); writer.Write((short)16); writer.Write("data".ToCharArray());
                writer.Write(32000); writer.Write(new byte[32000]);
            }
            audio.Position=0;
            using(var sound=new SoundPlayer(audio)) {
                sound.PlayLooping();
                await Task.Delay(450);
                int initial=Native.Mixer("Tests.exe",0,out muted);
                Check(initial>=0,"silent mixer session");
                int step=initial>=10?-5:5;
                try {
                    Check(Native.Mixer("Tests.exe",step,out muted)==initial+step,"adjust own silent session");
                    Check(Native.Mixer("Tests.exe",0,out muted)==initial+step,"verify adjustment");
                } finally { Native.Mixer("Tests.exe",-step,out muted); sound.Stop(); }
            }
        }
        Console.WriteLine("Audio mixer OK");
        using(var fake=new MediaPlayer()) {
            fake.CommandManager.IsEnabled=false;
            var control=fake.SystemMediaTransportControls;
            string marker="RadioPilot test "+Guid.NewGuid();
            var update=control.DisplayUpdater;
            update.Type=MediaPlaybackType.Music;
            update.MusicProperties.Title=marker;
            update.Update();
            control.IsNextEnabled=control.IsPreviousEnabled=control.IsPlayEnabled=control.IsPauseEnabled=true;
            var received=new List<SystemMediaTransportControlsButton>();
            control.ButtonPressed+=(o,e)=>{lock(received) received.Add(e.Button);};
            control.IsEnabled=true;
            control.PlaybackStatus=MediaPlaybackStatus.Playing;
            var mgr=await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
            for(int i=0;i<12;i++) {
                await Task.Delay(250);
                foreach(var session in mgr.GetSessions()) {
                    if ((await session.TryGetMediaPropertiesAsync()).Title!=marker) continue;
                    Check(await session.TrySkipNextAsync(),"next");
                    Check(await session.TrySkipPreviousAsync(),"prev");
                    Check(await session.TryTogglePlayPauseAsync(),"pause");
                    Check(await Player.SetSessionPlaying(session,false),"source pause");
                    control.PlaybackStatus=MediaPlaybackStatus.Paused;
                    await Task.Delay(250);
                    Check(await Player.SetSessionPlaying(session,true),"source play");
                    await Task.Delay(500);
                    lock (received) {
                        Console.WriteLine("SMTC: "+string.Join(", ",received));
                        Check(received.Contains(SystemMediaTransportControlsButton.Next) &&
                            received.Contains(SystemMediaTransportControlsButton.Previous) &&
                            received.Contains(SystemMediaTransportControlsButton.Play) &&
                            received.Contains(SystemMediaTransportControlsButton.Pause),"receive commands");
                    }
                    control.IsEnabled=false;
                    return;
                }
            }
            throw new Exception("No test SMTC session");
        }
    }
    static async Task<int> Main(string[] args) {
        try {
            if (args.Length==2 && args[0]=="--plugin-test") {
                using(var plugin=new RadioPlugin()) {
                    uint pid=uint.Parse(args[1]);
                    if (!await plugin.SendTo(pid,1) || !plugin.Music) return 1;
                    if (!await plugin.SendTo(pid,2) || !plugin.Music) return 2;
                    if (!await plugin.SendTo(pid,0) || plugin.Music) return 3;
                    return 0;
                }
            }
            Check(L.DefaultFor(new System.Globalization.CultureInfo("pl-PL"))=="pl","Polish Windows");
            Check(L.DefaultFor(new System.Globalization.CultureInfo("en-GB"))=="en","English Windows");
            Check(L.DefaultFor(new System.Globalization.CultureInfo("fr-FR"))=="en","English fallback");
            L.Set("invalid");
            Check(L.Current==L.SystemLanguage,"invalid saved language");
            L.Set("en");
            Check(Wheel.Label(0)=="Button 1","English binding");
            L.Set("pl");
            Check(Wheel.Label(0)=="Przycisk 1","Polish binding");
            L.Set(null);
            Logic();
            DualControls();
            ProfilesAndButtons();
            if (args.Contains("--live")) await Live();
            Console.WriteLine("PASS: "+checks);
            return 0;
        } catch(Exception ex) {Console.WriteLine(ex); return 1;}
    }
}
