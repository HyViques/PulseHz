using System;
using System.Runtime.InteropServices;
using System.Diagnostics;
using System.Text;
using System.Collections.Generic;
using System.Linq;
using System.IO;
class PanelInfo {
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern bool EnumDisplayDevices(string device,int index,byte[] info,int flags);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern bool EnumDisplaySettings(string name,int index,byte[] mode);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int ChangeDisplaySettingsEx(string name,byte[] mode,IntPtr hwnd,int flags,IntPtr param);
 public string name,id,title;
 public int width,height,hz,x,y;
 public bool primary;
 public List<int> rates=new List<int>();
 static string Str(byte[] b,int start,int size){return Encoding.Unicode.GetString(b,start,size).Split('\0')[0];}
 static byte[] Device(string parent,int i){
  var b=new byte[840];BitConverter.GetBytes(b.Length).CopyTo(b,0);
  return EnumDisplayDevices(parent,i,b,1)?b:null;
 }
 byte[] Mode(int i){
  var m=new byte[220];m[68]=220;
  return EnumDisplaySettings(name,i,m)?m:null;
 }
 static int Num(byte[] b,int offset){return BitConverter.ToInt32(b,offset);}
 public static IEnumerable<PanelInfo> All(bool full){
  for(int i=0;;i++){
   var a=Device(null,i);if(a==null)yield break;
   int flags=Num(a,324);if((flags&1)==0)continue;
   var p=new PanelInfo();p.name=Str(a,4,64);
   var m=p.Mode(-1);if(m==null)continue;
   var child=Device(p.name,0);if(child==null)continue;
   p.id=Str(child,328,256);if(p.id.Length==0)p.id=p.name;
   p.x=Num(m,76);p.y=Num(m,80);p.primary=(flags&4)!=0;
   p.title=Lang.T("显示器 ")+p.name.Substring(11)+((flags&4)!=0?Lang.T("   ·   主屏"):Lang.T("   ·   扩展屏"));
   p.width=Num(m,172);p.height=Num(m,176);p.hz=Num(m,184);
   if(full)for(int n=0;;n++){
    var x=p.Mode(n);if(x==null)break;
    int f=Num(x,184);
    if(Num(x,172)==p.width&&Num(x,176)==p.height&&Num(x,168)==Num(m,168)&&Num(x,180)==Num(m,180)&&f>1&&!p.rates.Contains(f))p.rates.Add(f);
   }
   yield return p;
  }
 }
 public bool Set(int rate,bool test){
  var m=Mode(-1);if(m==null||Num(m,172)!=width||Num(m,176)!=height)return false;
  BitConverter.GetBytes(0x400000).CopyTo(m,72);BitConverter.GetBytes(rate).CopyTo(m,184);
  if(ChangeDisplaySettingsEx(name,m,IntPtr.Zero,2,IntPtr.Zero)!=0)return false;
  if(test)return true;
  return ChangeDisplaySettingsEx(name,m,IntPtr.Zero,0,IntPtr.Zero)==0&&Num(Mode(-1)??new byte[220],184)==rate;
 }
}
class Apps {
 [DllImport("kernel32.dll")] static extern IntPtr OpenProcess(int access,bool inherit,int id);
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode)] static extern bool QueryFullProcessImageName(IntPtr h,int flags,StringBuilder path,ref int size);
 [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
 public static string Exe(Process p){
  var h=OpenProcess(4096,false,p.Id);if(h==IntPtr.Zero)return "";
  try{int len=2048;var b=new StringBuilder(len);return QueryFullProcessImageName(h,0,b,ref len)?b.ToString():"";}finally{CloseHandle(h);}
 }
 static bool IsWarshipsLauncher(string path){
  return string.Equals(Path.GetFileName(path),"WorldOfWarships.exe",StringComparison.OrdinalIgnoreCase);
 }
 static string WarshipsRoot(string path){
  if(IsWarshipsLauncher(path))return Path.GetDirectoryName(path);
  if(!Path.GetFileName(path).Equals("WorldOfWarships64.exe",StringComparison.OrdinalIgnoreCase))return null;
  var folder=Directory.GetParent(path);
  if(folder==null||folder.Parent==null||folder.Parent.Parent==null||folder.Parent.Parent.Parent==null)return null;
  if(!folder.Name.Equals("bin64",StringComparison.OrdinalIgnoreCase)||!folder.Parent.Name.All(char.IsDigit)
   ||!folder.Parent.Parent.Name.Equals("bin",StringComparison.OrdinalIgnoreCase))return null;
  return folder.Parent.Parent.Parent.FullName;
 }
 public static bool Matches(string configured,string actual){
  if(string.IsNullOrEmpty(actual))return false;
  var install=WarshipsRoot(configured);
  if(install==null)return string.Equals(configured,actual,StringComparison.OrdinalIgnoreCase);
  // The short-lived launcher hands off to bin/<build>/bin64/WorldOfWarships64.exe.
  var root=Path.Combine(install,"bin")+Path.DirectorySeparatorChar;
  if(!actual.StartsWith(root,StringComparison.OrdinalIgnoreCase))return false;
  var parts=actual.Substring(root.Length).Split(Path.DirectorySeparatorChar);
  return parts.Length==3&&parts[0].Length>0&&parts[0].All(char.IsDigit)
   &&parts[1].Equals("bin64",StringComparison.OrdinalIgnoreCase)
   &&parts[2].Equals("WorldOfWarships64.exe",StringComparison.OrdinalIgnoreCase);
 }
 public static bool Running(string path){
  string name=IsWarshipsLauncher(path)?"WorldOfWarships64":Path.GetFileNameWithoutExtension(path);
  bool found=false;
  foreach(var p in Process.GetProcessesByName(name))using(p){
   if(Matches(path,Exe(p)))found=true;
  }
  return found;
 }
}
