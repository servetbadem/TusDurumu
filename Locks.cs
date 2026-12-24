using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using Microsoft.Win32;
class Locks:Form {
 [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr h);
 protected override bool ShowWithoutActivation {get{return true;}}
 protected override CreateParams CreateParams {get{var p=base.CreateParams;p.ExStyle|=0x080000A0;return p;}}
 NotifyIcon tray=new NotifyIcon();
 Timer tick=new Timer{Interval=100},hide=new Timer{Interval=1800};
 Icon[] icons=new Icon[4];
 int state=-1,changed;
 string[] names={"Caps Lock","Num Lock"};
 Color green=Color.FromArgb(83,238,173),grey=Color.FromArgb(196,202,216);
 bool On(int i){return (state&(1<<i))!=0;}
 string Status(int i){return On(i)?"AÇIK":"KAPALI";}
 void Display(int mask){
 changed=mask;
 var r=Screen.FromPoint(Cursor.Position).WorkingArea;
 Location=new Point(r.Left+(r.Width-Width)/2,r.Bottom-Height-55);
 Show();Invalidate();hide.Stop();hide.Start();
 }
 protected override void OnPaint(PaintEventArgs e){
 var g=e.Graphics;
 for(int i=0;i<2;i++){
 int y=14+i*41;
 using(var b=new SolidBrush(On(i)?green:grey)){
 if(On(i))g.FillEllipse(b,19,y+12,10,10);
 else using(var p=new Pen(b,2))g.DrawEllipse(p,19,y+12,10,10);
 g.DrawString(names[i],Font,Brushes.White,42,y+4);
 g.DrawString(Status(i),Font,b,190,y+4);
 if((changed&(1<<i))!=0)g.FillRectangle(b,0,y,4,34);
 }
 }}
 void Check(){
 int s=(Control.IsKeyLocked(Keys.CapsLock)?1:0)|(Control.IsKeyLocked(Keys.NumLock)?2:0);
 if(s==state)return;
 int diff=s^state;state=s;
 tray.Icon=icons[s];tray.Text=names[0]+" "+Status(0)+" | "+names[1]+" "+Status(1);
 Display(diff);
 }
 public Locks(){
 FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;StartPosition=FormStartPosition.Manual;
 DoubleBuffered=true;BackColor=Color.FromArgb(24,31,46);ClientSize=new Size(300,104);
 Font=new Font("Segoe UI",18,FontStyle.Bold,GraphicsUnit.Pixel);
 for(int s=0;s<4;s++)using(var bmp=new Bitmap(32,32))using(var g=Graphics.FromImage(bmp))using(var f=new Font("Arial",20,FontStyle.Bold,GraphicsUnit.Pixel)){
 for(int i=0;i<2;i++){
 bool active=(s&(1<<i))!=0;
 using(var b=new SolidBrush(active?green:BackColor))g.FillRectangle(b,i*16,0,16,32);
 g.DrawString(i==0?"C":"N",f,active?Brushes.Black:Brushes.White,i*16-3,4);
 }
 IntPtr h=bmp.GetHicon();using(var ic=Icon.FromHandle(h))icons[s]=(Icon)ic.Clone();DestroyIcon(h);
 }
 var menu=new ContextMenuStrip();
 menu.Items.Add("Durumu göster",null,delegate{Display(0);});
 const string key=@"Software\Microsoft\Windows\CurrentVersion\Run",name="TusDurumu";
 var auto=new ToolStripMenuItem("Windows ile başlat");
 using(var k=Registry.CurrentUser.OpenSubKey(key))auto.Checked=k!=null&&k.GetValue(name)!=null;
 auto.Click+=delegate{try{using(var k=Registry.CurrentUser.CreateSubKey(key)){
 if(auto.Checked)k.DeleteValue(name,false);else k.SetValue(name,"\""+Application.ExecutablePath+"\"");
 auto.Checked=!auto.Checked;}}catch(Exception ex){MessageBox.Show(ex.Message);}};
 menu.Items.Add(auto);
 menu.Items.Add("Çıkış",null,delegate{Application.ExitThread();});
 tray.ContextMenuStrip=menu;tray.MouseClick+=delegate(object o,MouseEventArgs e){if(e.Button==MouseButtons.Left)Display(0);};
 hide.Tick+=delegate{Hide();hide.Stop();};tick.Tick+=delegate{Check();};
 Check();tray.Visible=true;tick.Start();
 Application.ThreadExit+=delegate{tray.Dispose();foreach(var icon in icons)icon.Dispose();};
 }
 [STAThread] static void Main(){
 bool first;using(var m=new System.Threading.Mutex(true,"Local\\TusDurumu_9E3C2B18",out first)){
 Application.EnableVisualStyles();
 if(!first){MessageBox.Show("Caps Lock  "+(Control.IsKeyLocked(Keys.CapsLock)?"AÇIK":"KAPALI")+"\nNum Lock  "+(Control.IsKeyLocked(Keys.NumLock)?"AÇIK":"KAPALI"),"Tuş Durumu");return;}
 using(var form=new Locks())Application.Run();
 }}
}
