using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;

namespace RadioPilot {
    partial class App {
        [STAThread] static int Main(string[] args) {
            try {
                var app = new Application{ ShutdownMode=ShutdownMode.OnMainWindowClose };
                var devices=Device.Scan();
                var setup = new Settings{OnlyGame=true};
                if (devices.Count>0) setup.Instance=devices[0].Id;
                setup.Save(file); // Test binary resides in build, separate from the release.
                var ui=new App(false);
                var w=app.MainWindow=ui.win;
                w.WindowStartupLocation=WindowStartupLocation.Manual;
                w.Left=-20000;
                w.Top=-20000;
                w.ShowActivated=false;
                w.ShowInTaskbar=false;
                int result=1;
                w.Loaded+=async (o,e)=>{
                    try {
                        await Task.Delay(1500);
                        Console.WriteLine(ui.Text("Connection").Text);
                        if (devices.Count>0 && !ui.reading) throw new Exception("DirectInput unavailable");
                        if (ui.Text("Artist").Text==L.NoSession) throw new Exception("Media session unavailable");
                        Action<string> click=name=>ui.Btn(name).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        if (!ui.choosingLanguage || L.Current!=L.SystemLanguage || ui.Get<Grid>("Workspace").IsVisible)
                            throw new Exception("Initial language prompt");
                        if (!ui.welcome || !ui.configuring) throw new Exception("Missing first-launch setup");
                        click("en");
                        if (ui.Btn("ApplyLanguage").Content.ToString()!="Continue") throw new Exception("Language preview");
                        click("ApplyLanguage");
                        if (ui.choosingLanguage || Settings.Load(file).Language!="en" || !ui.configuring ||
                            ui.Btn("HomeTab").Content.ToString()!="Controls" || ui.Btn("Install").Content.ToString()!="Install in ETS2" ||
                            ui.tray.ContextMenuStrip.Items[0].Text!="Open RadioPilot") throw new Exception("English setup");
                        var reopened=new App(false);
                        if (reopened.choosingLanguage || reopened.welcome || L.Current!="en" ||
                            reopened.Btn("HomeTab").Content.ToString()!="Controls") throw new Exception("Saved language on restart");
                        click("Language"); click("pl"); click("CancelLanguage");
                        if (Settings.Load(file).Language!="en" || L.Current!="en") throw new Exception("Cancel language");
                        click("Language"); click("pl"); click("ApplyLanguage");
                        if (Settings.Load(file).Language!="pl" || ui.Btn("HomeTab").Content.ToString()!="Sterowanie")
                            throw new Exception("Polish setup");
                        Console.WriteLine("PASS: language prompt, save, switch, cancel, tray");
                        ui.Page(true);
                        if (!ui.configuring || ui.Btn("Later").Content.ToString()!="Później" ||
                            ui.Btn("Install").Content.ToString()!="Zainstaluj w ETS2") throw new Exception("First launch");
                        ui.Btn("Later").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        if (ui.configuring || ui.welcome) throw new Exception("Skip setup");
                        ui.Btn("ConfigTab").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        if (!ui.configuring) throw new Exception("Open settings");
                        ui.Btn("HomeTab").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        ui.Btn("TestMode").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        if (!ui.testing) throw new Exception("Test mode");
                        ui.Btn("TestMode").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        Console.WriteLine("PASS: setup, skip, tabs, controller test mode");
                        ui.Btn("Apple").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        if (Settings.Load(file).Player!=1) throw new Exception("Selection");
                        if (Array.IndexOf(args,"--apple-readonly")>=0) {
                            for(int i=0;i<30 && (ui.Text("Song").Text=="Czekam na muzykę" || ui.Text("Volume").Text=="—");i++)
                                await Task.Delay(200);
                            var track=await ui.player.Now(1);
                            bool metadata=track.Available && !string.IsNullOrEmpty(track.Title)
                                && ui.Text("Song").Text==track.Title && ui.Text("Artist").Text==track.Artist;
                            bool cover=ui.Get<Image>("Cover").Source!=null;
                            Console.WriteLine("Apple Music: session={0}, playing={1}, title and artist match={2}, cover={3}, mixer={4}",
                                track.Available,track.Playing,metadata,cover,ui.Text("Volume").Text);
                            if (!metadata || ui.Text("Volume").Text=="—") throw new Exception("Apple Music integration incomplete");
                        }
                        ui.Btn("S10").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                        if (Settings.Load(file).Step!=10) throw new Exception("Volume step");
                        w.WindowState=WindowState.Minimized;
                        await Task.Delay(450);
                        if (w.IsVisible || !ui.tray.Visible) throw new Exception("Tray");
                        if (devices.Count>0 && !ui.reading) throw new Exception("Background read");
                        Console.WriteLine("PASS: WPF, selection, preferences, minimize, background");
                        result=0;
                    } catch(Exception ex) { Console.WriteLine(ex); }
                    finally { w.Close(); }
                };
                app.Run(w);
                return result;
            } catch(Exception ex) {Console.WriteLine(ex);return 1;}
        }
    }
}
