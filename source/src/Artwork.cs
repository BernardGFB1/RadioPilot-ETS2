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

        // One tile per input: an arrow for a D-pad direction, a number for a button.
        Border Tile(int key,bool strong) {
            var paint=Ink(strong?"ink":"white");
            FrameworkElement face;
            if (key>=128) face=new Path{Data=Geometry.Parse(ArrowUp),Fill=paint,RenderTransformOrigin=new Point(.5,.5),
                RenderTransform=new RotateTransform(key%4*90),HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
            else face=new TextBlock{Text=(key+1).ToString(),FontSize=15,FontWeight=FontWeights.SemiBold,Foreground=paint,Padding=new Thickness(0,2,0,0),
                HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
            return new Border{Width=28,Height=28,CornerRadius=new CornerRadius(5),BorderThickness=new Thickness(strong?0:1.5),
                BorderBrush=Ink("dim"),Background=strong?Ink("white"):Brushes.Transparent,Child=face};
        }
        static void PaintTile(Border tile,Brush back,Brush face) {
            tile.Background=back;
            var path=tile.Child as Path;
            if (path!=null) path.Fill=face; else ((TextBlock)tile.Child).Foreground=face;
        }
        StackPanel KeyFace(int key,Brush text,bool strong,string word=null) {
            var face=new StackPanel{Orientation=Orientation.Horizontal};
            face.Children.Add(new TextBlock{Text=word??(key<128?L.Button.Trim():L.Hat+(1+(key-128)/4)),FontSize=14,Foreground=text,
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
        // Black pictograms on a white field, as on motorway information signs.
        void DrawPictogram(string name,bool active) {
            var c=Get<Canvas>(name+"Art");
            c.Children.Clear();
            var ink=Ink("ink"); var field=active?Ink("white"):Color("#8D9395");
            c.Children.Add(new Border{Width=64,Height=64,CornerRadius=new CornerRadius(4),Background=field});
            if (name=="Radio") {
                ShapePath(c,"M17,28 L45,13",null,ink,3);
                ShapePath(c,"M13,26 H51 Q54,26 54,29 V49 Q54,52 51,52 H13 Q10,52 10,49 V29 Q10,26 13,26Z",ink);
                Circle(c,22,39,7.5,field); Circle(c,22,39,3,ink);
                ShapePath(c,"M34,33 H49 V37 H34Z M34,42 H38 V46 H34Z M42,42 H49 V46 H42Z",field);
            } else {
                ShapePath(c,"M23,18 L51,11 V41 H46.5 V21.1 L27.5,25.9 V47 H23Z",ink);
                foreach(var x in new[]{new Point(19.5,47),new Point(43,41)}) {
                    var head=new Ellipse{Width=17,Height=12.5,Fill=ink,RenderTransformOrigin=new Point(.5,.5),RenderTransform=new RotateTransform(-18)};
                    At(c,head,x.X-8.5,x.Y-6.25);
                }
            }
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
            Text("RadioHint").Text=radio?L.ActiveSource:linked?"":L.Unlinked;
            Text("PlayerHint").Text=player?L.ActiveSource:linked?"":L.Unlinked;
            Get<ContentControl>("RadioExit").Content=exit && music?KeyFace(s.Bindings[2],Ink("dim"),true,L.PressKey):null;
            Get<ContentControl>("PlayerExit").Content=exit && !music?KeyFace(s.Bindings[2],Ink("dim"),true,L.PressKey):null;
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
