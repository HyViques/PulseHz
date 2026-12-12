using System;
using System.Windows;
using System.Windows.Controls;
using ScrollBar=System.Windows.Controls.Primitives.ScrollBar;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows.Markup;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.IO;
using Microsoft.Win32;
using F=System.Windows.Forms;
using System.Threading;

class Pulse:Window {
 static string dir=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PulseHz");
 static string cfg=Path.Combine(dir,"settings.txt");
 async void BindStartup(CheckBox control){
  control.IsEnabled=false;
  try{
   var task=await Windows.ApplicationModel.StartupTask.GetAsync("PulseHzLogin");
   control.IsChecked=task.State==Windows.ApplicationModel.StartupTaskState.Enabled;
   control.IsEnabled=true;
   control.Click+=async (sender,args)=>{
    control.IsEnabled=false;
    try{
     if(control.IsChecked==true)await task.RequestEnableAsync();
     else task.Disable();
    }catch(Exception ex){MessageBox.Show(ex.Message);}
    finally{
     control.IsChecked=task.State==Windows.ApplicationModel.StartupTaskState.Enabled;
     control.IsEnabled=true;
    }
   };
  }catch(Exception ex){control.ToolTip=ex.Message;}
 }
 static string exe=Environment.ProcessPath;
 List<string> selectedApps=new List<string>();
 Dictionary<string,int> targets=new Dictionary<string,int>();
 Dictionary<string,int[]> originals=new Dictionary<string,int[]>();
 Dictionary<string,TextBlock> readings=new Dictionary<string,TextBlock>();
 F.NotifyIcon tray=new F.NotifyIcon();
 DispatcherTimer timer=new DispatcherTimer();
 StackPanel panels=new StackPanel(),list=new StackPanel();
 TextBlock status,notice;
 CheckBox enabled,boot;
 F.ToolStripMenuItem menuSwitch;
 string signature="",active="",error="";
 bool closing,busy;
 static Brush ColorOf(string s){return (Brush)new BrushConverter().ConvertFromString(s);}
 static TextBlock Label(string text,double size,string color,bool bold=false){
  return new TextBlock{Text=text,FontSize=size,Foreground=ColorOf(color),FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis};
 }
 static Border Card(UIElement child,string color="#353539"){
  return new Border{Background=ColorOf(color),CornerRadius=new CornerRadius(14),Padding=new Thickness(19,15,19,15),Child=child,Margin=new Thickness(0,0,0,10)};
 }
 static DockPanel Row(UIElement left,UIElement right){
  var row=new DockPanel();DockPanel.SetDock(right,Dock.Right);row.Children.Add(right);row.Children.Add(left);return row;
 }
 static Button Btn(string title,Action action,bool primary=false){
  var b=new Button{Content=title,Foreground=ColorOf(primary?"#292734":"#D3C9FF"),Background=ColorOf(primary?"#D3C9FF":"#49485A"),FontSize=14,FontWeight=FontWeights.SemiBold,Height=36,Padding=new Thickness(16,0,16,0),Cursor=System.Windows.Input.Cursors.Hand};
  b.Template=(ControlTemplate)XamlReader.Parse(@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'><Border Name='box' Background='{TemplateBinding Background}' CornerRadius='9' Padding='{TemplateBinding Padding}'><ContentPresenter VerticalAlignment='Center' HorizontalAlignment='Center'/></Border><ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='box' Property='Opacity' Value='0.78'/></Trigger></ControlTemplate.Triggers></ControlTemplate>");
  b.Click+=(s,e)=>action();return b;
 }
 static CheckBox Toggle(string text,bool on){
  var c=new CheckBox{Content=text,IsChecked=on,Foreground=ColorOf("#EAE7FA"),FontSize=14,VerticalAlignment=VerticalAlignment.Center,Cursor=System.Windows.Input.Cursors.Hand};
  c.Template=(ControlTemplate)XamlReader.Parse(@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='CheckBox'><StackPanel Orientation='Horizontal'><ContentPresenter VerticalAlignment='Center' Margin='0,0,10,0'/><Border Name='track' CornerRadius='12' Width='42' Height='24' Background='#777695'><Ellipse Name='dot' Width='18' Height='18' Margin='3' Fill='#2B2B2B' HorizontalAlignment='Left'/></Border></StackPanel><ControlTemplate.Triggers><Trigger Property='IsChecked' Value='True'><Setter TargetName='track' Property='Background' Value='#D3C9FF'/><Setter TargetName='dot' Property='HorizontalAlignment' Value='Right'/></Trigger></ControlTemplate.Triggers></ControlTemplate>");
  return c;
 }
 Profile CurrentProfile(){
  return new Profile { Enabled=enabled.IsChecked==true, Language=Lang.Choice,
   Apps=selectedApps, Targets=targets, Restore=originals };
 }
 void Save(){
  try { CurrentProfile().Save(cfg); }
  catch(Exception ex){MessageBox.Show(Lang.T("设置保存失败 ")+ex.Message);}
 }
 void ApplyProfile(Profile profile){
  selectedApps=profile.Apps;
  targets=profile.Targets;
  originals=profile.Restore;
  enabled.IsChecked=profile.Enabled;
  Lang.Choice=profile.Language;
  Title=Lang.T("PulseHz  ·  刷新率助手");
 }
 void LoadSettings(){
  Directory.CreateDirectory(dir);
  try {
   bool recovered;
   ApplyProfile(Profile.Load(cfg,Lang.Choice,out recovered));
   if(recovered) MessageBox.Show(Lang.T("已从备份恢复设置"));
  } catch(Exception ex){
   MessageBox.Show(Lang.T("无法读取配置，请从文件导入。")+"\n"+ex.Message);
  }
 }
 void Transfer(bool importing){
  FileDialog dialog=importing ? (FileDialog)new OpenFileDialog() : new SaveFileDialog{FileName="PulseHz.pulsehz"};
  dialog.Filter="PulseHz (*.pulsehz)|*.pulsehz";
  if(dialog.ShowDialog(this)!=true)return;
  try{
   if(!importing){
    Profile.Write(dialog.FileName,CurrentProfile().Encode(true),null);
    return;
   }
   var profile=Profile.Read(dialog.FileName,Lang.Choice,true);
   if(MessageBox.Show(this,Lang.T("替换当前设置？指定程序数量 ")+profile.Apps.Count,
       "PulseHz",MessageBoxButton.YesNo,MessageBoxImage.Question,MessageBoxResult.No)!=MessageBoxResult.Yes)return;
   profile.Restore=originals;
   Profile.Write(cfg+".before-import",CurrentProfile().Encode(true),null);
   profile.Save(cfg);
   ApplyProfile(profile);
   Lang.Set(profile.Language);
   active="";
   exitDelay.Reset();
   BuildContent(false);
  }catch(Exception ex){MessageBox.Show(Lang.T("配置文件操作失败 ")+ex.Message);}
 }

 public Pulse(){
  Resources[typeof(ScrollBar)]=ScrollStyle();DarkTitle(this);
  Title=Lang.T("PulseHz  ·  刷新率助手");Width=728;Height=Math.Min(802,SystemParameters.WorkArea.Height-22);MinWidth=718;MinHeight=460;
  WindowStartupLocation=WindowStartupLocation.CenterScreen;
  Background=ColorOf("#2B2B2B");FontFamily=new FontFamily("Microsoft YaHei UI");FontSize=14;
  var icon=System.Drawing.Icon.ExtractAssociatedIcon(exe);
  Icon=System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(icon.Handle,Int32Rect.Empty,System.Windows.Media.Imaging.BitmapSizeOptions.FromEmptyOptions());
  BuildContent(true);
  Closing+=(s,e)=>{if(!closing){e.Cancel=true;Hide();}};
  timer.Tick+=(s,e)=>UpdateState(false);
  timer.Interval=TimeSpan.FromSeconds(2);timer.Start();
 }
 void BuildContent(bool initial){
  Title=Lang.T("PulseHz  ·  刷新率助手");
  panels=new StackPanel();list=new StackPanel();signature="";
  var shell=new DockPanel{Margin=new Thickness(26,22,26,18)};Content=shell;
  var brand=new StackPanel{Orientation=Orientation.Horizontal};
  brand.Children.Add(new Image{Source=Icon,Width=38,Height=38,Margin=new Thickness(0,0,11,0)});
  brand.Children.Add(Label("PulseHz",25,"#F4F0FF",true));
  enabled=Toggle(Lang.T("自动调节"),!initial&&enabled.IsChecked==true);
  if(initial){LoadSettings();enabled.Content=Lang.T("自动调节");}
  var language=new ComboBox{Width=155,Height=34,Margin=new Thickness(18,0,0,0),FontSize=13};
  StyleCombo(language);
  language.ItemsSource=new[]{Lang.T("跟随系统"),"简体中文","繁體中文","English"};
  language.SelectedIndex=Lang.Choice;
  language.SelectionChanged+=(sender,args)=>{
   int n=language.SelectedIndex;
   if(n<0||n==Lang.Choice)return;
   try{Lang.Set(n);Save();}catch(Exception ex){MessageBox.Show(ex.Message);language.SelectedIndex=Lang.Choice;return;}
   BuildContent(false);
  };
  brand.Children.Add(language);
  foreach(bool importing in new[]{true,false}){
   var button=Btn(Lang.T(importing?"导入配置":"导出配置"),()=>Transfer(importing));
   button.Margin=new Thickness(8,0,0,0);
   button.Padding=new Thickness(9,0,9,0);
   brand.Children.Add(button);
  }
  var top=Row(brand,enabled);top.Margin=new Thickness(0,0,0,18);DockPanel.SetDock(top,Dock.Top);shell.Children.Add(top);
  boot=Toggle(Lang.T("开机自启"),false);
  BindStartup(boot);
  var foot=Row(Label(Lang.T("关闭窗口后在托盘运行，右键托盘图标可退出"),12,"#B5B3E2"),boot);
  DockPanel.SetDock(foot,Dock.Bottom);foot.Margin=new Thickness(0,12,0,0);shell.Children.Add(foot);
  var body=new StackPanel();shell.Children.Add(new ScrollViewer{Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled});
  status=Label("",17,"#ECE7FF",true);notice=Label("",13,"#D0CDE8");notice.Margin=new Thickness(0,5,0,0);
  var banner=new StackPanel();banner.Children.Add(status);banner.Children.Add(notice);
  var wave=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(12,0,0,0)};
  int[] levels={10,17,28,16,37,47,23,12,30,19,10,16,8};
  foreach(int level in levels)wave.Children.Add(new Border{Width=5,Height=level,CornerRadius=new CornerRadius(3),Margin=new Thickness(2,0,2,0),Background=ColorOf(level>34?"#D3C9FF":level>20?"#B5B3E2":level>12?"#8C8AAF":"#777695")});
  body.Children.Add(Card(Row(banner,wave),"#424154"));
  var section=Row(Label(Lang.T("显示器"),17,"#ECE9FC",true),Label(Lang.T("指定程序运行时的刷新率"),13,"#B5B3E2"));
  section.Margin=new Thickness(2,9,3,12);body.Children.Add(section);body.Children.Add(panels);
  var heading=Row(Label(Lang.T("指定程序列表"),17,"#ECE9FC",true),Btn(Lang.T("＋  添加程序"),Picker,true));
  heading.Margin=new Thickness(2,8,0,12);body.Children.Add(heading);body.Children.Add(list);
  if(initial){
  using(var stream=typeof(Pulse).Assembly.GetManifestResourceStream("Tray.ico"))
   tray.Icon=new System.Drawing.Icon(stream,16,16);tray.Text="PulseHz";tray.Visible=true;
  tray.DoubleClick+=(s,e)=>Reveal();
  }else tray.ContextMenuStrip.Dispose();
  var menu=new F.ContextMenuStrip();
  menu.Items.Add(Lang.T("打开 PulseHz"),null,(s,e)=>Reveal());
  menuSwitch=new F.ToolStripMenuItem(Lang.T("自动调节"));menuSwitch.Click+=(s,e)=>{enabled.IsChecked=!enabled.IsChecked;Changed();};
  menu.Items.Add(menuSwitch);menu.Items.Add(Lang.T("恢复刷新率并退出"),null,(s,e)=>Quit());tray.ContextMenuStrip=menu;
  enabled.Click+=(s,e)=>Changed();
DrawList();UpdateState(false);
 }
 [System.Runtime.InteropServices.DllImport("user32.dll")]
 static extern bool ShowWindow(IntPtr hwnd,int command);
 [System.Runtime.InteropServices.DllImport("user32.dll")]
 static extern bool SetForegroundWindow(IntPtr hwnd);
 void Reveal(){
  Show();
  if(WindowState==WindowState.Minimized)WindowState=WindowState.Normal;
  var handle=new System.Windows.Interop.WindowInteropHelper(this).Handle;
  ShowWindow(handle,5);
  if(WindowState==WindowState.Normal){

   var bounds=System.Windows.Forms.Screen.AllScreens;
   var origin=PointToScreen(new Point(0,0));
   var scale=PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice;
   var title=new System.Drawing.Rectangle((int)origin.X,(int)origin.Y,(int)(ActualWidth*scale.M11),32);
   if(!bounds.Any(x=>System.Drawing.Rectangle.Intersect(x.WorkingArea,title).Width>=80)){
    var work=SystemParameters.WorkArea;
    Left=work.Left+Math.Max(0,(work.Width-ActualWidth)/2);
    Top=work.Top+Math.Max(0,(work.Height-ActualHeight)/2);
   }
  }
  Activate();
  SetForegroundWindow(handle);
  UpdateState(false);
 }
 void Changed(){Save();UpdateState(false);}
 void DrawList(){
  list.Children.Clear();
  if(selectedApps.Count==0)list.Children.Add(Card(Label(Lang.T("从正在运行的程序中选择，或浏览本地 .exe 文件"),14,"#C7C4DE")));
  foreach(var path in selectedApps){
   string g=path;
   var info=new StackPanel();info.Children.Add(Label(Path.GetFileName(g)+(g==active?Lang.T("    ·    运行中"):""),15,"#ECE9FC",true));
   var file=Label(g,12,"#B5B3E2");file.ToolTip=g;file.Margin=new Thickness(0,4,12,0);info.Children.Add(file);
   var appRow=new DockPanel();appRow.Children.Add(new Image{Source=new RunningApp(g).AppIcon,Width=30,Height=30,Margin=new Thickness(0,0,14,0)});appRow.Children.Add(info);list.Children.Add(Card(Row(appRow,Btn(Lang.T("移除"),()=>{selectedApps.Remove(g);DrawList();Changed();}))));
  }
 }
 sealed class RunningApp {
  public string PathName {get; private set;}
  public string Name {get {return Path.GetFileName(PathName);}}
  ImageSource image;
  public RunningApp(string path){PathName=path;}
  public ImageSource AppIcon {
   get {
    if(image!=null)return image;
    try {
     using(var icon=System.Drawing.Icon.ExtractAssociatedIcon(PathName)){
      if(icon!=null)image=FromHandle(icon.Handle);
     }
    }catch(Exception){ /* Protected or recently closed process. */ }
    if(image==null)image=FromHandle(System.Drawing.SystemIcons.Application.Handle);
    return image;
   }
  }
  static ImageSource FromHandle(IntPtr handle){
   var bitmap=System.Windows.Interop.Imaging.CreateBitmapSourceFromHIcon(handle,Int32Rect.Empty,System.Windows.Media.Imaging.BitmapSizeOptions.FromWidthAndHeight(32,32));
   bitmap.Freeze();
   return bitmap;
  }
  public override string ToString(){return Name;}
 }
 [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
 static extern int DwmSetWindowAttribute(IntPtr handle,int attr,ref int value,int length);
 static void DarkTitle(Window w){
  w.SourceInitialized+=(s,e)=>{int dark=1;DwmSetWindowAttribute(new System.Windows.Interop.WindowInteropHelper(w).Handle,20,ref dark,4);};
 }
 static Style ScrollStyle(){
  return (Style)XamlReader.Parse(@"<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='ScrollBar'>
   <Setter Property='Width' Value='11'/>
   <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ScrollBar'>
    <Track Name='PART_Track' IsDirectionReversed='True' Orientation='Vertical' Margin='5,0,0,0'>
     <Track.DecreaseRepeatButton><RepeatButton Command='ScrollBar.PageUpCommand' Opacity='0'/></Track.DecreaseRepeatButton>
     <Track.Thumb><Thumb><Thumb.Template><ControlTemplate TargetType='Thumb'><Border CornerRadius='3' Background='#777695'/></ControlTemplate></Thumb.Template></Thumb></Track.Thumb>
     <Track.IncreaseRepeatButton><RepeatButton Command='ScrollBar.PageDownCommand' Opacity='0'/></Track.IncreaseRepeatButton>
    </Track></ControlTemplate></Setter.Value></Setter></Style>");
 }
 static void StyleCombo(ComboBox box){
  box.Foreground=ColorOf("#EEEAFE");
  box.Template=(ControlTemplate)XamlReader.Parse(@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='ComboBox'>
    <Grid>
     <ToggleButton Focusable='False' ClickMode='Press' IsChecked='{Binding IsDropDownOpen, RelativeSource={RelativeSource TemplatedParent},Mode=TwoWay}'>
      <ToggleButton.Template><ControlTemplate TargetType='ToggleButton'>
       <Border Name='frame' Background='#424249' CornerRadius='8' BorderBrush='#636175' BorderThickness='1'>
        <Path Stroke='#D3C9FF' StrokeThickness='1.6' Data='M0 0 L5 5 10 0' Margin='0,0,14,0' HorizontalAlignment='Right' VerticalAlignment='Center'/>
       </Border>
       <ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='frame' Property='BorderBrush' Value='#D3C9FF'/></Trigger></ControlTemplate.Triggers>
      </ControlTemplate></ToggleButton.Template>
     </ToggleButton>
     <ContentPresenter IsHitTestVisible='False' Margin='13,0,32,0' VerticalAlignment='Center' Content='{TemplateBinding SelectionBoxItem}' ContentTemplate='{TemplateBinding SelectionBoxItemTemplate}'/>
     <Popup Name='PART_Popup' Placement='Bottom' AllowsTransparency='True' IsOpen='{TemplateBinding IsDropDownOpen}' Focusable='False'>
      <Border Background='#353539' CornerRadius='9' BorderBrush='#777695' BorderThickness='1' Padding='4' Margin='0,3' MinWidth='{Binding ActualWidth, RelativeSource={RelativeSource TemplatedParent}}' MaxHeight='{TemplateBinding MaxDropDownHeight}'>
       <ScrollViewer CanContentScroll='True' VerticalScrollBarVisibility='Auto'><ItemsPresenter/></ScrollViewer>
      </Border>
     </Popup>
    </Grid></ControlTemplate>");
  box.ItemContainerStyle=(Style)XamlReader.Parse(@"<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='ComboBoxItem'>
    <Setter Property='Foreground' Value='#EEEAFE'/>
    <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='ComboBoxItem'>
     <Border Name='tile' Background='Transparent' CornerRadius='6' Padding='10,5' MinHeight='32'><ContentPresenter VerticalAlignment='Center'/></Border>
     <ControlTemplate.Triggers>
      <Trigger Property='IsSelected' Value='True'><Setter TargetName='tile' Property='Background' Value='#47465B'/></Trigger>
      <Trigger Property='IsHighlighted' Value='True'><Setter TargetName='tile' Property='Background' Value='#595870'/></Trigger>
     </ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter>
   </Style>");
 }

 static ComboBox ProgramPicker(){
  var combo=new ComboBox{Height=42,FontSize=14,MaxDropDownHeight=330,Margin=new Thickness(0,12,0,8),VerticalContentAlignment=VerticalAlignment.Center};
  StyleCombo(combo);
  TextSearch.SetTextPath(combo,"Name");
  combo.ItemsPanel=(ItemsPanelTemplate)XamlReader.Parse(@"<ItemsPanelTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'><VirtualizingStackPanel/></ItemsPanelTemplate>");
  VirtualizingPanel.SetIsVirtualizing(combo,true);
  ScrollViewer.SetCanContentScroll(combo,true);
  combo.ItemTemplate=(DataTemplate)XamlReader.Parse(@"<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>
   <StackPanel Orientation='Horizontal' Margin='4,4'>
    <Image Source='{Binding AppIcon}' Width='22' Height='22' Margin='0,0,10,0' RenderOptions.BitmapScalingMode='HighQuality'/>
    <TextBlock Text='{Binding Name}' MaxWidth='396' TextTrimming='CharacterEllipsis' VerticalAlignment='Center' Foreground='#ECE9FC'/>
   </StackPanel></DataTemplate>");
  var paths=new Dictionary<string,bool>(StringComparer.OrdinalIgnoreCase);
  foreach(var p in Process.GetProcesses())using(p){try{var f=Apps.Exe(p);if(f!=""&&f!=exe)paths[f]=p.MainWindowHandle!=IntPtr.Zero||(paths.ContainsKey(f)&&paths[f]);}catch{}}
  combo.ItemsSource=paths.OrderByDescending(x=>x.Value).ThenBy(x=>Path.GetFileName(x.Key)).Select(x=>new RunningApp(x.Key)).ToList();
  return combo;
 }
 void Picker(){
  var w=new Window{Owner=this,Title=Lang.T("添加指定程序"),Width=520,Height=232,ResizeMode=ResizeMode.NoResize,WindowStartupLocation=WindowStartupLocation.CenterOwner,Background=Background,FontFamily=FontFamily,Icon=Icon};
  w.Resources[typeof(ScrollBar)]=ScrollStyle();DarkTitle(w);
  var box=new StackPanel{Margin=new Thickness(24)};w.Content=box;
  box.Children.Add(Label(Lang.T("正在运行的程序"),17,"#ECE9FC",true));
  var combo=ProgramPicker();
  box.Children.Add(combo);
  Action<string> add=f=>{if(!File.Exists(f)||!f.EndsWith(".exe",StringComparison.OrdinalIgnoreCase)||selectedApps.Contains(f,StringComparer.OrdinalIgnoreCase)){MessageBox.Show(w,Lang.T("请选择有效且尚未添加的 EXE 文件。"));return;}selectedApps.Add(f);w.Close();DrawList();Changed();};
  var actions=Row(Btn(Lang.T("浏览文件…"),()=>{var dlg=new OpenFileDialog{Filter=Lang.T("应用程序 (*.exe)")+"|*.exe"};if(dlg.ShowDialog(w)==true)add(dlg.FileName);}),Btn(Lang.T("添加到列表"),()=>{if(combo.SelectedItem!=null)add(((RunningApp)combo.SelectedItem).PathName);else combo.IsDropDownOpen=true;},true));
  actions.Margin=new Thickness(0,22,0,0);box.Children.Add(actions);
  w.ContentRendered+=(s,e)=>{combo.Focus();combo.IsDropDownOpen=true;};w.ShowDialog();
 }
 static Border LayoutMap(List<PanelInfo> screens){
  int left=screens.Min(p=>p.x),top=screens.Min(p=>p.y);
  int width=screens.Max(p=>p.x+p.width)-left;
  int height=screens.Max(p=>p.y+p.height)-top;
  double scale=Math.Min(450.0/width,112.0/height);
  var map=new Canvas{Width=width*scale,Height=height*scale,HorizontalAlignment=HorizontalAlignment.Center};
  foreach(var p in screens){
   var label=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
   var number=Label(p.name.Substring(11),25,p.primary?"#2B2B2B":"#EEEAFE",true);
   number.HorizontalAlignment=HorizontalAlignment.Center;label.Children.Add(number);
   var role=Label(p.primary?Lang.T("主屏"):Lang.T("扩展屏"),12,p.primary?"#424154":"#D3C9FF");
   role.HorizontalAlignment=HorizontalAlignment.Center;label.Children.Add(role);
   var rect=new Border{Width=Math.Max(2,p.width*scale-4),Height=Math.Max(2,p.height*scale-4),
    Background=ColorOf(p.primary?"#B5B3E2":"#49485A"),CornerRadius=new CornerRadius(7),
    ToolTip=p.title+"   "+p.width+" × "+p.height,Child=new Viewbox{StretchDirection=StretchDirection.DownOnly,Child=label}};
   Canvas.SetLeft(rect,(p.x-left)*scale+2);Canvas.SetTop(rect,(p.y-top)*scale+2);
   map.Children.Add(rect);
  }
  return Card(map);
 }
 readonly Stopwatch exitDelay=new Stopwatch();
 string StableApp(bool on,string detected){
  if(!on||detected!=null||active==null||!selectedApps.Contains(active)){
   exitDelay.Reset();return detected;
  }
  if(!exitDelay.IsRunning)exitDelay.Start();
  if(exitDelay.ElapsedMilliseconds<4000)return active;
  exitDelay.Reset();return null;
 }
 void DrawPanels(){
  panels.Children.Clear();readings.Clear();
  var ordered=PanelInfo.All(true).OrderByDescending(p=>p.primary).ThenBy(p=>p.x).ThenBy(p=>p.y).ToList();
  if(ordered.Count>0)panels.Children.Add(LayoutMap(ordered));
  foreach(var p in ordered){
   var left=new StackPanel();left.Children.Add(Label(p.title,15,"#ECE9FC",true));
   left.Children.Add(Label(p.width+" × "+p.height+"    "+p.id.Split('#').Skip(1).FirstOrDefault(),12,"#B5B3E2"));
   var rate=Label(p.hz+" Hz",26,"#D3C9FF",true);rate.Width=142;readings[p.id]=rate;
   var choice=new ComboBox{Width=158,Height=36,VerticalContentAlignment=VerticalAlignment.Center,Padding=new Thickness(10,0,0,0),FontSize=14};
   StyleCombo(choice);
   int target;targets.TryGetValue(p.id,out target);
   int[] saved;int max=originals.TryGetValue(p.id,out saved)?saved[0]:p.hz;
   var options=p.rates.Where(r=>r<max||r==target).OrderByDescending(r=>r).ToList();
   choice.Items.Add(Lang.T("保持原样"));foreach(int f in options)choice.Items.Add(f+" Hz");
   choice.SelectedIndex=options.IndexOf(target)+1;
   choice.SelectionChanged+=(s,e)=>{if(choice.SelectedIndex>0)targets[p.id]=options[choice.SelectedIndex-1];else targets.Remove(p.id);Changed();};
   var monitor=new TextBlock{Text="\uE7F4",FontFamily=new FontFamily("Segoe MDL2 Assets"),FontSize=23,Foreground=ColorOf("#D3C9FF"),VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Center};
   var badge=new Border{Width=44,Height=44,CornerRadius=new CornerRadius(11),Background=ColorOf("#49485A"),Child=monitor,Margin=new Thickness(0,0,14,0)};
   var line=new DockPanel();line.Children.Add(badge);line.Children.Add(Row(Row(left,rate),choice));
   panels.Children.Add(Card(line));
  }
 }
 void Apply(PanelInfo p,bool run){
  int target;targets.TryGetValue(p.id,out target);
  int[] old;
  if(originals.TryGetValue(p.id,out old)){
   if(p.width!=old[2]||p.height!=old[3]||p.hz!=old[1]){
    originals.Remove(p.id);Save();return;
   }
   if(run&&target==old[1])return;
   if(run&&target>1&&target<old[0]){
    var current=PanelInfo.All(true).FirstOrDefault(x=>x.id==p.id&&x.name==p.name);
    if(current==null||!current.rates.Contains(target)){error=Lang.T("当前分辨率不支持所选刷新率");return;}
    if(!p.Set(target,false)){error=Lang.T("切换失败，请检查显示模式");return;}
    old[1]=target;p.hz=target;Save();return;
   }
   if(!p.Set(old[0],false)){error=Lang.T("恢复失败，请检查 Windows 显示设置");return;}
   originals.Remove(p.id);Save();p.hz=old[0];
  }
  if(!run||target<=1||target>=p.hz)return;
  var valid=PanelInfo.All(true).FirstOrDefault(x=>x.id==p.id&&x.name==p.name);
  if(valid==null||!valid.rates.Contains(target)){error=Lang.T("当前分辨率不支持所选刷新率");return;}
  originals[p.id]=new[]{p.hz,target,p.width,p.height};Save();
  if(!p.Set(target,false)){error=Lang.T("切换失败，请检查显示模式");enabled.IsChecked=false;Save();return;}
  p.hz=target;
 }
 void UpdateState(bool quit){
  if(busy)return;
  busy=true;
  try{
   bool on=!quit&&enabled.IsChecked==true;
   menuSwitch.Checked=enabled.IsChecked==true;
   timer.Interval=TimeSpan.FromSeconds(!IsVisible&&(!on||selectedApps.Count==0)&&originals.Count==0?10:2);
   if(!IsVisible&&!quit&&signature!=""&&(!on||selectedApps.Count==0)&&originals.Count==0)return;
   string next=StableApp(on,on?selectedApps.FirstOrDefault(Apps.Running):null);
   if(next!=active){active=next;DrawList();}
   var screens=PanelInfo.All(false).ToList();error="";
   foreach(var p in screens)Apply(p,next!=null);
   var sig=string.Join("|",screens.Select(x=>x.id+x.name+x.width+"x"+x.height+"@"+x.hz+x.title+"@"+x.x+","+x.y));
   if(signature!=sig){signature=sig;DrawPanels();}
   foreach(var p in screens)if(readings.ContainsKey(p.id))readings[p.id].Text=p.hz+" Hz";
   status.Text=error!=""?error:exitDelay.IsRunning?Lang.T("正在确认指定程序是否已退出"):!on?Lang.T("自动调节已关闭"):next==null?Lang.T("正在等待指定程序启动"):Lang.T("检测到  ")+Path.GetFileName(next);
   notice.Text=originals.Count>0?Lang.T("已记录原刷新率，最后一个指定程序退出时自动恢复"):selectedApps.Count==0?Lang.T("添加指定程序并为需要调节的屏幕选择刷新率"):targets.Count==0?Lang.T("请选择需要降低的刷新率"):Lang.T("所有指定程序共用下方设置，仅降低刷新率");
   tray.Text="PulseHz · "+status.Text.Substring(0,Math.Min(45,status.Text.Length));
  }catch(Exception ex){status.Text=Lang.T("检测失败");notice.Text=ex.Message;error=ex.Message;}
  finally{busy=false;}
 }
 void Quit(){
  UpdateState(true);
  if(originals.Count>0&&MessageBox.Show(Lang.T("仍有屏幕等待恢复。继续退出并在下次启动时重试？"),"PulseHz",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
  closing=true;timer.Stop();tray.Dispose();Application.Current.Shutdown();
 }
 [STAThread] static void Main(string[] args){
  bool first;
  using(var mutex=new Mutex(true,"Local\\PulseHzDesktopV1",out first)){
   using(var signal=new EventWaitHandle(false,EventResetMode.AutoReset,"Local\\PulseHzShowV1")){
    if(!first){if(!args.Contains("--tray"))signal.Set();return;}
    var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
    var w=new Pulse();
    var reg=ThreadPool.RegisterWaitForSingleObject(signal,(o,t)=>w.Dispatcher.BeginInvoke(new Action(w.Reveal)),null,-1,false);
    app.SessionEnding+=(s,e)=>w.UpdateState(true);
    if(!args.Contains("--tray"))w.Reveal();
    app.Run();reg.Unregister(null);
   }
  }
 }
}
