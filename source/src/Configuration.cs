using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Microsoft.Win32;

namespace RadioPilot {
    partial class App {
        bool configuring, testing, welcome;
        List<Layout> layouts=new List<Layout>();
        string packaged => Path.Combine(root,"files","RadioPilotInput.dll");
        bool hasDll => !string.IsNullOrEmpty(s.GameDirectory) && File.Exists(Profiles.Plugin(s.GameDirectory));
        bool ready => s.LayoutInUse!=null && s.LayoutInUse.Ready;
        bool linked => s.Split && hasDll;
        string keyName => Wheel.Label(s.Bindings[2]);

        void OpenProfile(string path,Guid preferred) {
            var options=string.IsNullOrEmpty(path)?new List<Layout>():Layout.Parse(Profiles.Read(path));
            layouts=options;
            s.ProfilePath=path;
            var chosen=options.FirstOrDefault(x=>x.Id==preferred)??options.FirstOrDefault();
            if (chosen!=null) s.Select(chosen);
            else {
                s.LayoutInUse=null;
                s.Imported=s.Split=s.Installed=false;
                s.Instance=s.Product=Guid.Empty;
                s.Bindings=new[]{-1,-1,-1,-1,-1};
            }
        }
        void Startup(bool newUser) {
            try {
                if (!File.Exists(Path.Combine(s.GameDirectory??"","eurotrucks2.exe"))) s.GameDirectory=Profiles.GameBin();
                var profiles=Profiles.All();
                if (File.Exists(s.ProfilePath)) OpenProfile(s.ProfilePath,s.Instance);
                else if (profiles.Length==1) OpenProfile(profiles[0],s.Instance);
                else if (profiles.Length>1 || s.Imported || s.Installed) OpenProfile(null,Guid.Empty);
            } catch (Exception ex) { Note(ex.Message,10000); s.Split=false; }
            welcome=newUser && !linked;
        }
        void Page(bool config) {
            configuring=config;
            testing=false;
            learning=-1;
            wheel.Reset();
            Get<Grid>("ControlsPage").Visibility=config?Visibility.Collapsed:Visibility.Visible;
            Get<Grid>("SettingsPage").Visibility=config?Visibility.Visible:Visibility.Collapsed;
            Paint(Btn("HomeTab"),config?null:"plate",config?"dim":"white");
            Paint(Btn("ConfigTab"),config?"plate":null,config?"white":"dim");
            ShowSettings();
            DefaultNote();
        }
        void ConfigurationText() {
            Text("ProfileName").Text=Profiles.Name(s.ProfilePath);
            Text("GameFolder").Text=s.GameDirectory==null?L.BrowseGame:
                (Directory.GetParent(s.GameDirectory)?.Parent?.Name??"Euro Truck Simulator 2");
            Btn("Folder").ToolTip=s.GameDirectory??L.BrowseGameTip;
            Text("SetupTitle").Text=welcome?L.ConnectGame:L.Integration;
            var key=Btn("SwitchKey");
            bool listening=learning==2, set=s.Bindings[2]>=0;
            Paint(key,listening?"yellow":"plate",listening?"ink":"white");
            key.Content=listening?(object)L.PressButton:set?KeyFace(s.Bindings[2],Ink("dim"),true):(object)L.Assign;
            key.Padding=new Thickness(12,0,set && !listening?4:12,0);
            key.IsEnabled=ready;
            System.Windows.Automation.AutomationProperties.SetName(key,listening?L.PressButton:keyName);
            bool missing=s.LayoutInUse!=null && s.LayoutInUse.Problem==null && !ready;
            Btn("Later").Content=welcome?L.Later:L.Back;
            Btn("Install").Content=linked?L.Uninstall:L.Install;
            Paint(Btn("Install"),linked?"plate":"white",linked?"white":"ink");
            Btn("Install").IsEnabled=missing || (ready && s.GameDirectory!=null && (linked || s.Bindings[2]>=0));
            if (missing) Btn("Install").Content=L.Begin;
            Text("SetupHint").Text=learning>=0?L.LearnHint :
                s.ProfilePath==null?L.PickProfile :
                s.LayoutInUse==null?L.PickWheel :
                missing?L.Missing :
                !ready?s.LayoutInUse.Problem :
                s.GameDirectory==null?L.LocateExe :
                linked?L.LinkedHint :
                L.InstallHint;
        }
        bool CanConfigure() {
            if (!(music || switching)) return true;
            Note(L.BeforeSettings);
            return false;
        }
        void PickProfile(string path) {
            if (!CanConfigure()) return;
            try {
                OpenProfile(path,s.ProfilePath==path?s.Instance:Guid.Empty);
                CancelLearn(); Scan(true); Save();
                Note(L.Loaded+Profiles.Name(path));
            } catch (Exception ex) { Note(ex.Message); }
        }
        ContextMenu Menu(Button owner) {
            return new ContextMenu{PlacementTarget=owner,Placement=PlacementMode.Bottom,VerticalOffset=4,MinWidth=owner.ActualWidth,
                HasDropShadow=false,Style=(Style)win.Resources["MenuPlate"]};
        }
        void ProfileMenu() {
            if (!CanConfigure()) return;
            var menu=Menu(Btn("Profile"));
            try {
                foreach(var path in Profiles.All()) {
                    var item=new MenuItem{Header=Profiles.Name(path).Replace("_","__"),IsChecked=path==s.ProfilePath,ToolTip=path};
                    item.Click+=(o,e)=>PickProfile(path); menu.Items.Add(item);
                }
            } catch (Exception ex) { Note(ex.Message); }
            var browse=new MenuItem{Header=L.BrowseProfile};
            browse.Click+=(o,e)=>{
                var dlg=new OpenFileDialog{Title=L.PlayerProfile,Filter=L.SettingsFilter+"|controls.sii",InitialDirectory=Profiles.Home};
                if (dlg.ShowDialog(win)==true) PickProfile(dlg.FileName);
            };
            menu.Items.Add(browse); menu.IsOpen=true;
        }
        void SelectGame() {
            if (!CanConfigure()) return;
            var dlg=new OpenFileDialog{Title=L.SelectExe,Filter="Euro Truck Simulator 2|eurotrucks2.exe"};
            if (dlg.ShowDialog(win)!=true) return;
            var bin=Path.GetDirectoryName(dlg.FileName);
            if (!string.Equals(Path.GetFileName(bin),"win_x64",StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(Path.GetFileName(dlg.FileName),"eurotrucks2.exe",StringComparison.OrdinalIgnoreCase)) {
                Note(L.WrongExe); return;
            }
            s.GameDirectory=bin; ShowSettings(); Save();
        }
        void InstallProfile() {
            if (!ready && s.LayoutInUse!=null && s.LayoutInUse.Problem==null) { Page(false); return; }
            if (!CanConfigure() || !ready || s.GameDirectory==null) return;
            CancelLearn();
            if (Profiles.Running) { Note(L.CloseBefore); return; }
            bool undo=linked;
            string message=undo?
                L.UninstallQuestion :
                L.InstallQuestion;
            message+="\n\n"+string.Join("\n",new[]{0,1,4,3}.Select(i=>labels[i]+"  —  "+Wheel.Label(s.Bindings[i])))+
                "\n\n"+Profiles.Name(s.ProfilePath)+"\n"+s.ProfilePath+"\n\n"+Profiles.Plugin(s.GameDirectory)+
                L.Backup;
            if (MessageBox.Show(win,message,"RadioPilot",MessageBoxButton.YesNo,MessageBoxImage.Question)!=MessageBoxResult.Yes) return;
            try {
                if (!undo && s.LayoutInUse.Busy.Contains(s.Bindings[2])) throw new IOException(L.ChooseFree);
                var backup=Profiles.Apply(s.ProfilePath,s.LayoutInUse,s.GameDirectory,packaged,undo,Profiles.All());
                OpenProfile(s.ProfilePath,s.Instance);
                welcome=false;
                Page(undo); Save();
                Note(undo?L.Restored:L.Finished+keyName+".",12000);
                Text("Notice").ToolTip=backup;
            } catch(Exception ex) { MessageBox.Show(win,ex.Message,"RadioPilot",MessageBoxButton.OK,MessageBoxImage.Warning); }
        }
        void StartLearning(int index) {
            if (!CanConfigure()) return;
            if (learning==index) { CancelLearn(); return; }
            if (!reading) { Note(L.ConnectFirst); Scan(true); return; }
            testing=false; learning=index; expires=clock.ElapsedMilliseconds+12000;
            wheel.Reset(); ShowSettings();
            Note(L.LearnNow,12000);
        }
        void WireConfiguration() {
            Btn("HomeTab").Click+=(o,e)=>{welcome=false; Page(false);};
            Btn("ConfigTab").Click+=(o,e)=>Page(true);
            Btn("Profile").Click+=(o,e)=>ProfileMenu();
            Btn("Import").Click+=(o,e)=>{if (s.ProfilePath==null) ProfileMenu(); else PickProfile(s.ProfilePath);};
            Btn("Folder").Click+=(o,e)=>SelectGame();
            Btn("SwitchKey").Click+=(o,e)=>StartLearning(2);
            Btn("Later").Click+=(o,e)=>{welcome=false; Page(false);};
            Btn("Install").Click+=(o,e)=>InstallProfile();
            Btn("TestMode").Click+=(o,e)=>{
                testing=!testing; CancelLearn(); wheel.Reset(); DefaultNote();
            };
            var rail=Get<Grid>("VolumeRail");
            rail.MouseLeftButtonDown+=(o,e)=>{
                int v;
                if (rail.ActualWidth>0 && int.TryParse(Text("Volume").Text.TrimEnd('%'),out v)) {
                    int target=(int)Math.Round(100*e.GetPosition(rail).X/rail.ActualWidth);
                    if (target!=v) Run(target>v?Cmd.Up:Cmd.Down,target-v);
                }
            };
        }
    }
}
