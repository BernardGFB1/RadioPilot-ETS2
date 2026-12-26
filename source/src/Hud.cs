using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

namespace RadioPilot {
    class Hud {
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h,int index);
        [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h,int index,int value);
        [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int width,int height,uint flags);
        readonly TextBlock line1=new TextBlock{Foreground=new SolidColorBrush(Color.FromRgb(255,144,82)),FontSize=13,FontWeight=FontWeights.SemiBold,TextTrimming=TextTrimming.CharacterEllipsis};
        readonly TextBlock line2=new TextBlock{Foreground=Brushes.White,FontSize=17,Margin=new Thickness(0,4,0,0),TextTrimming=TextTrimming.CharacterEllipsis};
        readonly DispatcherTimer timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(2.6)};
        readonly Window popup;
        bool track;
        public bool Visible => popup.IsVisible;
        public Hud() {
            var stack=new StackPanel();
            stack.Children.Add(line1); stack.Children.Add(line2);
            popup=new Window{Width=348,Height=83,Topmost=true,ShowActivated=false,
                WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.NoResize,ShowInTaskbar=false,
                AllowsTransparency=true, Background=Brushes.Transparent,IsHitTestVisible=false,
                Content=new Border{Child=stack,CornerRadius=new CornerRadius(6),Padding=new Thickness(18,13,18,10),
                    BorderThickness=new Thickness(3,0,0,0),BorderBrush=new SolidColorBrush(Color.FromRgb(255,133,75)),
                    Background=new SolidColorBrush(Color.FromArgb(242,20,21,22))}};
            popup.SourceInitialized+=(o,e)=>{
                var h=new WindowInteropHelper(popup).Handle;
                // WS_EX_NOACTIVATE | WS_EX_TRANSPARENT | WS_EX_TOOLWINDOW
                SetWindowLong(h,-20,GetWindowLong(h,-20)|0x080000A0);
            };
            timer.Tick+=(o,e)=>{ timer.Stop(); popup.Hide(); };
        }
        public void Toast(string name,string msg,bool showTrack) {
            var bounds=System.Windows.Forms.Screen.FromHandle(GetForegroundWindow()).Bounds;
            line1.Text=name;
            line2.Text=msg;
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
