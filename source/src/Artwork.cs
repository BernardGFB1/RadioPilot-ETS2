using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace RadioPilot {
    partial class App {
        readonly Shape[] highlights=new Shape[5];
        static Brush Gradient(string a,string b,double angle=90) =>
            new LinearGradientBrush(((SolidColorBrush)Color(a)).Color,((SolidColorBrush)Color(b)).Color,angle);
        static void At(Canvas c,FrameworkElement item,double x,double y) {
            Canvas.SetLeft(item,x); Canvas.SetTop(item,y); c.Children.Add(item);
        }
        static Ellipse Circle(Canvas c,double x,double y,double r,Brush fill,string line=null,double w=1) {
            var e=new Ellipse{Width=r*2,Height=r*2,Fill=fill,Stroke=line==null?null:Color(line),StrokeThickness=w};
            At(c,e,x-r,y-r);
            return e;
        }
        static Shape ShapePath(Canvas c,string data,Brush fill,string line=null,double w=1) {
            var p=new System.Windows.Shapes.Path{Data=Geometry.Parse(data),Fill=fill,Stroke=line==null?null:Color(line),
                StrokeThickness=w,StrokeLineJoin=PenLineJoin.Round};
            c.Children.Add(p);
            return p;
        }
        static void Brand(Canvas c,double x,double y,Brush ink) {
            var p=ShapePath(c,"M0,15 L5,4 H10 L5,15 Z M7,20 L16,0 H21 L12,20 Z M16,16 L21,5 H26 L21,16 Z",ink);
            p.RenderTransform=new TranslateTransform(x,y);
        }
        void DrawHardware() {
            var album=Get<Canvas>("Record");
            var black=Color("#101113");
            var orange=Color("#FF854B");
            var grooves=new LinearGradientBrush{StartPoint=new Point(.15,0),EndPoint=new Point(.85,1)};
            string[] colors={"#19191A","#323335","#0F1012","#292A2D","#111214","#393A3B","#131416"};
            for(int i=0;i<colors.Length;i++) grooves.GradientStops.Add(new GradientStop(((SolidColorBrush)Color(colors[i])).Color,i/6d));
            Circle(album,137,139,125,black,"#090A0B",3);
            Circle(album,137,137,125,grooves,"#626366",.8);
            for (int r=121;r>45;r-=2)
                Circle(album,137,137,r,null,r%16==1?"#50666666":"#77030404",.8);
            Circle(album,137,137,45,null,"#666666",.5);
            Circle(album,137,137,42,Gradient("#FF9257","#F15C25",65),"#050606",1);
            Brand(album,124,104,black);
            Circle(album,137,137,4,black,"#FFC192",1);
            At(album,new TextBlock{Text="S T E R E O",FontFamily=new FontFamily("Consolas"),FontSize=8,Foreground=black},115,150);

            var c=Get<Canvas>("WheelArt");
            var metal=Gradient("#787D80","#242729",80);
            // Shift paddles sit behind the spokes.
            ShapePath(c,"M50,52 Q62,36 70,43 L77,135 H52Z M170,52 Q158,36 150,43 L143,135 H168Z",metal,"#777A7B",.7);
            ShapePath(c,"M57,57 H65 M154,57 H162 M158,53 V61",null,"#DAD9D7",1.3);
            Circle(c,110,99,92,null,"#060708",20);
            Circle(c,110,98,92,null,"#66686A",19);
            var grip=Circle(c,110,98,92,null,"#282A2E",17);
            grip.Stroke=Gradient("#45474A","#202225");
            Circle(c,110,98,76,null,"#747474",.7).StrokeDashArray=new DoubleCollection{3,4};
            ShapePath(c,"M105,5 Q110,4 115,5 L114,22 H106Z",orange);
            ShapePath(c,"M35,55 Q50,66 55,84 L48,126 Q41,127 32,142 Q12,100 35,55Z M185,55 Q170,66 165,84 L172,126 Q179,127 188,142 Q208,100 185,55Z",Gradient("#434548","#232426"),"#505356",1);
            for (int side=0;side<2;side++) for(int row=0;row<10;row++)
                for(int col=0;col<3;col++) {
                    int x=30+(int)(Math.Pow(row-4.5,2)*.24)+col*4;
                    Circle(c,side==0?x:220-x,75+row*5+(col%2)*2,1.1,black);
                }
            ShapePath(c,"M37,80 L78,84 Q110,90 142,84 L183,80 V116 L149,119 Q127,120 126,178 H94 Q93,120 71,119 L37,116Z",
                Gradient("#595C60","#2F3134"),"#858688",.9);
            ShapePath(c,"M85,126 L101,169 H119 L135,126 L110,111Z",black,"#696D71",1);
            ShapePath(c,"M105,170 L102,139 H118 L115,170Z",metal);
            ShapePath(c,"M39,78 L86,80 V115 L42,111 Z M181,78 L134,80 V115 L178,111Z",Gradient("#222527","#111214"),"#080A0A",1);
            Circle(c,110,98,37,Gradient("#707275","#232526"),"#0E0F10",1);
            Circle(c,110,98,32,Gradient("#393B3E","#171819"),"#888A8B",.8);
            Circle(c,110,98,24,black,"#525354",1);
            Brand(c,97,88,Color("#E4E5E5"));
            for(int i=0;i<6;i++) {
                double a=(i+.5)*Math.PI/3;
                Circle(c,110+27*Math.Cos(a),98+27*Math.Sin(a),2.1,black,"#838588",.7);
            }
            Circle(c,58,96,16,black,"#424445",1);
            string[] dirs={"M45,92 H55 V100 H45Z","M61,92 H71 V100 H61Z",null,"M54,99 H62 V109 H54Z","M54,83 H62 V93 H54Z"};
            for(int i=0;i<5;i++) if (i!=2) highlights[i]=ShapePath(c,dirs[i],Color("#66696D"));
            ShapePath(c,"M54,92 H62 V100 H54Z",Color("#66696D"));
            ShapePath(c,"M48,96 L51,94 V98Z M68,96 L65,94 V98Z M58,86 L56,89 H60Z M58,106 L56,103 H60Z",black);
            foreach(var pos in new[]{new Point(150,96),new Point(162,85),new Point(174,96)})
                Circle(c,pos.X,pos.Y,5.6,metal,"#07090A",1.1);
            highlights[2]=Circle(c,162,107,6,orange,"#0C0D0E",1.2);
            Circle(c,63,126,8,black,"#757679",1);
            Circle(c,157,126,8,black,"#757679",1);
            ShapePath(c,"M59,126 H67 M153,126 H161 M157,122 V130",null,"#BDBFC0",1);
        }
        readonly bool[] lit=new bool[5];
        void Highlight(bool available) {
            for(int i=0;i<5;i++) {
                bool on=available && wheel.Down(s.Bindings[i]);
                if (lit[i]==on) continue;
                lit[i]=on;
                highlights[i].Fill=Color(on?"#FFD9A2":i==2?"#FF854B":"#66696D");
                rowLabels[i].Foreground=Color(on?"#FF854B":"#EFEFEB");
            }
        }
    }
}
