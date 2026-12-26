using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace RadioPilot {
    // In-game notice drawn as a road sign: blue for music and radio, yellow for problems.
    class Hud {
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h,int index);
        [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h,int index,int value);
        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int width,int height,uint flags);
        static readonly Brush blue=new SolidColorBrush(Color.FromRgb(11,90,166)), yellow=new SolidColorBrush(Color.FromRgb(245,196,0));
        static readonly Brush white=new SolidColorBrush(Color.FromRgb(244,245,245)), ink=new SolidColorBrush(Color.FromRgb(20,22,23));
        readonly TextBlock line1=new TextBlock{FontSize=14,Opacity=.85,TextTrimming=TextTrimming.CharacterEllipsis};
        readonly TextBlock line2=new TextBlock{FontSize=20,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,2,0,0),TextTrimming=TextTrimming.CharacterEllipsis};
        readonly Border edge=new Border{CornerRadius=new CornerRadius(8),BorderThickness=new Thickness(2),Padding=new Thickness(14,0,14,2)};
        readonly Border sign;
        readonly DispatcherTimer timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(2.6)};
        readonly Window popup;
        bool track;
        public bool Visible => popup.IsVisible;
        internal FrameworkElement Face => sign;
        public Hud() {
            var stack=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
            stack.Children.Add(line1); stack.Children.Add(line2);
            edge.Child=stack;
            sign=new Border{Child=edge,CornerRadius=new CornerRadius(12),Padding=new Thickness(4)};
            TextElement.SetFontFamily(sign,new FontFamily("Bahnschrift, Segoe UI"));
            Paint(false);
            popup=new Window{Width=360,Height=84,Topmost=true,ShowActivated=false,
                WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,ShowInTaskbar=false,
                AllowsTransparency=true, Background=Brushes.Transparent,IsHitTestVisible=false,Content=sign};
            popup.SourceInitialized+=(o,e)=>{
                var h=new WindowInteropHelper(popup).Handle;
                // WS_EX_NOACTIVATE | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW
                SetWindowLong(h,-20,GetWindowLong(h,-20)|0x080000A0);
            };
            timer.Tick+=(o,e)=>{ timer.Stop(); popup.Hide(); };
        }
        void Paint(bool warning) {
            sign.Background=warning?yellow:blue;
            edge.BorderBrush=line1.Foreground=line2.Foreground=warning?ink:white;
        }
        internal void Fill(string name,string msg,bool warning) {
            Paint(warning);
            line1.Text=name; line2.Text=msg;
            // Errors are full sentences, so they get a smaller size than a track title.
            line2.FontSize=warning?15:20;
            line2.TextWrapping=warning?TextWrapping.Wrap:TextWrapping.NoWrap;
        }
        public void Toast(string name,string msg,bool showTrack,bool warning=false) {
            var bounds=System.Windows.Forms.Screen.FromHandle(GetForegroundWindow()).Bounds;
            Fill(name,msg,warning);
            track=showTrack;
            var handle=new WindowInteropHelper(popup).EnsureHandle();
            SetWindowPos(handle,new IntPtr(-1),bounds.Left+32,bounds.Top+38,0,0,0x0011);
            popup.Show();
            timer.Stop(); timer.Start();
        }
        public void SetTrack(string song,string artist) {
            if (Visible && track) { line1.Text=artist; line2.Text=song; }
        }
        public void Close() { timer.Stop(); popup.Close(); }
    }
}
