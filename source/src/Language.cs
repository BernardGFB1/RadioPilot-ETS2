using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace RadioPilot {
    partial class App {
        bool choosingLanguage;

        void LanguageButton() {
            Text("LanguageCode").Text=L.Current.ToUpperInvariant();
            Btn("Language").ToolTip=L.Language;
        }

        void WireLanguage() {
            Btn("Language").Click+=(o,e)=>ShowLanguage();
            Btn("pl").Click+=(o,e)=>SelectLanguage("pl");
            Btn("en").Click+=(o,e)=>SelectLanguage("en");
            Btn("ApplyLanguage").Click+=(o,e)=>FinishLanguage(true);
            Btn("CancelLanguage").Click+=(o,e)=>FinishLanguage(false);
            if (!L.Supported(s.Language)) ShowLanguage();
        }

        void LanguagePage(bool show) {
            choosingLanguage=show;
            foreach (string name in new[]{"Navigation","Language","Workspace","StatusBar"})
                Get<FrameworkElement>(name).Visibility=show?Visibility.Collapsed:Visibility.Visible;
            Get<Grid>("LanguagePage").Visibility=show?Visibility.Visible:Visibility.Collapsed;
            Btn("ApplyLanguage").IsDefault=show;
        }

        void ShowLanguage() {
            if (testing || learning>=0) { testing=false; CancelLearn(); }
            LanguagePage(true);
            SelectLanguage(L.Current);
        }

        void SelectLanguage(string code) {
            L.Set(code,win.Resources);
            Text("LanguageTitle").Text=L.ChooseLanguage;
            Text("LanguageHint").Text=L.LanguageHint;
            bool first=!L.Supported(s.Language);
            Btn("ApplyLanguage").Content=first?L.Continue:L.Apply;
            Btn("CancelLanguage").Visibility=first?Visibility.Collapsed:Visibility.Visible;
            Btn("CancelLanguage").Content=L.Cancel;
            foreach (string lang in new[]{"pl","en"}) {
                bool active=lang==code;
                LightSign(lang,active);
                Get<Border>(lang+"Field").Background=active?Ink("white"):Color("#8D9395");
                Text(lang+"System").Text=lang==CultureInfo.CurrentUICulture.TwoLetterISOLanguageName?L.System:"";
            }
        }

        void FinishLanguage(bool apply) {
            if (!apply && !L.Supported(s.Language)) return;
            if (apply) s.Language=L.Current;
            else L.Set(s.Language,win.Resources);
            LanguagePage(false);
            LanguageButton();
            if (tray!=null) {
                tray.ContextMenuStrip.Items[0].Text=L.TrayOpen;
                tray.ContextMenuStrip.Items[1].Text=L.TrayExit;
            }
            foreach (var button in clearButtons) button.ToolTip=L.Clear;
            ShowDevice();
            SetConnection(reading);
            Page(configuring);
            Display(displayed);
            nextUpdate=0;
            if (apply) Save();
        }
    }
}
