using System;
using System.IO;
using System.Globalization;
static class Lang {
 static readonly string file=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PulseHz","language.txt");
 public static int Choice=Read();
 public static int Read(){
  int n;
  try{if(File.Exists(file)&&int.TryParse(File.ReadAllText(file),out n)&&n>=0&&n<=3)return n;}catch(IOException){}
  return 0;
 }
 public static void Set(int n){File.WriteAllText(file,n.ToString());Choice=n;}
 public static string T(string key){
  int mode=Choice;
  if(mode==0){
   var c=CultureInfo.CurrentUICulture.Name.ToLowerInvariant();
   mode=c.StartsWith("zh")?(c.Contains("hant")||c.EndsWith("-tw")||c.EndsWith("-hk")||c.EndsWith("-mo")?2:1):3;
  }
  if(mode==1)return key;
  switch(key){
   case "导入配置": return mode==2?"匯入設定":"Import";
   case "导出配置": return mode==2?"匯出設定":"Export";
   case "已从备份恢复设置": return mode==2?"已從備份還原設定":"Settings restored from backup.";
   case "无法读取配置，请从文件导入。": return mode==2?"無法讀取設定，請從檔案匯入。":"Unable to load settings. Import a saved profile.";
   case "替换当前设置？指定程序数量 ": return mode==2?"取代目前設定？指定程式數量 ":"Replace settings? Number of selected apps: ";
   case "配置文件操作失败 ": return mode==2?"設定檔操作失敗 ":"Profile operation failed. ";
   case "设置保存失败 ": return mode==2?"無法儲存設定 ":"Could not save settings. ";
   case "PulseHz  ·  刷新率助手": return mode==2?"PulseHz  ·  更新頻率助手":"PulseHz  ·  Refresh Rate Manager";
   case "自动调节": return mode==2?"自動調整":"Auto switch";
   case "开机自启": return mode==2?"登入時啟動":"Start at sign-in";
   case "关闭窗口后在托盘运行，右键托盘图标可退出": return mode==2?"關閉視窗後在系統匣執行，右鍵按圖示可結束":"Close to tray. Right-click the tray icon to quit.";
   case "显示器": return mode==2?"顯示器":"Displays";
   case "指定程序运行时的刷新率": return mode==2?"指定程式執行時的更新頻率":"Rate while active";
   case "指定程序列表": return mode==2?"指定程式清單":"Selected apps";
   case "＋  添加程序": return mode==2?"＋  新增程式":"＋  Add app";
   case "打开 PulseHz": return mode==2?"開啟 PulseHz":"Open PulseHz";
   case "恢复刷新率并退出": return mode==2?"還原更新頻率並結束":"Restore rates and quit";
   case "从正在运行的程序中选择，或浏览本地 .exe 文件": return mode==2?"選擇執行中的程式，或瀏覽本機 .exe 檔案":"Choose a running app or browse for an .exe file.";
   case "    ·    运行中": return mode==2?"    ·    執行中":"    ·    Running";
   case "移除": return mode==2?"移除":"Remove";
   case "添加指定程序": return mode==2?"新增指定程式":"Add an app";
   case "正在运行的程序": return mode==2?"執行中的程式":"Running apps";
   case "请选择有效且尚未添加的 EXE 文件。": return mode==2?"請選擇有效且尚未新增的 EXE 檔案。":"Choose an existing .exe that is not already listed.";
   case "浏览文件…": return mode==2?"瀏覽檔案…":"Browse…";
   case "应用程序 (*.exe)": return mode==2?"應用程式 (*.exe)":"Applications (*.exe)";
   case "添加到列表": return mode==2?"加入清單":"Add to list";
   case "主屏": return mode==2?"主螢幕":"Primary";
   case "扩展屏": return mode==2?"延伸螢幕":"Extended";
   case "保持原样": return mode==2?"維持原樣":"Unchanged";
   case "当前分辨率不支持所选刷新率": return mode==2?"目前解析度不支援選取的更新頻率":"Rate unavailable at this resolution";
   case "切换失败，请检查显示模式": return mode==2?"切換失敗，請檢查顯示模式":"Switch failed. Check display mode.";
   case "恢复失败，请检查 Windows 显示设置": return mode==2?"還原失敗，請檢查 Windows 顯示設定":"Restore failed. Check Windows display settings.";
   case "正在确认指定程序是否已退出": return mode==2?"正在確認指定程式是否已結束":"Checking if the selected app has closed";
   case "自动调节已关闭": return mode==2?"自動調整已關閉":"Auto switch is off";
   case "正在等待指定程序启动": return mode==2?"正在等待指定程式啟動":"Waiting for a selected app";
   case "检测到  ": return mode==2?"已偵測到  ":"Running  ·  ";
   case "已记录原刷新率，最后一个指定程序退出时自动恢复": return mode==2?"所有指定程式結束後自動還原更新頻率":"Original rates return when the last selected app exits.";
   case "添加指定程序并为需要调节的屏幕选择刷新率": return mode==2?"新增指定程式並選擇各螢幕的更新頻率":"Add an app and choose a rate for each display.";
   case "请选择需要降低的刷新率": return mode==2?"請選擇較低的更新頻率":"Choose a lower refresh rate for a display.";
   case "所有指定程序共用下方设置，仅降低刷新率": return mode==2?"所有指定程式共用下方設定，僅降低更新頻率":"All selected apps use these settings. Rates can only decrease.";
   case "检测失败": return mode==2?"偵測失敗":"Detection failed";
   case "仍有屏幕等待恢复。继续退出并在下次启动时重试？": return mode==2?"仍有螢幕等待還原。要結束並於下次啟動時重試嗎？":"Some displays still need restoring. Quit and retry at the next launch?";
   case "显示器 ": return mode==2?"顯示器 ":"Display ";
   case "   ·   主屏": return mode==2?"   ·   主螢幕":"   ·   Primary";
   case "   ·   扩展屏": return mode==2?"   ·   延伸螢幕":"   ·   Extended";
   case "显示器刷新率": return mode==2?"顯示器更新頻率":"Display refresh rates";
   case "主屏 ": return mode==2?"主螢幕 ":"Primary ";
   case "屏 ": return mode==2?"螢幕 ":"Display ";
   case "跟随系统": return mode==2?"跟隨系統":"System default";
   default:return key;
  }
 }
}
