using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Threading;
using System.Linq;
using System.IO;
using System.Text;
using System.Reflection;
[assembly:AssemblyVersion("0.1.0.0")]
class Bal {
    [StructLayout(LayoutKind.Sequential)] struct Rect { public int left,top,right,bottom; }
    [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr h,out Rect r);
    [DllImport("user32.dll")] static extern bool ClientToScreen(IntPtr h,ref Point p);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] static extern bool SetCursorPos(int x,int y);
    [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Point p);
    [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr h,int flag);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int key);
    [DllImport("user32.dll")] static extern IntPtr SetThreadDpiAwarenessContext(IntPtr mode);
    [DllImport("user32.dll")] static extern void mouse_event(uint flags,uint x,uint y,uint data,UIntPtr extra);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode)] static extern int GetPackageFamilyName(IntPtr process,ref uint size,StringBuilder name);
    const string Family="PlayStack.Balatro_3wcqaesafpzfy";
    static IntPtr win;
    static Rectangle view;
    static void Check(bool ok,string reason) { if(!ok) throw new Exception(reason); }
    static bool Match(Process p) {
        try {
            uint n=256;
            var name=new StringBuilder((int)n);
            return p.MainWindowHandle!=IntPtr.Zero && GetPackageFamilyName(p.Handle,ref n,name)==0 &&
                name.ToString().Equals(Family,StringComparison.OrdinalIgnoreCase);
        } catch { return false; }
    }
    static Rectangle Bounds() {
        Rect r; Point p=new Point();
        Check(GetClientRect(win,out r) && ClientToScreen(win,ref p),"Window unavailable");
        Check(r.right>=960 && Math.Abs(r.right*9-r.bottom*16)<=16,"Requires a 16:9 client, at least 960x540");
        return new Rectangle(p.X,p.Y,r.right,r.bottom);
    }
    static void Guard() {
        Check(GetAsyncKeyState(27)>=0 && GetForegroundWindow()==win && Bounds()==view,"Stopped: Escape, focus or geometry changed");
    }
    static Point At(int x,int y) {
        Check(x>=0 && x<1920 && y>=0 && y<1080,"Outside game");
        return new Point(view.Left+x*view.Width/1920,view.Top+y*view.Height/1080);
    }
    static void Move(int x,int y) {
        Guard(); var p=At(x,y);
        Check(GetAncestor(WindowFromPoint(p),2)==win && SetCursorPos(p.X,p.Y),"Obstructed target");
        Thread.Sleep(45); Guard();
        Check(System.Windows.Forms.Cursor.Position==p && GetAncestor(WindowFromPoint(p),2)==win,"Pointer moved");
    }
    static void Click(int x,int y,bool right) {
        Move(x,y);
        mouse_event(right?8u:2u,0,0,0,UIntPtr.Zero);
        try { Thread.Sleep(48); } finally { mouse_event(right?16u:4u,0,0,0,UIntPtr.Zero); }
        Thread.Sleep(110);
    }
    static Bitmap Frame() {
        Guard();
        using(var b=new Bitmap(view.Width,view.Height)) {
            using(var g=Graphics.FromImage(b)) g.CopyFromScreen(view.Location,Point.Empty,view.Size);
            Guard(); return new Bitmap(b,1920,1080);
        }
    }
    static int X(int i) { return 584+(i-1)*127; }
    static bool White(Bitmap b,int x,int y) {
        int count=0;
        for(int dx=-36;dx<=36;dx+=4) for(int dy=0;dy<12;dy+=3) {
            var c=b.GetPixel(x+dx,y+dy);
            if(c.R>205 && c.G>205 && c.B>205) count++;
        }
        return count>31;
    }
    static int Hand(Bitmap b) {
        int mask=0;
        for(int i=1;i<=8;i++) {
            Check(White(b,X(i),664),"Expected eight standard face-up cards");
            if(White(b,X(i),614)) mask|=1<<(i-1);
        }
        return mask;
    }
    static int[] Cards(string arg) {
        var a=arg.Split(',').Select(int.Parse).ToArray();
        Check(a.Length<=5 && a.All(i=>i>=1 && i<=8) && a.Distinct().Count()==a.Length,"Use 1-5 distinct positions from 1 to 8");
        return a;
    }
    static void Test() {
        view=new Rectangle(-1920,20,1280,720);
        Check(At(960,540)==new Point(-1280,380),"Scaling");
        foreach(var bad in new[]{"0","9","1,1","1,2,3,4,5,6","x"}) {
            bool rejected=false; try {Cards(bad);}catch{rejected=true;} Check(rejected,"Input validation");
        }
        using(var b=new Bitmap(1920,1080)) using(var g=Graphics.FromImage(b)) {
            for(int mask=0;mask<256;mask++) {
                g.Clear(Color.DarkGreen);
                for(int i=1;i<=8;i++) g.FillRectangle(Brushes.White,X(i)-55,(mask&(1<<(i-1)))==0?644:594,110,185);
                Check(Hand(b)==mask,"Selection mask");
            }
        }
        Console.WriteLine("PASS: coordinates, invalid input, 256 synthetic selections");
    }
    static int Main(string[] a) {
        try {
            if(a.Length==0 || a[0]=="help") {
                Console.WriteLine("bal 0.1.0 | status | shot FILE.png | inspect | select/play/discard 1,3,4,5,8 [FILE.png] | click/hover X Y [FILE.png] | test");
                return 0;
            }
            string op=a[0];
            if(op=="test"){Test();return 0;}
            bool hand=new[]{"select","play","discard"}.Contains(op);
            bool pointer=op=="click" || op=="hover";
            int n=hand?2:pointer?3:1;
            Check(hand||pointer||op=="status"||op=="inspect"||op=="shot","Unknown command");
            Check(a.Length==n || a.Length==n+1,"Wrong argument count");
            string file=a.Length>n?a[n]:null;
            Check(op!="shot"||file!=null,"Provide output PNG");
            if(file!=null) Check(file.EndsWith(".png",StringComparison.OrdinalIgnoreCase)&&!File.Exists(file)&&Directory.Exists(Path.GetDirectoryName(Path.GetFullPath(file))),"Use a new PNG path");
            int[] ids=hand?Cards(a[1]):null;
            int x=pointer?int.Parse(a[1]):0,y=pointer?int.Parse(a[2]):0;
            SetThreadDpiAwarenessContext(new IntPtr(-4));
            var games=Process.GetProcessesByName("love").Where(Match).ToArray();
            Check(games.Length==1,"Expected one running Microsoft Store Balatro window");
            win=games[0].MainWindowHandle;
            if(op=="status"){Console.WriteLine("Store Balatro detected");return 0;}
            if(GetForegroundWindow()!=win){SetForegroundWindow(win);Thread.Sleep(420);}
            view=Bounds(); Guard();
            if(pointer){if(op=="click") Click(x,y,false);else Move(x,y);}
            if(hand || op=="inspect") {
                Move(1050,360); Thread.Sleep(260);
                int before;
                using(var b=Frame()) before=Hand(b);
                if(op=="inspect") Console.WriteLine("{\"selected\":["+String.Join(",",Enumerable.Range(1,8).Where(i=>(before&(1<<(i-1)))!=0))+"]}");
                else {
                    int wanted=ids.Sum(i=>1<<(i-1));
                    for(int pass=1;pass>=0;pass--)
                        for(int i=1;i<=8;i++) {
                            int bit=1<<(i-1);
                            if(((before^wanted)&bit)!=0 && ((before&bit)!=0?1:0)==pass) Click(X(i),730,false);
                        }
                    Move(1050,360);Thread.Sleep(240);
                    using(var b=Frame()) {
                        Check(Hand(b)==wanted,"Selection mismatch; no hand submitted");
                        if(op!="select") {
                            bool play=op=="play";
                            var c=b.GetPixel(play?760:1190,980);
                            Check(play?c.B>170 && c.R<100:c.R>170 && c.B<140,"Action unavailable");
                            Click(play?830:1250,950,false);
                        }
                    }
                    Console.WriteLine("Input sent: "+op+" "+a[1]);
                }
            }
            if(file!=null) {
                Thread.Sleep(hand?1700:350);
                using(var b=Frame()) using(var f=File.Open(file,FileMode.CreateNew)) b.Save(f,ImageFormat.Png);
            }
            return 0;
        } catch(Exception e) {Console.Error.WriteLine(e.Message);return 1;}
    }
}
