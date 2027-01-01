// Klyrix/rdp'yi gerçek Windows'ta açar, fareyle kullanır, donuyor mu diye bakar.
using System;using System.Collections;using System.Collections.Generic;using System.Diagnostics;using System.Drawing;using System.Drawing.Imaging;using System.IO;using System.Linq;using System.Reflection;using System.Runtime.InteropServices;using System.Threading;using System.Windows.Forms;
static class P{
 [DllImport("user32.dll")] static extern IntPtr SendMessageTimeout(IntPtr h,uint m,IntPtr w,IntPtr l,uint f,uint t,out IntPtr r);
 [DllImport("user32.dll")] static extern bool SetCursorPos(int x,int y);[DllImport("user32.dll")] static extern void mouse_event(uint f,int x,int y,int d,IntPtr e);
 [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();[DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr h,System.Text.StringBuilder s,int n);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr h,System.Text.StringBuilder s,int n);[DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out int pid);[DllImport("user32.dll")] static extern void keybd_event(byte k,byte s,uint f,IntPtr e);
 const BindingFlags A=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.FlattenHierarchy;
 static string dir,tag;static Thread ui;static Form main;static IntPtr mh;static readonly object k=new object();static Stopwatch sw=Stopwatch.StartNew();
 static void L(string s){lock(k){File.AppendAllText(Path.Combine(dir,tag+".txt"),sw.Elapsed.TotalSeconds.ToString("000.0 ")+s+"\r\n");}}
 static void Shot(string n){try{var b=Screen.PrimaryScreen.Bounds;using(var m=new Bitmap(b.Width,b.Height)){using(var g=Graphics.FromImage(m))g.CopyFromScreen(b.Location,Point.Empty,b.Size);m.Save(Path.Combine(dir,tag+"-"+n+".png"),ImageFormat.Png);}}catch(Exception e){L("goruntu alinamadi "+n+": "+e.Message);}}
 static object G(object o,string n){for(var t=o as Type??o.GetType();t!=null;t=t.BaseType){var f=t.GetField(n,A);if(f!=null)return f.GetValue(o is Type?null:o);var p=t.GetProperty(n,A);if(p!=null)return p.GetValue(o is Type?null:o,null);}throw new Exception("yok: "+n);}
 static bool Alive(){IntPtr r;return SendMessageTimeout(mh,0,IntPtr.Zero,IntPtr.Zero,2,5000,out r)!=IntPtr.Zero;}
 static bool In(Action a){var d=new ManualResetEvent(false);Exception x=null;main.BeginInvoke((Action)(()=>{try{a();}catch(Exception e){x=e;}d.Set();}));if(!d.WaitOne(8000)){L("ARAYUZ YANIT VERMEDI");return false;}if(x!=null)L("hata: "+x.Message);return x==null;}
 static void Move(Point p){SetCursorPos(p.X,p.Y);Thread.Sleep(120);}
 static void Click(Point p){Move(p);mouse_event(2,0,0,0,IntPtr.Zero);Thread.Sleep(70);mouse_event(4,0,0,0,IntPtr.Zero);Thread.Sleep(250);}
 static Point Mid(Control c){var p=Point.Empty;In(()=>p=c.PointToScreen(new Point(c.Width/2,c.Height/2)));return p;}
 static Point Tool(string kind){var p=Point.Empty;In(()=>{var b=(Control)G(main,"bar");foreach(var i in (IEnumerable)G(b,"items"))if((string)G(i,"Kind")==kind){var r=(Rectangle)G(i,"R");p=b.PointToScreen(new Point(r.X+r.Width/2,r.Y+r.Height/2));}});return p;}
 static Form F(string type){Form f=null;In(()=>f=Application.OpenForms.Cast<Form>().LastOrDefault(x=>x.GetType().Name==type));return f;}
 static string Fore(){var h=GetForegroundWindow();var s=new System.Text.StringBuilder(200);GetWindowText(h,s,200);int pid;GetWindowThreadProcessId(h,out pid);string n="?";try{n=Process.GetProcessById(pid).ProcessName;}catch{}var c=new System.Text.StringBuilder(200);GetClassName(h,c,200);string f="";if(pid==Process.GetCurrentProcess().Id){var q=Control.FromHandle(h);f=" ana/"+(q==null?"?":q.GetType().Name);}return n+f+" \""+s+"\" "+c.ToString().Split('.')[0];}
 #pragma warning disable 618
 static void Stack(){try{ui.Suspend();var t=new StackTrace(ui,false);ui.Resume();L("arayuz yigini:\r\n"+t);}catch(Exception e){L("yigin alinamadi "+e.Message);}}
 static object Host(){var s=G(main,"share");return s==null?null:G(s,"Host");}
 static bool Cast(string n,int secs){
  Click(Tool("cast"));Thread.Sleep(1200);var f=F("ShareForm");if(f==null){L("yayin penceresi acilmadi");Shot(n+"-yok");return false;}
  Shot(n+"-pencere");Click(Mid((Control)G(f,"agree")));Thread.Sleep(500);L("onay: "+G(G(f,"agree"),"Checked"));Click(Mid((Control)G(f,"go")));
  for(int i=0;i<secs;i++){Thread.Sleep(1000);if(!Alive()){L("*** DONDU, "+(i+1)+". saniye");Shot(n+"-dondu");Stack();Thread.Sleep(8000);L("8 sn sonra: "+(Alive()?"acildi":"hala donuk"));if(!Alive()){Stack();return false;}}
   var h=Host();string st=G(h,"State").ToString();if(i<8||i%5==0||st=="Live")L(st+" | on: "+Fore()+" | baslik: "+main.Text+" | not: "+G(h,"Note"));
   if(i==1||i==4||i==10)Shot(n+"-"+(i+1)+"sn");if(st=="Live"){L("LINK "+G(h,"Link"));for(int q=0;q<7;q++){Thread.Sleep(500);L("  sonra on: "+Fore());}return true;}if(st=="Off"){Shot(n+"-basarisiz");return false;}}
  L("sure doldu");Shot(n+"-sure");return false;}
 static void Web(string js){try{string list=new System.Net.WebClient{Encoding=System.Text.Encoding.UTF8}.DownloadString("http://127.0.0.1:9333/json");var m=System.Text.RegularExpressions.Regex.Matches(list,"\"type\": \"page\",[^}]*?\"url\": \"([^\"]*)\",[^}]*?\"webSocketDebuggerUrl\": \"([^\"]*)\"");string u=null;foreach(System.Text.RegularExpressions.Match x in m)if(x.Groups[1].Value.Contains("izle."))u=x.Groups[2].Value;if(u==null){L("izleyici sayfasi bulunamadi: "+list.Substring(0,Math.Min(600,list.Length)));return;}
  using(var w=new System.Net.WebSockets.ClientWebSocket()){w.ConnectAsync(new Uri(u),CancellationToken.None).Wait(5000);var ser=new System.Web.Script.Serialization.JavaScriptSerializer();var q=System.Text.Encoding.UTF8.GetBytes("{\"id\":1,\"method\":\"Runtime.evaluate\",\"params\":{\"userGesture\":true,\"returnByValue\":true,\"expression\":"+ser.Serialize(js)+"}}");w.SendAsync(new ArraySegment<byte>(q),System.Net.WebSockets.WebSocketMessageType.Text,true,CancellationToken.None).Wait(5000);var b=new byte[20000];var t=w.ReceiveAsync(new ArraySegment<byte>(b),CancellationToken.None);t.Wait(5000);L("izleyici: "+System.Text.Encoding.UTF8.GetString(b,0,t.Result.Count));}}catch(Exception e){L("izleyici okunamadi: "+e.GetBaseException().Message);}}
 static void Procs(){L("surecler: "+string.Join(", ",Process.GetProcesses().Where(p=>p.ProcessName.StartsWith("deneme")||p.ProcessName=="msedgewebview2").GroupBy(p=>p.ProcessName).Select(g=>g.Key+" x"+g.Count()).ToArray()));}
 static void Ui(){
  Click(Tool("layouts"));Thread.Sleep(700);var pop=main.GetType().Assembly.GetType("YanYanaRdp.Pop");L("menu acik: "+G(pop,"IsOpen")+" | on: "+Fore());Shot("menu");
  Rectangle c=Rectangle.Empty;In(()=>c=main.RectangleToScreen(main.ClientRectangle));Click(new Point(c.X+c.Width/2,c.Y+c.Height*3/4));Thread.Sleep(900);L("web sayfasina tiklayinca menu acik mi: "+G(pop,"IsOpen"));Shot("menu-kapandi");
  Click(Tool("gear"));Thread.Sleep(1300);var f=F("SettingsForm");if(f==null){L("ayarlar acilmadi");return;}Shot("ayarlar");
  Point a=Point.Empty,b=Point.Empty;In(()=>a=f.Location);Move(new Point(a.X+250,a.Y+20));mouse_event(2,0,0,0,IntPtr.Zero);Thread.Sleep(150);for(int i=1;i<=10;i++){SetCursorPos(a.X+250+i*9,a.Y+20+i*6);Thread.Sleep(30);}mouse_event(4,0,0,0,IntPtr.Zero);Thread.Sleep(500);In(()=>b=f.Location);L("baslikdan surukleme: "+a+" -> "+b);
  In(()=>f.GetType().GetMethod("Open",A,null,new[]{typeof(string)},null).Invoke(f,new object[]{"Kısayollar"}));Thread.Sleep(500);Shot("ayarlar-2");
  int w=0;In(()=>w=f.Width);Click(new Point(b.X+w-60,b.Y+22));Thread.Sleep(1000);L("kucultme: "+f.WindowState);In(()=>{f.WindowState=FormWindowState.Normal;f.Close();});Thread.Sleep(500);}
 static void Run(bool full){
  try{
   for(int i=0;i<60&&main==null;i++){Thread.Sleep(500);try{main=Application.OpenForms.Cast<Form>().FirstOrDefault(x=>x.GetType().Name=="MainForm");}catch(InvalidOperationException){}}
   if(main==null){L("ana pencere acilmadi");Shot("acilmadi");Environment.Exit(2);}
   In(()=>mh=main.Handle);L("acildi "+main.Text+" | "+Environment.OSVersion+" | ekran "+Screen.PrimaryScreen.Bounds.Size);Thread.Sleep(15000);In(()=>main.Activate());Shot("ana");L("on: "+Fore());
   if(full)Ui();
   bool ok=Cast("yayin",100);Procs();
   if(ok){Thread.Sleep(3500);Shot("yayinda");var h=Host();string link=(string)G(h,"Link");
    string edge=@"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe";var v=Process.Start(new ProcessStartInfo(edge,"--remote-debugging-port=9333 --remote-allow-origins=* --no-first-run --no-default-browser-check --disable-features=msEdgeSidebarV2 --user-data-dir=\""+Path.Combine(Path.GetTempPath(),"izleyici")+"\" --window-size=900,620 --window-position=980,420 "+link){UseShellExecute=false});
    for(int i=0;i<30;i++){Thread.Sleep(1000);if(!Alive()){L("*** IZLERKEN DONDU");Stack();break;}if(i%5==4)L("izleyici "+G(h,"Viewers")+", bps "+G(h,"Bps")+", durum "+G(h,"State")+", not: "+G(h,"Note"));if(i==5)Web("document.getElementById('baslik').textContent+' '+!document.getElementById('f').hidden+(document.getElementById('git').click(),'')");if(i==14||i==24)Web("(()=>{const v=document.getElementById('v'),s=v.srcObject;return [document.body.className,v.videoWidth+'x'+v.videoHeight,v.currentTime.toFixed(1),s?s.getTracks().map(t=>t.kind+(t.muted?'-sessiz':'')).join('+'):'yok'].join(' | ')})()");if(i==14||i==24)Shot("izleniyor-"+i);}
    In(()=>{var p=(PictureBox)G(G(main,"share"),"preview");L("onizleme: "+(p.Image==null?"yok":p.Image.Size.ToString()));});
    string vs="(()=>{const v=document.getElementById('v');return [document.body.className,v.videoWidth+'x'+v.videoHeight,v.currentTime.toFixed(1)].join(' | ')})()";
    In(()=>((Form)G(main,"share")).Close());Thread.Sleep(600);In(()=>main.Activate());Thread.Sleep(600);L("yayin penceresi kapali, durum "+G(Host(),"State")+", on: "+Fore());
    In(()=>main.GetType().GetMethod("ToggleFullScreen",A).Invoke(main,null));for(int q=0;q<8;q++){Thread.Sleep(500);L("  durum "+G(Host(),"State"));}L("tam ekran: "+G(main,"Full")+", canli mi "+Alive()+", on: "+Fore());Web(vs);for(int q=0;q<6;q++){Thread.Sleep(3000);L("  on: "+Fore()+" durum "+G(Host(),"State")+", surdurme "+G(Host(),"again")+", izleyici "+G(Host(),"Viewers")+", not: "+G(Host(),"Note"));Web(vs);}Shot("tamekran");
    In(()=>main.GetType().GetMethod("ToggleFullScreen",A).Invoke(main,null));for(int q=0;q<6;q++){Thread.Sleep(2500);L("  pencere, durum "+G(Host(),"State")+", izleyici "+G(Host(),"Viewers"));Web(vs);}Shot("geri");
    In(()=>main.GetType().GetMethod("ShowShare",A).Invoke(main,null));Thread.Sleep(2500);Shot("yeniden-acildi");In(()=>h.GetType().GetMethod("Stop").Invoke(h,null));Thread.Sleep(3000);L("durdurunca: "+G(h,"State"));Web("document.getElementById('baslik').textContent");Shot("durdu");Procs();try{v.Kill();}catch{}
    if(full){bool again=Cast("ikinci",60);L("ikinci yayin: "+again);if(again){for(int q=0;q<3;q++){Thread.Sleep(3000);L("  ikinci durum "+G(Host(),"State"));}In(()=>main.GetType().GetMethod("ToggleFullScreen",A).Invoke(main,null));for(int q=0;q<5;q++){Thread.Sleep(1500);L("  ikinci, tam ekran, durum "+G(Host(),"State"));}}Shot("ikinci-son");}
   }
   L("kapatiliyor");try{foreach(var f in Directory.GetFiles(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"YanYanaRDP"),"*.dmp",SearchOption.AllDirectories)){L("dokum "+f);File.Copy(f,Path.Combine(dir,tag+"-"+Path.GetFileName(f)),true);}}catch(Exception e){L(e.Message);}main.BeginInvoke((Action)(()=>main.Close()));Thread.Sleep(7000);Shot("kapandi");Procs();
  }catch(Exception e){L("deneme hatasi "+e);Shot("hata");}
  try{File.Copy(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"YanYanaRDP","gunluk.txt"),Path.Combine(dir,tag+"-gunluk.txt"),true);}catch{}
  Process.GetCurrentProcess().Kill();}
 [STAThread] static void Main(string[] a){
  dir=Environment.GetEnvironmentVariable("DENEME_DIR");tag=Environment.GetEnvironmentVariable("DENEME_AD");var asm=Assembly.LoadFrom(Environment.GetEnvironmentVariable("DENEME_EXE"));
  if(a.Length==0){ui=Thread.CurrentThread;AppDomain.CurrentDomain.ProcessExit+=(o,e)=>L("surec kapandi");new Thread(()=>Run(Environment.GetEnvironmentVariable("DENEME_TAM")=="1")){IsBackground=false}.Start();}
  else L("alt surec: "+string.Join(" ",a));
  asm.EntryPoint.Invoke(null,new object[]{a});}
}
