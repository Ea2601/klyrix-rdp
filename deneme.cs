// Klyrix/rdp'yi gerçek Windows'ta açar, fareyle kullanır, donuyor mu diye bakar.
using System;using System.Collections;using System.Collections.Generic;using System.Diagnostics;using System.Drawing;using System.Drawing.Imaging;using System.IO;using System.Linq;using System.Reflection;using System.Runtime.InteropServices;using System.Threading;using System.Windows.Forms;
static class P{
 [DllImport("user32.dll")] static extern IntPtr SendMessageTimeout(IntPtr h,uint m,IntPtr w,IntPtr l,uint f,uint t,out IntPtr r);
 [DllImport("user32.dll")] static extern bool SetCursorPos(int x,int y);[DllImport("user32.dll")] static extern void mouse_event(uint f,int x,int y,int d,IntPtr e);
 [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();[DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetWindowText(IntPtr h,System.Text.StringBuilder s,int n);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr h,System.Text.StringBuilder s,int n);[DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out int pid);[DllImport("user32.dll")] static extern uint MapVirtualKey(uint c,uint t);[DllImport("user32.dll")] static extern void keybd_event(byte k,byte s,uint f,IntPtr e);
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
 static volatile bool sakin;static void Sunucu(){var l=new System.Net.HttpListener();l.Prefixes.Add("http://127.0.0.1:9400/");l.Start();new Thread(()=>{while(true){var c=l.GetContext();string y=c.Request.Url.AbsolutePath.Trim('/');if(y=="durum"){var z=System.Text.Encoding.ASCII.GetBytes(sakin?"1":"0");c.Response.OutputStream.Write(z,0,1);c.Response.Close();continue;}string renk=y=="0"?"#c00000":y=="1"?"#00a000":y=="2"?"#0000c0":"#888";string h="<!doctype html><title>"+y+"</title><body style='margin:0;background:"+renk+"'>"+(y=="2"?"":"<canvas id=c width=160 height=90 style='position:fixed;inset:0;width:100%;height:100%;opacity:.25'></canvas><script>const x=c.getContext('2d');let dur=0;setInterval(async()=>{dur=+(await(await fetch('/durum')).text())},400);setInterval(()=>{if(dur)return;const d=x.createImageData(160,90);for(let i=0;i<d.data.length;i+=4){d.data[i]=d.data[i+1]=d.data[i+2]=Math.random()*120;d.data[i+3]=255}x.putImageData(d,0,0)},60)</script>");var b=System.Text.Encoding.UTF8.GetBytes(h);try{c.Response.ContentType=y=="favicon.ico"?"image/x-icon":"text/html; charset=utf-8";c.Response.OutputStream.Write(b,0,b.Length);c.Response.Close();}catch{}}}){IsBackground=true}.Start();}
 static void Tus(params byte[] k){foreach(var x in k){keybd_event(x,(byte)MapVirtualKey(x,0),0,IntPtr.Zero);Thread.Sleep(30);}Thread.Sleep(60);for(int i=k.Length-1;i>=0;i--){keybd_event(k[i],(byte)MapVirtualKey(k[i],0),2,IntPtr.Zero);Thread.Sleep(20);}}
 static void Durum(string n,int once,int sure){if(once>0)Thread.Sleep(once);Web("__sifir()");Thread.Sleep(sure);string q="";In(()=>{var h=Host();var p=(IEnumerable)G(h,"Picked");q="durum "+G(h,"State")+", bekliyor "+G(h,"Blank")+", secili "+(p==null?"hepsi":string.Join("+",p.Cast<string>().Select(z=>z.Substring(0,1)).ToArray()))+", tam "+G(main,"Full")+", yer "+G(h,"placed")+", "+G(h,"Sent")+" "+G(h,"Note");});L("## "+n+" | "+q);Web("__bak()");In(()=>Host().GetType().GetMethod("Js",A).Invoke(Host(),new object[]{"tani("+(char)39+n.Split((char)32)[0]+(char)39+")"}));}
 static void Ikinci(){
  Click(Tool("cast"));Thread.Sleep(1300);var f=F("ShareForm");var sc=(Control)G(f,"screens");Func<int,Point> cip=i=>{var p=Point.Empty;In(()=>{var l=((IEnumerable)G(sc,"chips")).Cast<object>().ToList();var q=(Rectangle)G(l[i],"R");p=sc.PointToScreen(new Point(q.X+q.Width/2,q.Y+q.Height/2));});return p;};
  Click(cip(1));Thread.Sleep(400);Shot("secim");Click(Mid((Control)G(f,"agree")));Thread.Sleep(400);Click(Mid((Control)G(f,"go")));
  for(int i=0;i<60;i++){Thread.Sleep(500);if(!Alive()){L("*** DONDU");Stack();return;}if(G(Host(),"State").ToString()!="Starting")break;}var h=Host();L("yayin: "+G(h,"State")+" "+G(h,"Note")+" "+G(h,"Link"));if(G(h,"State").ToString()!="Live"){Shot("baslamadi");return;}
  string edge=@"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe";Process.Start(new ProcessStartInfo(edge,"--remote-debugging-port=9333 --remote-allow-origins=* --no-first-run --no-default-browser-check --disable-backgrounding-occluded-windows --disable-renderer-backgrounding --user-data-dir=\""+Path.Combine(Path.GetTempPath(),"izleyici")+"\" --window-size=700,500 --window-position=1200,560 "+G(h,"Link")){UseShellExecute=false});
  Thread.Sleep(7000);Web("document.getElementById('git').click()");Thread.Sleep(5000);Web(File.ReadAllText(Path.Combine(dir,"..","izleyici.js")));
  Rectangle cer=Rectangle.Empty;In(()=>{var a=new object[]{Rectangle.Empty};main.GetType().GetMethod("Frame",A).Invoke(main,a);cer=(Rectangle)a[0];});L("cerceve "+cer+" pencere "+main.Bounds);
  Durum("1 yalniz kirmizi",500,2500);Shot("s1");
  Click(cip(2));Durum("2 yayin surerken yesil eklendi",1500,2500);Shot("s2");
  In(()=>f.Close());Thread.Sleep(500);In(()=>main.Activate());Thread.Sleep(500);
  Point orta=Point.Empty;In(()=>orta=main.PointToScreen(new Point(200,300)));Click(orta);Thread.Sleep(500);
  L("on: "+Fore());Web("__sifir()");Tus(0x11,0x10,0x31);Thread.Sleep(1200);Web("__bak()");Durum("3 kirmizi tam ekran",2500,2500);Shot("s3");
  Web("__sifir()");Tus(0x11,0x10,0x33);Thread.Sleep(1500);Web("__bak()");Durum("4 secilmeyen mavi tam ekran",500,2000);Shot("s4");
  Web("__sifir()");Tus(0x11,0x12,0x0D);Thread.Sleep(1500);Web("__bak()");Durum("5 pencereye donus",1500,2500);Shot("s5");
  Web("__sifir()");var rn=new Random(1);int kac=0;for(var t=Stopwatch.StartNew();t.ElapsedMilliseconds<25000;kac++){int n=new[]{3,1,3,2,3}[kac%5];In(()=>{main.GetType().GetMethod("Solo",A).Invoke(main,new object[]{n});});Thread.Sleep(200+rn.Next(900));if(kac%4==3){Thread.Sleep(350);In(()=>main.GetType().GetMethod("ToggleFullScreen",A).Invoke(main,null));Thread.Sleep(200+rn.Next(600));}}L("## 6 hizli degisim "+kac+" kez");Web("__bak()");In(()=>Host().GetType().GetMethod("Js",A).Invoke(Host(),new object[]{"tani("+(char)39+"hizli"+(char)39+")"}));
  if((bool)G(main,"Full")){Thread.Sleep(600);In(()=>main.GetType().GetMethod("ToggleFullScreen",A).Invoke(main,null));}Durum("6b sonrasinda",2500,2500);
  In(()=>h.GetType().GetMethod("Pick").Invoke(h,new object[]{new[]{new string('c',32)}}));Durum("7 yalniz mavi (duragan sayfa)",2500,2500);Shot("s7");
  In(()=>main.WindowState=FormWindowState.Maximized);Durum("8 pencere buyutuldu",2500,2500);Shot("s8");In(()=>main.WindowState=FormWindowState.Normal);
  In(()=>{main.Location=new Point(main.Left+60,main.Top+40);});Durum("9 pencere tasindi",2000,2000);
  Point bas=Point.Empty;In(()=>{foreach(var p in ((IDictionary)G(main,"panes")).Values){var c=(Control)p;if(((string)G(G(p,"Server"),"Id"))[0]=='b')bas=c.PointToScreen(new Point(60,12));}});Move(bas);mouse_event(8,0,0,0,IntPtr.Zero);Thread.Sleep(60);mouse_event(16,0,0,0,IntPtr.Zero);Thread.Sleep(800);Shot("menu-yayin");Click(new Point(bas.X+70,bas.Y+22));Durum("10 basliktan: yalniz yesil",1800,2000);Shot("s10");
  In(()=>h.GetType().GetMethod("Pick").Invoke(h,new object[]{null}));Durum("11 pencerenin tamami",2500,2500);Shot("s11");
  sakin=true;Thread.Sleep(1500);In(()=>h.GetType().GetMethod("Pick").Invoke(h,new object[]{new[]{new string('a',32)}}));Durum("12 her sey duragan, yalniz kirmizi",2500,3000);
  In(()=>{var z=main.GetType().GetMethod("Solo",A);z.Invoke(main,new object[]{1});});Durum("13 duragan, kirmizi tam ekran",2500,3000);Shot("s13");In(()=>main.GetType().GetMethod("ToggleFullScreen",A).Invoke(main,null));Durum("14 duragan, pencere",2500,3000);Durum("15 duragan uzun bekleme",9000,4000);sakin=false;Durum("16 yeniden hareketli",2500,2500);
  In(()=>main.GetType().GetMethod("ShowShare",A).Invoke(main,null));Thread.Sleep(3000);Shot("s12");
  In(()=>h.GetType().GetMethod("Stop").Invoke(h,null));Thread.Sleep(2500);L("durdu "+G(h,"State")+" "+G(h,"Note"));Web("document.getElementById('baslik').textContent");Procs();}
 static void Run(bool full){
  try{
   for(int i=0;i<60&&main==null;i++){Thread.Sleep(500);try{main=Application.OpenForms.Cast<Form>().FirstOrDefault(x=>x.GetType().Name=="MainForm");}catch(InvalidOperationException){}}
   if(main==null){L("ana pencere acilmadi");Shot("acilmadi");Environment.Exit(2);}
   In(()=>mh=main.Handle);L("acildi "+main.Text+" | "+Environment.OSVersion+" | ekran "+Screen.PrimaryScreen.Bounds.Size);Thread.Sleep(15000);In(()=>main.Activate());Shot("ana");L("on: "+Fore());
   if(Environment.GetEnvironmentVariable("DENEME_TAM")=="2"){Ikinci();goto son;}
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
   son:L("kapatiliyor");try{foreach(var f in Directory.GetFiles(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"YanYanaRDP"),"*.dmp",SearchOption.AllDirectories)){L("dokum "+f);File.Copy(f,Path.Combine(dir,tag+"-"+Path.GetFileName(f)),true);}}catch(Exception e){L(e.Message);}main.BeginInvoke((Action)(()=>main.Close()));Thread.Sleep(7000);Shot("kapandi");Procs();
  }catch(Exception e){L("deneme hatasi "+e);Shot("hata");}
  try{File.Copy(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"YanYanaRDP","gunluk.txt"),Path.Combine(dir,tag+"-gunluk.txt"),true);}catch{}
  Process.GetCurrentProcess().Kill();}
 [STAThread] static void Main(string[] a){
  dir=Environment.GetEnvironmentVariable("DENEME_DIR");tag=Environment.GetEnvironmentVariable("DENEME_AD");var asm=Assembly.LoadFrom(Environment.GetEnvironmentVariable("DENEME_EXE"));
  if(a.Length==0){if(Environment.GetEnvironmentVariable("DENEME_TAM")=="2")Sunucu();ui=Thread.CurrentThread;AppDomain.CurrentDomain.ProcessExit+=(o,e)=>L("surec kapandi");new Thread(()=>Run(Environment.GetEnvironmentVariable("DENEME_TAM")=="1")){IsBackground=false}.Start();}
  else L("alt surec: "+string.Join(" ",a));
  asm.EntryPoint.Invoke(null,new object[]{a});}
}
