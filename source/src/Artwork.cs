using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace RadioPilot {
    partial class App {
        const string ArrowUp="M7,0 L14,8 H9.3 V16 H4.7 V8 H0Z";
        readonly Shape[] highlights=new Shape[5];
        readonly Border[] tiles=new Border[5];
        Brush Ink(string name) => (Brush)win.Resources[name];
        static void At(Canvas c,FrameworkElement item,double x,double y) {
            Canvas.SetLeft(item,x); Canvas.SetTop(item,y); c.Children.Add(item);
        }
        static Ellipse Circle(Canvas c,double x,double y,double r,Brush fill,Brush line=null,double w=1) {
            var e=new Ellipse{Width=r*2,Height=r*2,Fill=fill,Stroke=line,StrokeThickness=w};
            At(c,e,x-r,y-r);
            return e;
        }
        static Shape ShapePath(Canvas c,string data,Brush fill,Brush line=null,double w=1) {
            var p=new Path{Data=Geometry.Parse(data),Fill=fill,Stroke=line,StrokeThickness=w,StrokeLineJoin=PenLineJoin.Round};
            c.Children.Add(p);
            return p;
        }

        // One tile per input: a square arrow for a D-pad direction, a round number for a button.
        Border Tile(int key,bool strong) {
            var paint=Ink(strong?"ink":"white");
            FrameworkElement face;
            if (key>=128) face=new Path{Data=Geometry.Parse(ArrowUp),Fill=paint,RenderTransformOrigin=new Point(.5,.5),
                RenderTransform=new RotateTransform(key%4*90),HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
            else face=new TextBlock{Text=(key+1).ToString(),FontSize=15,FontWeight=FontWeights.SemiBold,Foreground=paint,Padding=new Thickness(0,2,0,0),
                HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
            return new Border{MinWidth=28,Height=28,Padding=new Thickness(key<128?4:0,0,key<128?4:0,0),CornerRadius=new CornerRadius(key<128?14:5),BorderThickness=new Thickness(strong?0:1.5),
                BorderBrush=Ink("dim"),Background=strong?Ink("white"):Brushes.Transparent,Child=face};
        }
        static void PaintTile(Border tile,Brush back,Brush face) {
            tile.Background=back;
            var path=tile.Child as Path;
            if (path!=null) path.Fill=face; else ((TextBlock)tile.Child).Foreground=face;
        }
        StackPanel KeyFace(int key,Brush text,bool strong) {
            var face=new StackPanel{Orientation=Orientation.Horizontal};
            face.Children.Add(new TextBlock{Text=key<128?L.Button.Trim():L.Hat+(1+(key-128)/4),FontSize=14,Foreground=text,
                Margin=new Thickness(0,0,10,0),Padding=new Thickness(0,2,0,0),VerticalAlignment=VerticalAlignment.Center});
            face.Children.Add(Tile(key,strong));
            return face;
        }
        void LastInput(int key) { shown=key; var face=KeyFace(key,Ink("white"),key<128); face.Margin=new Thickness(0,0,4,0); Get<ContentControl>("LastInput").Content=face; }
        void LastInput(string message) {
            shown=-1;
            Get<ContentControl>("LastInput").Content=new TextBlock{Text=message,FontSize=14};
        }

        void DrawHardware() {
            Get<Path>("AppleTab").Data=Geometry.Parse(AppleNote);
            DrawRecord(Get<Canvas>("Record"));
            DrawWheel(Get<Canvas>("WheelArt"));
            LastInput("—");
        }
        static Brush Gradient(string a,string b,double angle=90) =>
            new LinearGradientBrush(((SolidColorBrush)Color(a)).Color,((SolidColorBrush)Color(b)).Color,angle);
        // The record shown while a track has no cover art.
        void DrawRecord(Canvas album) {
            var black=Color("#101113");
            var grooves=new LinearGradientBrush{StartPoint=new Point(.15,0),EndPoint=new Point(.85,1)};
            string[] colors={"#19191A","#323335","#0F1012","#292A2D","#111214","#393A3B","#131416"};
            for(int i=0;i<colors.Length;i++) grooves.GradientStops.Add(new GradientStop(((SolidColorBrush)Color(colors[i])).Color,i/6d));
            Circle(album,137,139,125,black,Color("#090A0B"),3);
            Circle(album,137,137,125,grooves,Color("#626366"),.8);
            for (int r=121;r>45;r-=2)
                Circle(album,137,137,r,null,Color(r%16==1?"#50666666":"#77030404"),.8);
            Circle(album,137,137,45,null,Color("#666666"),.5);
            Circle(album,137,137,42,Gradient("#FF9257","#F15C25",65),Color("#050606"),1);
            var stripes=ShapePath(album,"M0,15 L5,4 H10 L5,15 Z M7,20 L16,0 H21 L12,20 Z M16,16 L21,5 H26 L21,16 Z",black);
            stripes.RenderTransform=new TranslateTransform(124,104);
            Circle(album,137,137,4,black,Color("#FFC192"),1);
            At(album,new TextBlock{Text="S T E R E O",FontFamily=new FontFamily("Consolas"),FontSize=8,Foreground=black},115,150);
        }
        // Current app icons, redrawn as vectors on a 64 and a 24 unit grid.
        const string AppleNote="M44.88,8.56 L23.88,15.84 C23.1,16.15 22.69,16.9 22.69,17.88 L22.65,41.6 C22.65,42.6 22.3,43 21.4,43.2 L18.65,43.63 C14.9,44.5 11.98,47.6 11.98,50.9 C11.98,53.5 13.9,55.3 16.75,55.3 C21.8,55.3 25.65,51.5 25.65,46.13 L25.63,28.13 C25.63,27.3 25.9,26.9 26.88,26.58 L42.88,21.03 C43.6,20.8 43.93,21.1 43.93,21.88 L43.91,34.4 C43.9,35.2 43.7,35.55 43.13,35.67 L40.41,36.13 C36.2,37.1 33.24,40.2 33.24,43.4 C33.24,46.1 35.1,47.95 38,47.95 C43,47.95 46.88,44.1 46.88,38.63 L46.89,10 C46.89,8.7 46.1,8.15 44.88,8.56Z";
        const string SpotifyMark="M12 0C5.4 0 0 5.4 0 12s5.4 12 12 12 12-5.4 12-12S18.66 0 12 0zm5.521 17.34c-.24.359-.66.48-1.021.24-2.82-1.74-6.36-2.101-10.561-1.141-.418.122-.779-.179-.899-.539-.12-.421.18-.78.54-.9 4.56-1.021 8.52-.6 11.64 1.32.42.18.479.659.301 1.02zm1.44-3.3c-.301.42-.841.6-1.262.3-3.239-1.98-8.159-2.58-11.939-1.38-.479.12-1.02-.12-1.14-.6-.12-.48.12-1.021.6-1.141C9.6 9.9 15 10.561 18.72 12.84c.361.181.54.78.241 1.2zm.12-3.36C15.24 8.4 8.82 8.16 5.16 9.301c-.6.179-1.2-.181-1.38-.721-.18-.601.18-1.2.72-1.381 4.26-1.26 11.28-1.02 15.721 1.621.539.3.719 1.02.419 1.56-.299.421-1.02.599-1.559.3z";
        // A lit sign has a light field, a dark one a dark field. Apple Music ships both of these variants itself.
        void DrawPictogram(string name,bool active) {
            var c=Get<Canvas>(name+"Art");
            c.Children.Clear();
            var ink=active?Ink("ink"):Ink("white"); var field=active?Ink("white"):Color("#0F1112");
            c.Children.Add(new Border{Width=64,Height=64,CornerRadius=new CornerRadius(14),Background=field});
            if (name=="Radio") {
                ShapePath(c,"M18,27 L45,14",null,ink,3);
                ShapePath(c,"M14,25 H50 Q54,25 54,29 V47 Q54,51 50,51 H14 Q10,51 10,47 V29 Q10,25 14,25Z",ink);
                Circle(c,22.5,38,7.5,field); Circle(c,22.5,38,3,ink);
                ShapePath(c,"M35,32 H48 V36 H35Z M35,41 H39 V45 H35Z M43,41 H48 V45 H43Z",field);
            } else if (s.Player==1) ShapePath(c,AppleNote,ink);
            else ShapePath(c,SpotifyMark,Color("#1ED760")).RenderTransform=new MatrixTransform(1.92,0,0,1.92,8.96,8.96);
        }
        // Right end of a sign: the wheel when it drives this source, otherwise the button that switches to it.
        FrameworkElement SignSide(bool active) {
            if (active) {
                var c=new Canvas{Width=32,Height=32};
                Circle(c,16,16,15,null,Ink("white"),3);
                ShapePath(c,"M3,16 H12 M20,16 H29 M16,20 V29",null,Ink("white"),3);
                Circle(c,16,16,4,Ink("white"));
                return c;
            }
            var key=Tile(s.Bindings[2],true);
            bool round=s.Bindings[2]<128;
            key.Height=key.MinWidth=36; key.CornerRadius=new CornerRadius(round?18:6); key.Padding=new Thickness(round?8:0,0,round?8:0,0);
            var number=key.Child as TextBlock;
            if (number!=null) number.FontSize=18;
            return key;
        }
        // Flat manual-style drawing. Only the five controls RadioPilot uses stand out.
        void DrawWheel(Canvas c) {
            var rim=Color("#3A3F41"); var body=Color("#2B2F30"); var seam=Color("#4B5154"); var part=Color("#6B7275");
            ShapePath(c,"M24,86 L78,88 Q116,72 154,88 L208,86 Q216,116 208,146 L162,146 Q146,150 142,166 L136,210 H96 L90,166 Q86,150 70,146 L24,146 Q16,116 24,86Z",body);
            ShapePath(c,"M103,170 H129 L125,204 H107Z",Ink("road"));
            Circle(c,116,116,114,null,rim,20);
            Circle(c,116,116,95,null,seam,1.5);
            ShapePath(c,"M34,38 L49,53 M198,38 L183,53 M34,194 L49,179 M198,194 L183,179",null,Ink("road"),1.5);
            ShapePath(c,"M111,2 H121 V22 H111Z",Ink("white"));
            Circle(c,116,116,32,Color("#1F2223"),seam,1.5);
            Circle(c,116,116,22,null,seam,1);
            // D-pad arms point up, right, down, left. The order matches Wheel.Label.
            Circle(c,54,116,28,Color("#1F2223"));
            int[] arms={4,1,3,0};
            for(int i=0;i<4;i++) {
                var arm=ShapePath(c,"M47,95 Q47,93 49,93 H59 Q61,93 61,95 V107 L54,114 L47,107Z",part);
                arm.RenderTransform=new RotateTransform(i*90,54,116);
                highlights[arms[i]]=arm;
            }
            foreach(var pos in new[]{new Point(178,100),new Point(162,116),new Point(194,116)}) Circle(c,pos.X,pos.Y,6.5,seam);
            highlights[2]=Circle(c,178,132,8.5,Ink("white"));
        }

        // Lights the sign whose source the wheel is driving right now.
        void LightSign(string name,bool on) {
            var sign=Get<Border>(name+"Sign");
            Get<Border>(name+"Edge").BorderBrush=Ink(on?"white":"steel");
            TextElementColor(sign,on?"#F4F5F5":"#C6CBCD");
            var target=((SolidColorBrush)Ink(on?"blue":"plate")).Color;
            var brush=sign.Background as SolidColorBrush;
            if (!sign.IsVisible || brush==null) { sign.Background=new SolidColorBrush(target); return; }
            if (brush.IsFrozen) sign.Background=brush=brush.Clone();
            brush.BeginAnimation(SolidColorBrush.ColorProperty,new ColorAnimation(target,TimeSpan.FromMilliseconds(180)){
                EasingFunction=new QuadraticEase{EasingMode=EasingMode.EaseOut}});
        }
        static void TextElementColor(DependencyObject item,string color) {
            System.Windows.Documents.TextElement.SetForeground(item,Color(color));
        }
        void ShowSigns() {
            bool radio=linked && !music;
            bool player=linked ? music : !s.Imported;
            LightSign("Radio",radio); LightSign("Player",player);
            DrawPictogram("Radio",radio); DrawPictogram("Player",player);
            Text("PlayerName").Text=Player.Names[s.Player];
            bool exit=linked && s.Bindings[2]>=0;
            Text("RadioHint").Text=radio?L.ActiveSource:exit?L.PressKey:linked?"":L.Unlinked;
            Text("PlayerHint").Text=player?L.ActiveSource:exit?L.PressKey:linked?"":L.Unlinked;
            Get<ContentControl>("RadioSide").Content=radio || exit?SignSide(radio):null;
            Get<ContentControl>("PlayerSide").Content=player || exit?SignSide(player):null;
        }
        readonly bool[] lit=new bool[5];
        void PaintKey(int i) {
            highlights[i].Fill=lit[i]?Ink("yellow"):i==2?Ink("white"):Color("#6B7275");
            rowLabels[i].Foreground=Ink(lit[i]?"yellow":"white");
            if (tiles[i]==null) return;
            PaintTile(tiles[i],lit[i]?Ink("yellow"):i==2?Ink("white"):Brushes.Transparent,Ink(lit[i] || i==2?"ink":"white"));
            tiles[i].BorderThickness=new Thickness(lit[i] || i==2?0:1.5);
        }
        void Highlight(bool available) {
            for(int i=0;i<5;i++) {
                bool on=available && wheel.Down(s.Bindings[i]);
                if (lit[i]==on) continue;
                lit[i]=on;
                PaintKey(i);
            }
        }
    }
}
