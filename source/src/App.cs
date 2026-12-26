using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Input;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Forms = System.Windows.Forms;
using Path = System.IO.Path;

[assembly: System.Runtime.InteropServices.DefaultDllImportSearchPaths(
    System.Runtime.InteropServices.DllImportSearchPath.AssemblyDirectory |
    System.Runtime.InteropServices.DllImportSearchPath.System32)]

namespace RadioPilot {
    partial class App {
        static readonly string root = AppDomain.CurrentDomain.BaseDirectory;
        static readonly string file = Path.Combine(root,"ustawienia.xml");
        static string[] labels => new[] { L.Previous, L.Next, L.PlayerToggle, L.Quieter, L.Louder };
        readonly Window win;
        readonly RadioPlugin plugin = new RadioPlugin();
        readonly TextBlock[] rowLabels=new TextBlock[5];
        bool music, switching;
        string Source => music ? Player.Names[s.Player] : L.Radio;
        readonly Player player = new Player();
        readonly Wheel wheel = new Wheel();
        readonly Settings s;
        readonly Stopwatch clock = Stopwatch.StartNew();
        readonly DispatcherTimer timer = new DispatcherTimer();
        readonly Button[] keys = new Button[5];
        readonly Button[] clearButtons = new Button[5];
        readonly Hud hud = new Hud();
        Forms.NotifyIcon tray;
        IntPtr handle;
        int learning = -1;
        bool connected, reading, game, busy, refreshing, closed;
        long expires, nextScan, nextUpdate, focusCheck, dismiss;
        int pendingVolume;
        List<Device> devices = new List<Device>();
        Device selected;
        T Get<T>(string name) where T:class => (T)win.FindName(name);
        TextBlock Text(string name) => Get<TextBlock>(name);
        Button Btn(string name) => Get<Button>(name);
        CheckBox Check(string name) => Get<CheckBox>(name);
        static Brush Color(string value) => (Brush)new BrushConverter().ConvertFromString(value);
        void Note(string message, int ms = 5000) {
            dismiss = clock.ElapsedMilliseconds + ms;
            Text("Notice").Text = message;
        }
        void DefaultNote() {
            Note(testing?L.Testing:configuring?
                (linked?L.Linked:L.Setup):
                linked?keyName+L.Shortcuts:
                s.LayoutInUse!=null && s.LayoutInUse.Missing>0?L.AssignMissing:
                s.Imported?L.OpenSettings:L.AssignHint,0);
            dismiss = 0;
        }

        #if !WINDOWTEST
        [STAThread] static int Main(string[] args) {
            bool preview = args.Length == 2 && new[]{"--preview","--preview-setup","--preview-language","--preview-en","--preview-setup-en","--preview-pl","--preview-setup-pl"}.Contains(args[0]);
            using (var single = new Mutex(false, @"Local\RadioPilot_ETS2_1")) {
                bool acquired = false;
                try { acquired = !preview && single.WaitOne(0); }
                catch (AbandonedMutexException) { acquired = true; }
                if (!preview && !acquired) {
                    try { L.Set(Settings.Load(file).Language); } catch { /* use Windows language */ }
                    MessageBox.Show(L.AlreadyRunning,"RadioPilot");
                    return 0;
                }
                try {
                    var app = new Application{ ShutdownMode=ShutdownMode.OnMainWindowClose };
                    var ui = new App(preview,preview ? args[0].Split('-').Last() : null);
                    if (preview) {
                        if (args[0]=="--preview-language") ui.ShowLanguage();
                        if (args[0].StartsWith("--preview-setup")) {
                            ui.welcome=true;
                            ui.s.Split=false;
                            ui.Page(true);
                            ui.Text("ProfileName").Text=L.DemoProfile;
                            ui.Text("GameFolder").Text="Euro Truck Simulator 2   /   win_x64";
                        }
                        ui.Preview(args[1]); return 0;
                    }
                    app.MainWindow=ui.win; app.Run(ui.win);
                    return 0;
                } catch (Exception ex) {
                    if (preview) Console.Error.WriteLine(ex);
                    else MessageBox.Show(ex.Message,L.ErrorTitle);
                    return 1;
                } finally { if (acquired) single.ReleaseMutex(); }
            }
        }
#endif
        public App(bool preview,string previewLanguage=null) {
            using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Main.xaml"))
                win = (Window)XamlReader.Load(stream);
            win.Width = Math.Min(920,Math.Min(SystemParameters.WorkArea.Width-8,
                (SystemParameters.WorkArea.Height-8)*920/660));
            win.Height = win.Width*660/920;
            s = new Settings();
            bool fresh=preview || !File.Exists(file);
            if (!fresh) {
                try { s=Settings.Load(file); }
                catch { fresh=true; }
            } else if (!preview && Process.GetProcessesByName("AppleMusic").Length>0 &&
                    Process.GetProcessesByName("Spotify").Length==0) s.Player=1;
            L.Set(preview ? previewLanguage : s.Language,win.Resources);
#if !WINDOWTEST
            if (!preview) {
                if (!File.Exists(Path.Combine(root,"files","WheelAudio.dll")) || !File.Exists(packaged))
                    throw new FileNotFoundException(L.MissingFiles);
                Startup(fresh || !L.Supported(s.Language));
            }
#else
            welcome=!L.Supported(s.Language);
#endif
            DrawHardware();
            BuildRows();
            Page(welcome);
            Text("Artist").Text=L.StartTrack+Player.Names[s.Player]+".";
            LanguageButton();
            if (preview) return;
            WireLanguage();
            Save();
            WireConfiguration();
            Btn("Exit").Click += (o,e) => win.Close();
            Btn("Min").Click += (o,e) => win.WindowState=WindowState.Minimized;
            Btn("Spotify").Click += (o,e) => SelectPlayer(0);
            Btn("Apple").Click += (o,e) => SelectPlayer(1);
            Btn("Prev").Click += (o,e) => Run(Cmd.Previous);
            Btn("Next").Click += (o,e) => Run(Cmd.Next);
            Btn("Play").Click += (o,e) => Run(Cmd.Play);
            Btn("Raise").Click += (o,e) => Run(Cmd.Up);
            Btn("Lower").Click += (o,e) => Run(Cmd.Down);
            foreach (var step in new[]{2,5,10})
                Btn("S"+step).Click += (o,e) => { s.Step=step; ShowSettings(); Save(); };
            Check("OnlyGame").Click += (o,e) => {
                s.OnlyGame = Check("OnlyGame").IsChecked==true;
                wheel.Reset(); DefaultNote(); Save();
            };
            Check("Overlay").Click += (o,e) => { s.Overlay=Check("Overlay").IsChecked==true; Save(); };
            Btn("Refresh").Click += (o,e) => Scan(true);
            Btn("Devices").Click += (o,e) => Choose();

            Btn("Help").Click += (o,e) => MessageBox.Show(win,
                L.HelpOne+
                L.HelpTwo+
                L.HelpThree+
                L.HelpFour+
                L.HelpMixer,
                L.HelpTitle);
            win.PreviewKeyDown += (o,e) => { if (e.Key==Key.Escape) { if (choosingLanguage) FinishLanguage(false); else CancelLearn(); } };
            win.Deactivated += (o,e) => { if (learning>=0) CancelLearn(); if (testing) { testing=false; wheel.Reset(); ShowSettings(); DefaultNote(); } };
            win.SourceInitialized += (o,e) => {
                handle = new WindowInteropHelper(win).Handle;
                HwndSource.FromHwnd(handle).AddHook(OnMessage);
                Scan(true);
            };
            win.Loaded += (o,e) => {
                tray = new Forms.NotifyIcon {
                    Icon = System.Drawing.Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location),
                    Text = "RadioPilot • ETS2", Visible = true
                };
                var menu = new Forms.ContextMenuStrip();
                menu.Items.Add(L.TrayOpen, null, (a,b) => Restore());
                menu.Items.Add(L.TrayExit,null,(a,b) => win.Close());
                tray.ContextMenuStrip=menu;
                tray.MouseClick += (a,b) => { if (b.Button==Forms.MouseButtons.Left) Restore(); };
                timer.Interval = TimeSpan.FromMilliseconds(15);
                timer.Tick += Tick;
                timer.Start();
            };
            win.StateChanged += (o,e) => { if (win.WindowState==WindowState.Minimized && tray!=null) win.Hide(); };
            win.Closing += (o,e) => {
                closed=true;
                timer.Stop();
                plugin.Dispose();
                Native.Disconnect();
                hud.Close();
                tray?.Dispose();
            };
        }
        IntPtr OnMessage(IntPtr hwnd,int msg,IntPtr w,IntPtr l,ref bool handled) {
            if (msg==0x219) nextScan=clock.ElapsedMilliseconds+650;
            return IntPtr.Zero;
        }
        void Restore() {
            win.Show(); win.WindowState=WindowState.Normal; win.Activate(); nextUpdate=0;
        }
        void Save() {
            try { s.Save(file); }
            catch { Note(L.SaveError,15000); }
        }
        void BuildRows() {
            string[] icons={"M3,3 V17 M16,3 L6,10 16,17 Z","M17,3 V17 M4,3 L14,10 4,17 Z",
                "M2,6 H17 L13,2 M18,14 H3 L7,18","M2,8 H6 L11,4 V16 L6,12 H2Z M15,8 Q17,10 15,12",
                "M2,8 H6 L11,4 V16 L6,12 H2Z M14,8 Q16,10 14,12 M17,5 Q21,10 17,15"};
            foreach(int index in new[]{2,0,1,4,3}) {
                int i=index;
                var row=new Grid{Height=47};
                row.Children.Add(new Border{BorderBrush=Color("#303133"),BorderThickness=new Thickness(0,1,0,0)});
                var icon=new Canvas{Width=22,Height=20,HorizontalAlignment=HorizontalAlignment.Left};
                ShapePath(icon,icons[i],null,"#ABB0B3",1.5);
                row.Children.Add(icon);
                row.Children.Add(rowLabels[i]=new TextBlock{Margin=new Thickness(36,0,0,0),VerticalAlignment=VerticalAlignment.Center});
                var key=keys[i]=new Button{HorizontalAlignment=HorizontalAlignment.Right,Height=29,MinWidth=105,
                    FontWeight=FontWeights.Normal,FontSize=13};
                key.Click+=(o,e)=>StartLearning(i);
                var clear=clearButtons[i]=new Button{HorizontalAlignment=HorizontalAlignment.Right,Content="×",FontSize=18,
                    Style=(Style)win.Resources["Small"],ToolTip=L.Clear};
                clear.Click+=(o,e)=>{s.Bind(i,-1); CancelLearn(); Save();};
                row.Children.Add(key);row.Children.Add(clear);
                Get<StackPanel>("Rows").Children.Add(row);
            }
        }
        void CancelLearn() {learning=-1; wheel.Reset(); ShowSettings(); DefaultNote();}
        void Learn(int k) {
            if (s.LayoutInUse!=null && s.LayoutInUse.CanAdd(learning)) {
                if (!s.LayoutInUse.TryAdd(learning,k)) { Note(L.BusyInput); return; }
                s.Select(s.LayoutInUse);
                CancelLearn();
                if (ready) { Page(true); Note(L.PickSwitch); }
                else Note(L.AssignMore);
                return;
            } else if (ready) {
                if (k>=128 || s.LayoutInUse.Busy.Contains(k)) {
                    Note(L.FreeButton); return;
                }
                s.Remember(k);
            } else s.Bind(learning,k);
            CancelLearn(); Save(); Note(L.Assigned+Wheel.Label(k));
        }
        void Toggle(Button b,bool active) {
            b.Background=Color(active?"#FF854B":"#27292B");
            b.Foreground=Color(active?"#171719":"#DEDEDD");
        }
        void ShowSettings() {
            Btn("Spotify").Foreground=Color(s.Player==0?"#FFFFFF":"#96989B");
            Btn("Apple").Foreground=Color(s.Player==1?"#FFFFFF":"#96989B");
            foreach(var step in new[]{2,5,10}) Toggle(Btn("S"+step),s.Step==step);
            Check("OnlyGame").IsChecked=s.OnlyGame; Check("Overlay").IsChecked=s.Overlay;
            Text("Mapping").Text=testing?L.TestMode:linked?Source:s.Imported?L.Unlinked:Player.Names[s.Player];
            Btn("TestMode").Content=testing?L.StopTest:L.Test;
            Btn("TestMode").Foreground=Color(testing?"#FF854B":"#B4B5B6");
            for(int i=0;i<5;i++) {
                bool source=ready && i==2;
                bool edit=!s.Imported || source || (s.LayoutInUse?.CanAdd(i)??false);
                keys[i].Content=learning==i?L.PressNow:Wheel.Label(s.Bindings[i])+(source?"   ›":"");
                keys[i].IsHitTestVisible=keys[i].Focusable=edit;
                keys[i].Cursor=edit?Cursors.Hand:Cursors.Arrow;
                keys[i].ToolTip=L.Change;
                keys[i].Margin=new Thickness(0,0,s.Imported?0:30,0);
                clearButtons[i].Visibility=s.Imported?Visibility.Collapsed:Visibility.Visible;
                if (s.Imported && !ready && i==2) keys[i].Content="—";
                rowLabels[i].Text=s.Imported && i==2?L.Switch:s.Imported && !music && i<2?
                    (i==0?L.PrevStation:L.NextStation):labels[i];
                Toggle(keys[i], learning==i);
                if (!edit) keys[i].Background=Brushes.Transparent;
                if (learning!=i) keys[i].Foreground=Color(source?"#FF9B67":"#BBBEC1");
            }
            ConfigurationText();
        }
        void Choose() {
            if (!CanConfigure()) return;
            Scan(false);
            var menu=Menu(Btn("Devices"));
            if (layouts.Count!=0) {
                foreach(var layout in layouts) {
                    var found=devices.FirstOrDefault(x=>x.Id==layout.Id);
                    string name=found?.Name??L.Disconnected;
                    var item=new MenuItem{Header=layout.Alias+"   ·   "+name+"   ·   "+(layout.Ready?"4/4":layout.Keys.Where((k,i)=>i!=2 && k>=0).Count()+"/4"),
                        IsChecked=layout.Id==s.Instance,ToolTip=layout.Id.ToString()};
                    item.Click+=(o,e)=>{ s.Select(layout); CancelLearn(); Scan(true); Save(); };
                    menu.Items.Add(item);
                }
            } else {
                foreach(var d in devices) {
                    var item=new MenuItem{Header=d.Name+"  ·  "+d.Id.ToString().Substring(0,8),IsChecked=d.Id==s.Instance};
                    item.Click+=(o,e)=>{ s.Instance=d.Id; s.Product=d.Product; Scan(true); Save(); };
                    menu.Items.Add(item);
                }
            }
            if (menu.Items.Count==0) {Note(L.NoDevices);return;}
            menu.IsOpen=true;
        }
        void Scan(bool force) {
            nextScan=long.MaxValue;
            try { devices=Device.Scan(); }
            catch (Exception ex) { devices.Clear(); Note(ex.Message); }
            var d=devices.FirstOrDefault(x=>x.Id==s.Instance);
            if (d==null && s.Instance==Guid.Empty) d=devices.FirstOrDefault();
            if (!s.Imported && d==null && s.Product!=Guid.Empty && devices.Count(x=>x.Product==s.Product)==1)
                d=devices.First(x=>x.Product==s.Product);
            if (!force && connected && d!=null && selected?.Id==d.Id && reading) return;
            Native.Disconnect(); wheel.Reset(); connected=false;
            selected=d;
            if (d!=null) {
                if (s.Instance!=d.Id) { s.Instance=d.Id; s.Product=d.Product; Save(); }
                connected=Native.Connect(handle,ref d.Id)!=0;
            }
            ShowDevice();
            SetConnection(false);
            if (!connected) nextScan=clock.ElapsedMilliseconds+3500;
        }
        void ShowDevice() {
            Text("DeviceName").Text=selected?.Name ?? (s.Instance!=Guid.Empty ?
                L.Connect+(s.Imported?L.WheelProfile:L.SavedDevice) :
                devices.Count==0 ? L.PlugWheel : L.SelectAvailable);
        }
        void SetConnection(bool ok) {
            reading=ok;
            if (!ok) { Highlight(false); Text("LastInput").Text="—"; }
            Text("Connection").Text=ok?L.Connected:selected==null?L.NoController:L.NoInput;
            if (ok) Text("LastInput").Text=L.Press;
            Get<System.Windows.Shapes.Ellipse>("Led").Fill=Color(ok?"#67E3AA":"#FFB068");
        }
        void Tick(object sender,EventArgs e) {
            long now=clock.ElapsedMilliseconds;
            if (dismiss>0 && now>=dismiss) DefaultNote();
            if (learning>=0 && now>=expires) CancelLearn();
            if (now>=nextScan) Scan(false);
            if (now>=focusCheck) {
                bool was=game;
                game=Native.GameActive()!=0;
                if (was!=game && dismiss==0) DefaultNote();
                focusCheck=now+200;
            }
            if (plugin.Connected) {
                plugin.KeepAlive();
                if (!switching && (plugin.Stopped || music!=plugin.Music)) {
                    plugin.Dispose();
                    if (music) { music=false; wheel.Reset(); ShowSettings(); Note(L.Lost); }
                }
            }
            if (connected) {
                bool ok=Native.ReadWheel(wheel.Buttons,wheel.Hats)!=0;
                if (ok!=reading) SetConnection(ok);
                if (ok) {
                    Highlight(true);
                    bool passive=choosingLanguage || testing || (configuring && win.IsActive) || learning>=0;
                    if (passive || s.Imported && !s.Split)
                        wheel.Tick(now,s,false,true,k=>{ Text("LastInput").Text=Wheel.Label(k); if (learning>=0) Learn(k); },null);
                    else {
                        for(int i=0;i<5;i++) if (lit[i]) { Text("LastInput").Text=Wheel.Label(s.Bindings[i]); break; }
                        if(s.Split) wheel.SplitTick(now,s,!switching && (!s.OnlyGame || game),music && plugin.Music && plugin.Alive,
                            WheelCommand,()=>ChangeSource(false),()=>ChangeSource(true));
                        else wheel.Tick(now,s,!s.OnlyGame || game,false,null,WheelCommand);
                    }
                }
                else { wheel.Reset(); nextScan=Math.Min(nextScan,now+2500); }
            }
            if (now>=nextUpdate && !refreshing && (win.IsVisible || hud.Visible)) {
                nextUpdate=now+1500;
                Update();
            }
        }
        void WheelCommand(Cmd command) {
            bool active=Native.GameActive()!=0;
            if (active && !s.Split && (s.Imported || s.Installed)) { DefaultNote(); return; }
            if (!s.OnlyGame || active) Run(command);
        }
        void Report(string message) {
            if (closed) return;
            Note(message);
            if (s.Overlay && Native.GameActive()!=0) hud.Toast("RadioPilot",message,false);
        }
        async void ChangeSource(bool powerOnly) {
            if (switching || busy || closed) return;
            uint pid=RadioPlugin.GamePid();
            if (pid==0) { Note(L.FocusGame); return; }
            switching=true;
            int p=s.Player;
            try {
                if (powerOnly) {
                    bool ok=await plugin.SendTo(pid,2);
                    Report(ok?L.PowerChanged:L.NoResponse);
                    return;
                }
                if (!music && !await player.Available(p)) {
                    Report(L.FirstStart+Player.Names[p]+"."); return;
                }
                if (closed || RadioPlugin.GamePid()!=pid) return;
                if (music && !await player.SetPlaying(p,false)) {
                    Report(L.PauseFailed); return;
                }
                if (closed || RadioPlugin.GamePid()!=pid) return;
                if (!await plugin.SendTo(pid,music?0:1)) {
                    Report(L.NoResponseFull); return;
                }
                music=plugin.Music;
                if (music && !closed) {
                    bool started=false;
                    try { started=await player.SetPlaying(p,true); } catch (Exception) {}
                    if (!started) {
                        if (!closed && RadioPlugin.GamePid()==pid) await plugin.SendTo(pid,0);
                        Report(L.ResumeFailed); return;
                    }
                }
                Report(L.Source+Source);
            } catch (Exception) { Report(L.CheckPlugin); }
            finally {
                switching=false;
                music=plugin.Music;
                wheel.Reset();
                if (!closed) { ShowSettings(); nextUpdate=0; }
            }
        }
        void SelectPlayer(int n) {
            if (s.Player==n) return;
            if (switching || music) { Note(L.BackRadio); return; }
            s.Player=n; ShowSettings(); Save();
            Display(new Track()); Level(-1,false); nextUpdate=0;
        }
        Track displayed=new Track();
        void Display(Track t) {
            displayed=t;
            var name=Player.Names[s.Player];
            Text("Song").Text=string.IsNullOrEmpty(t.Title) ? t.Available ? name : L.Waiting : t.Title;
            Text("Artist").Text=t.Available ? string.IsNullOrEmpty(t.Artist) ? name : t.Artist : L.StartTrack+name+".";
            Text("Song").ToolTip=Text("Song").Text;
            Get<System.Windows.Shapes.Path>("PlayIcon").Data=Geometry.Parse(t.Playing ?
                "M0,0 H6 V20 H0Z M10,0 H16 V20 H10Z" : "M0,0 L16,10 0,20Z");
            var cover=Get<Image>("Cover");
            cover.Source=t.Art;
            Get<Image>("Aura").Source=t.Art;
            cover.Visibility=t.Art==null?Visibility.Collapsed:Visibility.Visible;
            ((Grid)cover.Parent).Children[0].Visibility=t.Art==null?Visibility.Visible:Visibility.Hidden;
        }
        void Level(int v, bool muted) {
            var level=Get<Border>("Level");
            level.Width=v<0?0:((Grid)level.Parent).ActualWidth*v/100;
            Text("Volume").Text=v<0?"—":v+"%";
            Text("Volume").Foreground=muted?Color("#FFB068"):Brushes.White;
            Text("Volume").ToolTip=muted?L.Muted:L.MixerTip;
        }
        async void Update() {
            refreshing=true;
            int p=s.Player;
            try {
                var v=await player.Volume(p,0);
                if (p==s.Player && pendingVolume==0) Level(v.Item1,v.Item2);
                var t=await player.Now(p);
                if (p==s.Player && !closed) {
                    Display(t);
                    if (t.Available) hud.SetTrack(Text("Song").Text,Text("Artist").Text);
                }
            } catch (Exception) { Text("Artist").Text=L.NoSession; }
            finally { refreshing=false; }
        }
        void Run(Cmd cmd) => Run(cmd,0);
        async void Run(Cmd cmd,int delta) {
            int p=s.Player;
            bool volume=cmd==Cmd.Up || cmd==Cmd.Down;
            if (volume ? pendingVolume>=3 : busy) return;
            if (volume) pendingVolume++; else busy=true;
            string msg=labels[(int)cmd];
            bool track=false;
            try {
                if (volume) {
                    var v=await player.Volume(p,delta!=0?delta:cmd==Cmd.Up?s.Step:-s.Step);
                    if (p!=s.Player) return;
                    Level(v.Item1,v.Item2);
                    msg=v.Item1==-2?L.MixerUnavailable:
                        v.Item1<0?L.NoAudio:
                        L.Volume+v.Item1+"%"+(v.Item2?L.MutedWindows:"");
                } else {
                    string error=await player.Transport(p,cmd);
                    track=error==null; msg=error??msg;
                    nextUpdate=clock.ElapsedMilliseconds+350;
                }
            } catch (Exception) { msg=L.CommandError; }
            finally { if (volume) pendingVolume--; else busy=false; }
            if (closed || p!=s.Player) return;
            Note(Player.Names[p]+"   •   "+msg);
            if (s.Overlay && Native.GameActive()!=0) hud.Toast(Player.Names[p],msg,track);
        }
        void Preview(string path) {
            win.Width=920; win.Height=660;
            Text("Connection").Text=L.NoController;
            Text("DeviceName").Text=s.Imported?L.PlugProfileWheel:L.PlugWheel;
            var root=(FrameworkElement)win.Content;

            var surface=new Grid{Background=win.Background, Resources=win.Resources};
            TextElement.SetForeground(surface,win.Foreground); TextElement.SetFontSize(surface,14); surface.UseLayoutRounding=true; TextOptions.SetTextFormattingMode(surface,TextFormattingMode.Display);
            win.Content=null;
            surface.Children.Add(root);
            surface.Measure(new Size(920,660)); surface.Arrange(new Rect(0,0,920,660)); surface.UpdateLayout();
            var bitmap=new RenderTargetBitmap(920,660,96,96,PixelFormats.Pbgra32);
            bitmap.Render(surface);
            var encoder=new PngBitmapEncoder(); encoder.Frames.Add(BitmapFrame.Create(bitmap));
            using(var output=File.Create(path)) encoder.Save(output);
        }
    }
}
