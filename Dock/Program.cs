using Microsoft.CommandPalette.Extensions;
using Microsoft.CommandPalette.Extensions.Toolkit;
using System.Runtime.InteropServices;
using System.Diagnostics;
[ComVisible(true),Guid("A39183F9-A644-4135-946B-88A374F34688"),ComDefaultInterface(typeof(IExtension))]
public sealed partial class Extension : IExtension, IDisposable {
 public ManualResetEvent done=new(false);
 readonly Provider provider=new();
 public object GetProvider(ProviderType type)=>type==ProviderType.Commands?provider:null;
 public void Dispose(){provider.Stop();done.Set();}
 [MTAThread] static void Main(string[] args){
  var ext=new Extension();
  if(args.Contains("--check")){File.WriteAllText(Path.Combine(Path.GetTempPath(),"PulseCheck.txt"),ext.provider.TopLevelCommands()[0].Title+" "+ext.provider.GetDockBands()[0].Title);return;}
  if(args.Contains("--open")){
   ((AnonymousCommand)ext.provider.TopLevelCommands()[0].Command).Invoke();
   return;
  }
  using var server=new ExtensionServer();
  server.RegisterExtension(()=>ext);
  ext.done.WaitOne();
 }
}
internal sealed partial class Provider:CommandProvider {
 readonly CommandItem band,home;
 readonly Timer timer;
 public Provider(){
  Id="local.pulsehz"; DisplayName="PulseHz";
  Icon=new IconInfo(Path.Combine(AppContext.BaseDirectory,"PulseMark.png"));
  var open=new AnonymousCommand(()=>{
   var path=Path.Combine(AppContext.BaseDirectory,"PulseHz.exe");
   if(!File.Exists(path))throw new FileNotFoundException("PulseHz.exe",path);
   Process.Start(new ProcessStartInfo(path){
    UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(path),WindowStyle=ProcessWindowStyle.Normal
   });
  }){Id="pulsehz.open",Name="PulseHz",Icon=Icon};
  home=new CommandItem(open){Title="PulseHz",Subtitle=Lang.T("显示器刷新率"),Icon=Icon};
  var dock=new AnonymousCommand(()=>open.Invoke()){Id="pulsehz.dock",Name="PulseHz",Icon=Icon};
  band=new CommandItem(dock){Subtitle=Lang.T("显示器刷新率"),Icon=Icon};
  Refresh();
  timer=new Timer(_=>Refresh(),null,3000,3000);
 }
 void Refresh(){
  try{
   Lang.Choice=Lang.Read();
   var screens=PanelInfo.All(false).OrderByDescending(p=>p.primary).ToArray();
   var title=string.Join("   ",screens.Select(p=>(p.primary?Lang.T("主屏 "):Lang.T("屏 ")+p.name.Substring(11)+"  ")+p.hz+" Hz"));
   if(title!=band.Title){band.Title=title;home.Subtitle=title;}
  }catch{}
 }
 public void Stop()=>timer.Dispose();
 public override ICommandItem[] TopLevelCommands()=>[home];
 public override ICommandItem[] GetDockBands()=>[band];
 public override ICommandItem GetCommandItem(string id)=>id=="pulsehz.open"?home:id=="pulsehz.dock"?band:null;
}




