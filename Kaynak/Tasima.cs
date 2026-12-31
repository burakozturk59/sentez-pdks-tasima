// Bağımsız PDKS taşıma yardımcısı 3.1 | .NET Framework 4.8, C# 5, Windows x64
// Lisansları, genel Windows DLL'lerini ve cihaz kayıtlarını değiştirmez.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Win32;
[assembly: AssemblyTitle("PDKS Taşıma Yardımcısı")]
[assembly: AssemblyVersion("3.1.0.0")]
[assembly: AssemblyDescription("Bağımsız ve çevrimdışı dosya taşıma aracı")]
namespace PDKS {
internal class Core {
 public const string Term="Terminal Bilgi Aktar V2.0", DB="Database.mdb", Index="Tasima.snt", Sig="PDKS-V3.0";
 public const string Launcher="Sentez-Personel Giriş Çıkış Kontrol Sistemi.exe";
 public static readonly StringComparer CI=StringComparer.OrdinalIgnoreCase;
 public static readonly string[] MainControls="MSBIND.DLL MSSTDFMT.DLL MSADODC.OCX COMCTL32.OCX MSCOMCT2.OCX MSDATGRD.OCX MSMASK32.OCX SMBUTTON.OCX akProgressBar.ocx MSDATLST.OCX".Split(new char[]{' '});
 public static readonly string[] TermControls="SBXPC.ocx FP_CLOCK.ocx MSFLXGRD.OCX COMDLG32.OCX TABCTL32.OCX Fpreader.ocx".Split(new char[]{' '});
 public static readonly string[] Helpers="SBPCCOMM.dll SBXPCDLL.dll GEN_FONT.dll SBXPCJavaProxy.dll CH375DLL.DLL FpMatch.dll TMPCCOMM.dll".Split(new char[]{' '});
 public static readonly string[] All=MainControls.Concat(TermControls).Concat(Helpers).ToArray();
 public static readonly string[] Settings={"system.ini","system2.ini","datEnrollDat.mdb","timerecords.txt"};
 public string PF,Local,Sys,Desktop;
 public Action<string> Log=delegate(string s){};
 public Core(string pf,string local,string sys,string desk){PF=pf;Local=local;Sys=sys;Desktop=desk;}
 public static Core PC(){
  return new Core(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"SysWOW64"),
    Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory));
 }
 public string App {get{return Path.Combine(Local,"SentezPDKS","PGirisCikis");}}
 public string Old {get{return Path.Combine(PF,"Sentez Güvenlik","PGirisCikis");}}
 public string Terminal {get{return Path.Combine(PF,Term);}}
 public string Shared {get{return Path.Combine(PF,"PDKS-Bilesenler-v3");}}
 public string Virtual(string dir) {
   if(!Inside(dir,PF)) return null;
   return Path.Combine(Local,"VirtualStore",dir.Substring(Path.GetPathRoot(dir).Length));
 }
 public static bool Inside(string path,string root) {
  string p=Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar), r=Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar);
  return CI.Equals(p,r)||p.StartsWith(r+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase);
 }
 public static void Need(bool ok,string msg){if(!ok)throw new IOException(msg);}
 public static void NoLink(string path) {
  for(string s=Path.GetFullPath(path);s!=null;s=Path.GetDirectoryName(s)){
   if(Directory.Exists(s)||File.Exists(s))
    Need((File.GetAttributes(s)&FileAttributes.ReparsePoint)==0,"Bağlantı veya yönlendirilmiş klasör kullanılamaz. Yerel klasör seçin.\r\n"+s);
  }
 }
 public static void Fresh(string p){NoLink(p);Need(!Directory.Exists(p)&&!File.Exists(p),"Hedef dolu. Üzerine yazılmadı.\r\n"+p);}
 static bool Simple(string s){
  return !String.IsNullOrWhiteSpace(s)&&s.Length<=155&&!s.EndsWith(".")&&s==s.Trim()&&
    !Regex.IsMatch(s,@"[\x00-\x1f\\/:*?<>|""~]|^(CON|AUX|NUL|PRN|COM[0-9]|LPT[0-9])\.",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
 }
 public static bool IsApp(string n){
  return n.StartsWith("Sentez",StringComparison.OrdinalIgnoreCase)&&n.EndsWith(".exe",StringComparison.OrdinalIgnoreCase)
    &&n.IndexOf("Personel",StringComparison.OrdinalIgnoreCase)>=0;
 }
 public static bool Valid(string key){
  string[] a=key.Split(new char[]{'/'}); if(a.Length!=2||!Simple(a[1]))return false;
  string n=a[1], ext=Path.GetExtension(n).ToLowerInvariant();
  switch(a[0]){
   case "Ana": case "Profil":
    return (a[0]=="Ana"&&IsApp(n))||CI.Equals(n,DB)||CI.Equals(n,"ARWizard2.DLL")||CI.Equals(n,"tempdat.dat")||
     new[]{".tnf",".cpy",".err",".rpt",".ini",".config"}.Contains(ext);
   case "Terminal": case "TProfil":
    return Settings.Contains(n,CI)||(a[0]=="Terminal"&&(CI.Equals(n,Term+".exe")||CI.Equals(n,"test.bmp")));
   case "Bilesen":return All.Contains(n,CI);
   default:return false;
  }
 }
 public static string Get(string root,string n){
   if(!Directory.Exists(root))return null;
   return Directory.GetFiles(root).FirstOrDefault(f=>CI.Equals(Path.GetFileName(f),n));
 }
 public List<string> Data(string root){
   var list=new List<string>();
   foreach(string dir in new[]{root,Virtual(root)}) {
    string p=Get(dir,DB); if(p!=null)list.Add(p);
   }
   return list;
 }
 public List<string> Candidates(){
   var paths=new List<string>{App,Old};
   paths.AddRange(Directory.GetDirectories(Local,"Sentez-Deneme-*").OrderByDescending(p=>p));
   return paths.Where(p=>Directory.Exists(p)&&Directory.GetFiles(p).Any(f=>IsApp(Path.GetFileName(f)))&&Data(p).Count>0).Distinct(CI).ToList();
 }
 public static string Describe(string f) {
   FileInfo i=new FileInfo(f);return i.FullName+"  |  "+i.Length.ToString("N0")+" bayt  |  "+i.LastWriteTime.ToString("dd.MM.yyyy HH:mm");
 }
 public static void Idle(){
  foreach(var p in Process.GetProcesses())using(p){
   string name;
   try{name=p.ProcessName;}catch{continue;}
   if(name.StartsWith("Sentez",StringComparison.OrdinalIgnoreCase)||name.StartsWith("Terminal Bilgi Aktar",StringComparison.OrdinalIgnoreCase))
      throw new IOException("Uygulamayı normal şekilde kapatın ve tekrar deneyin.\r\n"+name);
  }
 }
 public static void LockCheck(string p){
  if(Directory.Exists(p))foreach(string f in Directory.GetFiles(p)){
    string ext=Path.GetExtension(f).ToLowerInvariant();
    if(ext==".ldb"||ext==".laccdb")throw new IOException("Access kilidi var. Tüm oturumlarda uygulamayı kapatın. Kilidi elle silmeyin.\r\n"+f);
  }
 }
 static string Hex(byte[] b){return BitConverter.ToString(b).Replace("-","");}
 public static string Hash(string f){
  NoLink(f);using(var sha=SHA256.Create())using(var s=File.Open(f,FileMode.Open,FileAccess.Read,FileShare.Read))return Hex(sha.ComputeHash(s));
 }
 public static string Copy(string f,string to,string expected){
  NoLink(f);Fresh(to);
  Directory.CreateDirectory(Path.GetDirectoryName(to));
  string h;
  using(var s=File.Open(f,FileMode.Open,FileAccess.Read,FileShare.Read)){
   using(var alg=SHA256.Create())h=Hex(alg.ComputeHash(s));
   Need(expected==null||h==expected,"Kaynak değişmiş.\r\n"+f);
   s.Position=0;
   using(var w=new FileStream(to,FileMode.CreateNew,FileAccess.Write,FileShare.None)){s.CopyTo(w);w.Flush(true);}
  }
  Need(Hash(to)==h,"Dosya kopyası doğrulanamadı.\r\n"+to);
  File.SetLastWriteTimeUtc(to,File.GetLastWriteTimeUtc(f));
  return h;
 }
 static void Collect(Dictionary<string,string> files,string root,string group){
  if(!Directory.Exists(root))return;
  NoLink(root);LockCheck(root);
  foreach(string f in Directory.GetFiles(root)){
    string key=group+"/"+Path.GetFileName(f);
    if(Valid(key)){NoLink(f);files.Add(key,f);}
  }
 }
 public Dictionary<string,string> Sources(string root){
   var files=new Dictionary<string,string>(CI);
   Collect(files,root,"Ana");Collect(files,Virtual(root),"Profil");
   Collect(files,Terminal,"Terminal");Collect(files,Virtual(Terminal),"TProfil");
   Need(files.Keys.Count(k=>k.StartsWith("Ana/")&&IsApp(k.Substring(4)))==1,"Tek bir Sentez-Personel uygulaması içeren klasörü seçin.");
   Need(files.ContainsKey("Ana/"+DB)||files.ContainsKey("Profil/"+DB),"Database.mdb bulunamadı.");
   // Son kurulumda kullanılmış olan terminal kitaplıklarını aynı sürüm kümesiyle al.
   string[] look;
   bool localTerminal=Get(Terminal,"SBXPC.ocx")!=null;
   string support=Path.Combine(Terminal,"support");
   foreach(string n in All){
    if(!MainControls.Contains(n,CI)&&!files.ContainsKey("Terminal/"+Term+".exe"))continue;
    if(MainControls.Contains(n,CI))look=CI.Equals(root,App)?new[]{Shared,Sys,root,support}:new[]{Sys,Shared,root,support};
    else if(localTerminal)look=new[]{Terminal,Sys,support};
    else look=new[]{Sys,Terminal,support};
    foreach(string r in look){
     if(r==null)continue;
     string f=Path.Combine(r,n);
     if(!File.Exists(f)&&r!=Sys)f=Get(r,n);
     if(File.Exists(f)){NoLink(f);files.Add("Bilesen/"+n,f);break;}
    }
   }
   return files;
 }
 public class Bundle{
   public string Root,Choice,Stamp;
   public Dictionary<string,string> H=new Dictionary<string,string>(CI);
   public bool HasTerm {get{return H.ContainsKey("Terminal/"+Term+".exe");}}
   public string FileOf(string k){return Path.Combine(Root,k.Replace('/',Path.DirectorySeparatorChar));}
   public string Code{get{return Stamp.Substring(0,12);}}
   public string Exe{get{return H.Keys.Single(k=>k.StartsWith("Ana/")&&IsApp(k.Substring(4))).Substring(4);}}
   public string GetKey(string k){return H.Keys.FirstOrDefault(q=>CI.Equals(q,k));}
   public string Ini(string n){return GetKey("TProfil/"+n)??GetKey("Terminal/"+n);}
 }
 public static string Id(){return DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,6);}
 public Bundle Backup(string root,string db,string parent){
  NoLink(parent);Idle();
  Need(!Inside(parent,AppDomain.CurrentDomain.BaseDirectory),"Özel yedek için paylaşım paketinin dışında ayrı bir klasör seçin.");
  foreach(string r in new[]{root,Virtual(root),Terminal,Virtual(Terminal),Sys,Shared}){
    if(r!=null) Need(!Inside(parent,r),"Kaynak içine yedek alınamaz.");
  }
  var files=Sources(root);
  string active=files.Single(x=>CI.Equals(x.Value,db)).Key;
  Need(CI.Equals(Path.GetFileName(db),DB)&&new FileInfo(db).Length>0,"Etkin veritabanı boş.");
  string id=Id(),work=Path.Combine(parent,"Eksik-"+id),done=Path.Combine(parent,"OZEL-PDKS-"+id);
  Fresh(work);Fresh(done);
  var rows=new List<string>{Sig,active};
  var locks=new List<FileStream>();
  try{
   foreach(var pair in files.Where(x=>CI.Equals(Path.GetExtension(x.Value),".mdb"))){
     var stream=File.Open(pair.Value,FileMode.Open,FileAccess.Read,FileShare.Read);
     locks.Add(stream);
   }
   foreach(var x in files.OrderBy(x=>x.Key,StringComparer.Ordinal)){
     string target=Path.Combine(work,x.Key.Replace('/',Path.DirectorySeparatorChar));
     rows.Add(Copy(x.Value,target,null)+"\t"+x.Key);
   }
   Idle();
   var later=Sources(root);
   Need(later.Count==files.Count&&files.All(x=>later.ContainsKey(x.Key)&&CI.Equals(later[x.Key],x.Value)),"Kaynak dosya listesi değişti.");
   foreach(string line in rows.Skip(2)){
     string k=line.Substring(65);
     Need(Hash(files[k])==line.Substring(0,64),"Yedekleme sırasında değişen dosya var. Tekrar deneyin. "+k);
   }
   Need(rows.Count>2,"Boş yedek.");
   string index=Path.Combine(work,Index);
   File.WriteAllLines(index,rows.ToArray(),new UTF8Encoding(false));
   var b=ReadBundle(index,null,true);
   Directory.Move(work,done);b.Root=done;return b;
  }finally{foreach(var l in locks)l.Dispose();}
 }
 public static Bundle Verify(string index,string expected){ return ReadBundle(index,expected,false); }
 static Bundle ReadBundle(string index,string expected,bool creating){
   index=Path.GetFullPath(index);NoLink(index);
   Need(CI.Equals(Path.GetFileName(index),Index)&&new FileInfo(index).Length<4*1024*1024,"Geçersiz yedek listesi.");
   Bundle b=new Bundle();b.Root=Path.GetDirectoryName(index);
   Need(!Path.GetFileName(b.Root).StartsWith("Eksik-",StringComparison.OrdinalIgnoreCase)||creating,"Tamamlanmamış yedek.");
   byte[] bytes=File.ReadAllBytes(index);
   using(var alg=SHA256.Create())b.Stamp=Hex(alg.ComputeHash(bytes));
   Need(expected==null||creating||b.Stamp==expected,"Yedek kimliği değişti.");
   using(var r=new StringReader(new UTF8Encoding(false,true).GetString(bytes))){
    Need(r.ReadLine()==Sig,"Bu uygulama V3 yedeklerini açar.");
    b.Choice=r.ReadLine();Need(CI.Equals(b.Choice,"Ana/"+DB)||CI.Equals(b.Choice,"Profil/"+DB),"Geçersiz veritabanı seçimi.");
    string line;while((line=r.ReadLine())!=null){
      Need(Regex.IsMatch(line,@"^[A-F0-9]{64}\t")&&Valid(line.Substring(65)),"Geçersiz yedek satırı.");
      string k=line.Substring(65);b.H.Add(k,line.Substring(0,64));
      Need(Hash(b.FileOf(k))==b.H[k],"Eksik ya da değişmiş dosya.\r\n"+k);
    }
   }
   Need(b.H.ContainsKey(b.Choice)&&new FileInfo(b.FileOf(b.GetKey(b.Choice))).Length>0&&b.Exe.Length>0,"Eksik uygulama veya veritabanı.");
   b.Choice=b.GetKey(b.Choice);return b;
 }
 public static string Summary(Bundle b){
  string[] required=b.HasTerm?All:MainControls;
  var missing=required.Where(n=>!b.H.ContainsKey("Bilesen/"+n)).ToArray();
  var s=new StringBuilder();
  s.AppendLine("Doğrulanan dosya sayısı  ·  "+b.H.Count);
  s.AppendLine("Etkin veri  ·  "+b.Choice+"  ·  "+new FileInfo(b.FileOf(b.Choice)).Length.ToString("N0")+" bayt");
  s.AppendLine(b.HasTerm?"Terminal Bilgi Aktar V2.0 mevcut.":"Terminal uygulaması yok. Yalnızca ana program taşınabilir.");
  if(b.HasTerm)foreach(string n in new[]{"system.ini","system2.ini"})s.AppendLine(b.Ini(n)??("Bulunamadı  ·  "+n));
  if(missing.Length>0)s.AppendLine("Kaynakta bulunmayan olası bileşenler  ·  "+String.Join(", ",missing));
  return s.ToString();
 }
 public static void AddPlan(Dictionary<string,string> target,string dest,string k, Bundle b){
  string previous;
  if(target.TryGetValue(dest,out previous)) {
   Need(b.H[previous]==b.H[k],"Aynı adlı farklı iki yardımcı dosya bulundu. Birleştirilmedi. "+dest);
  }else target.Add(dest,k);
 }
 public Dictionary<string,string> MainPlan(Bundle b){
  var p=new Dictionary<string,string>(CI);
  foreach(string k in b.H.Keys.Where(k=>k.StartsWith("Ana/")||k.StartsWith("Profil/"))){
    string n=k.Split(new char[]{'/'})[1];
    if(CI.Equals(n,DB)&&!CI.Equals(k,b.Choice))continue;
    AddPlan(p,Path.Combine(App,n),k,b);
  }
  return p;
 }
 public Dictionary<string,string> ProfilePlan(Bundle b){
  var p=new Dictionary<string,string>(CI);
  if(b.HasTerm)foreach(string n in new[]{"system.ini","system2.ini","datEnrollDat.mdb"}){
    string k=CI.Equals(n,"datEnrollDat.mdb")?b.GetKey("TProfil/"+n):b.Ini(n);
    if(k!=null)p.Add(Path.Combine(Virtual(Terminal),n),k);
  }
  return p;
 }
 public Dictionary<string,string> MachinePlan(Bundle b){
   var p=new Dictionary<string,string>(CI);
   if(b.HasTerm)foreach(string n in new[]{Term+".exe","datEnrollDat.mdb","test.bmp"}){
    string key=b.GetKey("Terminal/"+n);
    if(key!=null)p.Add(Path.Combine(Terminal,n),key);
   }
   foreach(string n in All){
    string key=b.GetKey("Bilesen/"+n);
    if(key!=null&&(b.HasTerm||MainControls.Contains(n,CI)))
       p.Add(Path.Combine(MainControls.Contains(n,CI)?Shared:Terminal,n),key);
   }
   return p;
 }
 public static void CheckPlan(Bundle b,Dictionary<string,string> plan){
   foreach(var x in plan){
    NoLink(x.Key);
    Need(!Directory.Exists(x.Key),"Dosya yerine klasör var. "+x.Key);
    if(File.Exists(x.Key))Need(Hash(x.Key)==b.H[x.Value],"Hedefte farklı bir dosya var. Üzerine yazılmadı.\r\n"+x.Key);
   }
 }
 public void CheckTarget(Bundle b){
  Fresh(App);MainPlan(b);
  if(Directory.Exists(Old)&&Data(Old).Count>0)throw new IOException("Hedefte zaten bir Sentez kurulumu var. İkinci bir canlı veritabanı oluşturulmadı. "+Old);
  if(Candidates().Any())throw new IOException("Bu hesapta mevcut Sentez deneme kopyası var. Yeni kurulum için temiz bir hedef seçin. Önce mevcut verilerinizi yedekleyin.");
  if(b.HasTerm){
    Need(!File.Exists(Path.Combine(Terminal,Term+".exe"))||File.Exists(Path.Combine(Terminal,".pdks-v3-"+b.Code)),"Bu bilgisayarda başka bir Terminal Bilgi Aktar kurulumu bulundu. Üzerine yazılmadı.");
    LockCheck(Terminal);LockCheck(Virtual(Terminal));
    foreach(var dir in new[]{Virtual(Terminal),Terminal}){
     Need(Get(dir,"timerecords.txt")==null,"Hedefte önceden aktarılmış hareket dosyası var. Temiz hedef kullanın.\r\n"+dir);
     if(CI.Equals(dir,Virtual(Terminal))&&Get(dir,"datEnrollDat.mdb")!=null&&!b.H.ContainsKey("TProfil/datEnrollDat.mdb"))throw new IOException("Hedefte farklı bir terminal profil veritabanı var. "+dir);
     foreach(string n in new[]{"system.ini","system2.ini"}){
      string old=Get(dir,n);
      if(old!=null)Need(b.Ini(n)!=null&&Hash(old)==b.H[b.Ini(n)],"Hedefte başka terminal ayarları var. "+old);
     }
    }
  }
  CheckPlan(b,ProfilePlan(b)); CheckPlan(b,MachinePlan(b));
 }
 public static void Apply(Bundle b,Dictionary<string,string> plan){
   CheckPlan(b,plan);
   foreach(var x in plan){
    if(File.Exists(x.Key))continue;
    string stage=x.Key+"."+Guid.NewGuid().ToString("N").Substring(0,8)+".partial";
    Copy(b.FileOf(x.Value),stage,b.H[x.Value]);File.Move(stage,x.Key);
   }
   foreach(var x in plan)Need(Hash(x.Key)==b.H[x.Value],"Hedef doğrulanamadı. "+x.Key);
 }
 public void InstallUser(Bundle b){
   Fresh(App);
   string tmp=Path.Combine(Path.GetDirectoryName(App),"Eksik-"+Id());Fresh(tmp);
   var p=MainPlan(b).ToDictionary(x=>Path.Combine(tmp,Path.GetFileName(x.Key)), x=>x.Value,CI);
   var profile=ProfilePlan(b);
   CheckPlan(b,profile);
   Apply(b,p);Apply(b,profile);Directory.Move(tmp,App);
 }
 public void Shortcut(string exe){
   string file=Path.Combine(Desktop,"Sentez PDKS V1.1.lnk");
   if(File.Exists(file)){Log("Mevcut kısayol korundu. Hedefi kontrol edin. "+file);return;}
   Need(Directory.Exists(Desktop),"Masaüstü klasörü bulunamadı.");
   var type=Type.GetTypeFromProgID("WScript.Shell");
   object shell=Activator.CreateInstance(type);
   object link=type.InvokeMember("CreateShortcut",BindingFlags.InvokeMethod,null,shell,new object[]{file});
   link.GetType().InvokeMember("TargetPath",BindingFlags.SetProperty,null,link,new object[]{Path.Combine(App,exe)});
   link.GetType().InvokeMember("WorkingDirectory",BindingFlags.SetProperty,null,link,new object[]{App});
   link.GetType().InvokeMember("Save",BindingFlags.InvokeMethod,null,link,null);
   Need(File.Exists(file),"Kısayol doğrulanamadı.");
 }
 // 32 bit COM görünümünü salt okunur olarak denetle. CLSID kaydı varsa onu değiştirme.
 public Dictionary<string,string> Registered(){
  var map=new Dictionary<string,string>(CI);
  using(var hive=RegistryKey.OpenBaseKey(RegistryHive.LocalMachine,RegistryView.Registry32))
  using(var list=hive.OpenSubKey(@"SOFTWARE\Classes\CLSID")){
   Need(list!=null,"32 bit COM görünümü açılamadı.");
   foreach(var c in list.GetSubKeyNames()){
    try{
     using(var k=list.OpenSubKey(c+@"\InprocServer32")){
      if(k==null)continue;
      string path=Convert.ToString(k.GetValue(null)).Trim().Trim('"');
      if(path.Length<4)continue;
      string n=Path.GetFileName(path);
      if(!All.Contains(n,CI))continue;
      string system=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"System32");
      if(CI.Equals(Path.GetDirectoryName(path),system))path=Path.Combine(Sys,n);
      if(File.Exists(path))map[n]=path;
     }
    }catch(ArgumentException){}catch(UnauthorizedAccessException){}catch(System.Security.SecurityException){}
   }
  }
  return map;
 }
 public static string[] Controls(bool term){
  return term?MainControls.Concat(TermControls).ToArray():MainControls;
 }
 public string Register(Bundle b,List<string> chosen){
   var paths=MachinePlan(b);
   var map=Registered();
   var result=new StringBuilder();
   foreach(string name in Controls(b.HasTerm)){
    if(!chosen.Contains(name,CI))continue;
    string file=Path.Combine(MainControls.Contains(name,CI)?Shared:Terminal,name);
    if(!paths.ContainsKey(file)||map.ContainsKey(name))continue;
    Need(Hash(file)==b.H[paths[file]],"Bileşen değişti. "+name);
    var pi=new ProcessStartInfo(Path.Combine(Sys,"regsvr32.exe"),"/s \""+file+"\"");
    pi.WorkingDirectory=Path.GetDirectoryName(file);pi.UseShellExecute=false;
    pi.EnvironmentVariables["PATH"]=pi.WorkingDirectory+";"+Sys+";"+Environment.GetFolderPath(Environment.SpecialFolder.Windows);
    using(var proc=Process.Start(pi)){
     proc.WaitForExit();
     result.AppendLine(name+(proc.ExitCode==0?"  ·  kaydedildi":"  ·  HATA, kod "+proc.ExitCode));
    }
   }
   return result.ToString();
 }
 public static bool Admin(){
  using(var id=WindowsIdentity.GetCurrent())return new WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator);
 }
 public string Audit(){
   var map=Registered();var s=new StringBuilder();
   s.AppendLine("Bu kullanıcı  ·  "+Environment.UserName);
   foreach(string p in Candidates()){
     foreach(string f in Data(p))s.AppendLine(Describe(f));
   }
   s.AppendLine();s.AppendLine(File.Exists(Path.Combine(Terminal,Term+".exe"))?"Terminal uygulaması bulundu.":"Terminal uygulaması bulunamadı.");
   foreach(string n in Settings){
    foreach(string folder in new[]{Virtual(Terminal),Terminal}){
      string f=Get(folder,n);if(f!=null)s.AppendLine(Describe(f));
    }
   }
   s.AppendLine();s.AppendLine("32 bit bileşenler  /  Dosya kaydı çalışma garantisi vermez.");
   foreach(string n in Controls(true)){
    string v; s.AppendLine(map.TryGetValue(n,out v)?"Kayıt   "+n+"   ·   "+v:"Kontrol et   "+n+"   ·   makine kaydı görülmedi");
   }
   s.AppendLine();s.AppendLine("Terminal yardımcı dosyaları");
   foreach(string n in Helpers){
    var p=new[]{Terminal,Sys,Path.Combine(Terminal,"support")}.Select(d=>Path.Combine(d,n)).FirstOrDefault(File.Exists);
    s.AppendLine(n+"   ·   "+(p??"bulunamadı"));
   }
   return s.ToString();
 }
}

internal sealed class UI:Form {
 const string TitleText="PDKS Taşıma Yardımcısı   /   3.1";
 static Color ink=Color.FromArgb(25,43,60),green=Color.FromArgb(0,104,94),bg=Color.FromArgb(243,246,248);
 Core core;
 TextBox log=new TextBox();
 Label status=new Label();
 bool doing;
 public UI(Core c){
  core=c;core.Log=Line;
  FormClosing+=delegate(object sender,FormClosingEventArgs ev){if(doing)ev.Cancel=true;};
  Text=TitleText;StartPosition=FormStartPosition.CenterScreen;
  BackColor=bg;ForeColor=ink;Font=new Font("Segoe UI",10);
  AutoScaleMode=AutoScaleMode.Dpi;ClientSize=new Size(844,585);
  var band=new Panel{BackColor=ink,Dock=DockStyle.Top,Height=97};
  band.Controls.Add(new Label{Text="PDKS Taşıma Yardımcısı",Font=new Font("Segoe UI",19,FontStyle.Bold),ForeColor=Color.White,AutoSize=true,Location=new Point(20,10)});
  band.Controls.Add(new Label{Text="Sentez V1.1   /   Terminal Bilgi Aktar V2.0     •     Windows x64     •     Bağımsız araç",ForeColor=Color.FromArgb(182,224,222),AutoSize=true,Location=new Point(23,56)});
  Controls.Add(band);
  string[] labels={"1    Yedek al","2    Yedeği doğrula","3    Yeni PC’ye kur","4    Kurulumu denetle"};
  Action[] actions={Backup,Check,Install,Audit};
  for(int i=0;i<4;i++){
    var b=new Button{Text=labels[i],Location=new Point(21+i*202,115),Size=new Size(195,46),BackColor=i==0||i==2?green:Color.White,ForeColor=i==0||i==2?Color.White:ink,FlatStyle=FlatStyle.Flat,Font=new Font("Segoe UI",10,FontStyle.Bold)};
    b.FlatAppearance.BorderColor=green;int j=i;b.Click+=delegate{Run(actions[j]);};Controls.Add(b);
  }
  status.SetBounds(22,179,800,28);status.Text="Başlamadan önce";status.Font=new Font("Segoe UI",11,FontStyle.Bold);Controls.Add(status);
  log.SetBounds(22,210,800,309);log.Multiline=true;log.ReadOnly=true;log.BackColor=Color.White;log.ForeColor=ink;log.BorderStyle=BorderStyle.FixedSingle;log.ScrollBars=ScrollBars.Vertical;
  log.Anchor=AnchorStyles.Bottom|AnchorStyles.Top|AnchorStyles.Left|AnchorStyles.Right;Controls.Add(log);
  var foot=new Label{Text="Yalnızca temiz ZIP’i paylaşın. Yedek için şifreli disk kullanın.",ForeColor=green,AutoSize=true,Location=new Point(20,541),Anchor=AnchorStyles.Left|AnchorStyles.Bottom};Controls.Add(foot);
  var retry=new Button{Text="Kaydı yinele",Bounds=new Rectangle(575,533,131,34),Anchor=AnchorStyles.Right|AnchorStyles.Bottom};
  retry.Click+=delegate{Run(delegate{Setup(true);});};Controls.Add(retry);
  var help=new Button{Text="Kılavuz",Bounds=new Rectangle(715,533,107,34),Anchor=AnchorStyles.Right|AnchorStyles.Bottom};
  help.Click+=delegate{try{Process.Start(new ProcessStartInfo(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"notepad.exe"),"\""+Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Kilavuz.txt")+"\""){UseShellExecute=false});}catch(Exception ex){Error(ex.Message);}};
  Controls.Add(help);MinimumSize=Size;
  Line("ESKİ BİLGİSAYAR");Line("Sentez, Access ve Terminal Bilgi Aktar’ı kapatın. Normal hesabınızla “Yedek al”ı seçin.\r\nVeritabanı yolunu kontrol edin. Yedek kodunu ayrı bir yere not edin.\r\n");
  Line("YENİ BİLGİSAYAR");Line("Sentez’i kullanacak hesapla açın. Yalnızca kendi yedeğinizdeki Tasima.snt dosyasını seçin.\r\nÖnce doğrulayın. Kurulumda yönetici onayını yalnızca istendiğinde verin.\r\n");
  Line("Bu araç kurulu sürümün bilinen dosyalarını kopyalar. Lisans aktarmaz. Cihaza bağlanmaz.\r\nVeritabanı ve ayarların doğruluğunu ilk açılışta kontrol edin.");
 }
 public void Line(string s){log.AppendText(s+"\r\n");log.Refresh();}
 void State(string t){status.Text=t;status.Refresh();}
 void Run(Action fn){
  if(doing)return;doing=true;log.Clear();State("Kontrol ediliyor…");
  try{fn();}catch(OperationCanceledException){State("İşlem iptal edildi.");}
  catch(Exception ex){State("İşlem durdu");Line(ex.Message);Line("Eksik- klasörlerini kullanmayın. Kaynak yedeği koruyun.");Error(ex.Message);}
  finally{doing=false;}
 }
 public static void Error(string s){MessageBox.Show(s,TitleText,MessageBoxButtons.OK,MessageBoxIcon.Warning);}
 static bool Confirm(string t){return MessageBox.Show(t,TitleText,MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes;}
 static void Ask(string t){if(!Confirm(t))throw new OperationCanceledException();}
 static string Folder(string desc){
  using(var f=new FolderBrowserDialog{Description=desc,ShowNewFolderButton=true}){
   if(f.ShowDialog()!=DialogResult.OK)throw new OperationCanceledException();
   return f.SelectedPath;
  }
 }
 static string Pick(string title,string[] options){
  using(var d=Dialog(title,835,360)){
   var list=new ListBox{Bounds=new Rectangle(16,52,803,235),HorizontalScrollbar=true};
   list.Items.AddRange(options);if(options.Length==2&&options[1].StartsWith("Başka"))list.SelectedIndex=0;d.Controls.Add(list);
   if(d.ShowDialog()!=DialogResult.OK||list.SelectedIndex<0)throw new OperationCanceledException();
   return (string)list.SelectedItem;
  }
 }
 static Form Dialog(string title,int w,int h){
  var d=new Form{Text=TitleText,StartPosition=FormStartPosition.CenterScreen,Font=new Font("Segoe UI",10),BackColor=bg,ForeColor=ink,FormBorderStyle=FormBorderStyle.FixedDialog,MinimizeBox=false,MaximizeBox=false};
  d.ClientSize=new Size(w,h);d.AutoScaleMode=AutoScaleMode.Dpi;
  d.Controls.Add(new Label{Text=title,Bounds=new Rectangle(16,12,w-29,38)});
  var ok=new Button{Text="Devam",DialogResult=DialogResult.OK,Bounds=new Rectangle(w-146,h-52,130,36),ForeColor=Color.White,BackColor=green,FlatStyle=FlatStyle.Flat};
  var cancel=new Button{Text="İptal",DialogResult=DialogResult.Cancel,Bounds=new Rectangle(w-280,h-52,127,36)};
  d.Controls.Add(ok);d.Controls.Add(cancel);d.CancelButton=cancel;
  return d;
 }
 void Backup(){
   Core.Idle();
   var candidates=core.Candidates();
   string other="Başka klasör seç…";
   var opts=candidates.Select(c=>Core.Describe(core.Data(c).First())).Concat(new[]{other}).ToArray();
   string opt=Pick("Sentez’in çalıştığı kurulumu seçin. Emin değilseniz kısayolun dosya konumunu kontrol edin.",opts);
   string root=opt==other?Folder("Sentez-Personel uygulamasının klasörünü seçin."):candidates[Array.IndexOf(opts,opt)];
   var dbs=core.Data(root);Core.Need(dbs.Count>0,"Database.mdb bulunamadı.");
   string db=dbs[0];
   if(dbs.Count>1){
     string[] labels=dbs.Select(Core.Describe).ToArray();
     db=dbs[Array.IndexOf(labels,Pick("İki veritabanı var. Kullanılan dosyayı seçin. İkisi de korunur. Emin değilseniz iptal edin.",labels))];
   }
   Line("Kaynak   "+root);Line(Core.Describe(db));
   var files=core.Sources(root);
   string dest=Folder("Özel yedek için araç klasörünün dışında, şifreli bir disk veya USB klasörü seçin.");
   string warn=files.ContainsKey("Terminal/"+Core.Term+".exe")?"Terminal uygulaması bulundu.":"Terminal bulunamadı. Yalnızca ana uygulama alınacak.";
   if(!files.Keys.Any(k=>Core.CI.Equals(k,"TProfil/system.ini")||Core.CI.Equals(k,"Terminal/system.ini")))warn+="\r\nTerminal ayar dosyası bulunamadı. Kullanıcı hesabını kontrol edin.";
   Ask(Core.Describe(db)+"\r\n"+warn+"\r\n\r\nYedek kişisel veri, terminal ayarları ve program dosyaları içerebilir. Dosyalar şifrelenmez.\r\n\r\nHedef   "+dest+"\r\nYedek oluşturulsun mu?");
   State("Kopyalanıyor ve doğrulanıyor…");Line("Pencereyi kapatmayın. Yedek hazırlanıyor.");
   var b=core.Backup(root,db,dest);
   Line(Core.Summary(b));Line(b.Root);Line("Yedek kodu   "+b.Code+"\r\nSHA-256   "+b.Stamp);
   State("Yedek hazır    /    "+b.Code);
   MessageBox.Show("Yedek doğrulandı. Kodu USB’den ayrı olarak not edin.\r\n\r\n"+b.Code+"\r\n\r\n"+b.Root+"\r\n\r\nBu klasörü paylaşmayın. Yeni bilgisayarda Tasima.snt dosyasını seçin.",TitleText);
 }
 Core.Bundle OpenBackup(){
   using(var dlg=new OpenFileDialog{Title="Özel yedekten Tasima.snt seçin",Filter="PDKS V3 yedek listesi|Tasima.snt",CheckFileExists=true,RestoreDirectory=true}){
    if(dlg.ShowDialog()!=DialogResult.OK)throw new OperationCanceledException();
    State("Dosya özetleri doğrulanıyor…");
    var b=Core.Verify(dlg.FileName,null);Line(b.Root);Line(Core.Summary(b));return b;
   }
 }
 void Check(){
   var b=OpenBackup();Line("Yedek kodu   "+b.Code);Line("SHA-256   "+b.Stamp);
   Line("\r\nYalnızca listedeki dosyalar denetlendi. Kaynak bilgisayarda gördüğünüz kodla karşılaştırın.");
   State("Yedek bütünlüğü doğrulandı");
 }
 void Install(){Setup(false);}
 void Setup(bool retry){
   Core.Idle();var b=OpenBackup();
   if(retry){
    string installed=Path.Combine(core.App,b.Exe);
    Core.Need(File.Exists(installed)&&Core.Hash(installed)==b.H["Ana/"+b.Exe],"Yalnızca bu araçla kurulan aynı program için kayıt yenilenir.");
    CheckInstalled(core,b);
   }else core.CheckTarget(b);
   using(var d=Dialog("Eski PC’de not ettiğiniz 12 haneli yedek kodunu girin. Başkasının yedeğini kullanmayın.",625,179)){
    var code=new TextBox{Bounds=new Rectangle(18,60,586,36),CharacterCasing=CharacterCasing.Upper,MaxLength=12};
    d.Controls.Add(code);d.ActiveControl=code;
    if(d.ShowDialog()!=DialogResult.OK)throw new OperationCanceledException();
    Core.Need(Core.CI.Equals(code.Text.Trim(),b.Code),"Yedek kodu uyuşmadı. Kurulum başlamadı.");
   }
   if(retry)Ask("Yalnızca eksik bileşen kayıtları yeniden denenecek. Veritabanı ve kullanıcı dosyaları değişmez. Devam edilsin mi?");
   else Ask("Kendi güvenilir yedeğinizdeki dosyaları kurmak üzeresiniz.\r\n\r\nAna program   "+core.App+"\r\n"+(b.HasTerm?"Terminal   "+core.Terminal:"Terminal dosyaları yok.")+"\r\n\r\nMevcut farklı dosyalar korunur. Makine bileşenleri için ayrı yönetici onayı istenir. Devam edilsin mi?");
   State("Windows yönetici onayı bekleniyor…");
   string index=Path.Combine(b.Root,Core.Index);
   var pi=new ProcessStartInfo(Application.ExecutablePath,(retry?"/onar ": "/makine ")+"\""+index+"\" "+b.Stamp);
   pi.UseShellExecute=true;pi.Verb="runas";pi.WorkingDirectory=AppDomain.CurrentDomain.BaseDirectory;
   int rc;
   using(var child=Process.Start(pi)){
    while(!child.WaitForExit(150)) Application.DoEvents();
    rc=child.ExitCode;
   }
   Core.Need(rc==0||rc==2,"Makine aşaması tamamlanmadı. Kullanıcı veritabanı kurulmadı. Yedeği koruyun.");
   if(retry){State("Kayıt denemesi bitti. Kurulumu denetleyin.");return;}
   State("Kullanıcı dosyaları doğrulanıyor…");Core.Idle();b=Core.Verify(index,b.Stamp);core.CheckTarget(b);
   core.InstallUser(b);
   Line("Kurulan uygulama   "+Path.Combine(core.App,b.Exe));
   try{core.Shortcut(b.Exe);}catch(Exception ex){Line("Kısayol oluşturulamadı. "+ex.Message);}
   Line("Kullanıcı dosyaları hazır. Yedeği koruyun. Eski bilgisayardaki programı kapalı tutun.");
   Line("Önce geçmiş bir ayın puantajını kontrol edin. Sonra terminalde sadece Bağlan Test ve Cihaz Tarih/Saat Oku adımlarını uygulayın.");
   State(rc==2?"Dosyalar kuruldu. Bileşen raporunu inceleyin.":"Dosyalar kuruldu. Canlı kullanım öncesi kontrolleri yapın.");
   MessageBox.Show(status.Text+"\r\n\r\n“Kurulumu denetle” ile yolları kontrol edin. Kılavuzdaki son testleri tamamlayın.",TitleText);
 }
 void Audit(){State("Bileşenler okunuyor…");Line(core.Audit());State("Salt okunur denetim tamamlandı");}
 static void CheckInstalled(Core c,Core.Bundle b){
   var paths=c.MachinePlan(b);
   foreach(var x in paths.Where(x=>x.Value.StartsWith("Bilesen/"))){
    Core.Need(File.Exists(x.Key)&&Core.Hash(x.Key)==b.H[x.Value],"Kurulu bileşen yedekle eşleşmedi. "+x.Key);
   }
 }
 static int Machine(Core c,string index,string digest,bool retry){
   Core.Need(Core.Admin()&&Regex.IsMatch(digest,"^[0-9A-F]{64}$"),"Yönetici onayı veya yedek özeti eksik.");
   Core.Idle();var b=Core.Verify(index,digest);var plan=c.MachinePlan(b);
   if(retry)CheckInstalled(c,b);else Core.CheckPlan(b,plan);
   var map=c.Registered();
   var chosen=new List<string>();
   var available=Core.Controls(b.HasTerm).Where(n=>b.H.ContainsKey("Bilesen/"+n)&&!map.ContainsKey(n)).ToArray();
   var gaps=Core.Controls(b.HasTerm).Where(n=>!b.H.ContainsKey("Bilesen/"+n)&&!map.ContainsKey(n)).ToArray();
   using(var d=Dialog("Yönetici adımı   •   Yalnızca kendi güvenilir eski kurulumunuzdan gelen bileşenleri kaydedin.",710,570)){
    d.Controls.Add(new Label{Bounds=new Rectangle(16,51,680,100),Text="Yedek   "+b.Code+"\r\n"+b.Root+"\r\nProgram Files (x86) altında terminal ve bileşen dosyaları hazırlanır. Seçili bileşenler tüm kullanıcılar için kaydedilir. Mevcut kayıtlar ve Windows sistem klasörleri korunur."});
    var list=new CheckedListBox{Bounds=new Rectangle(17,154,674,272),CheckOnClick=true,HorizontalScrollbar=true};
    foreach(string n in available)list.Items.Add(n,!new[]{"COMDLG32.OCX","TABCTL32.OCX","Fpreader.ocx"}.Contains(n,Core.CI));
    d.Controls.Add(list);
    d.Controls.Add(new Label{Bounds=new Rectangle(16,430,675,80),Text=(gaps.Length==0?"":("Yedekte veya bilgisayarda bulunamadı   "+String.Join(", ",gaps)+"\r\n"))+"Gerektiği doğrulanmayan üç kontrol başlangıçta işaretsizdir. İhtiyaç varsa seçin. Daha sonra “Kaydı yinele” ile de kaydedebilirsiniz."});
    if(d.ShowDialog()!=DialogResult.OK)return 1;
    chosen.AddRange(list.CheckedItems.Cast<string>());
   }
   Core.Idle();
   if(!retry){
   string mark=Path.Combine(c.Terminal,".pdks-v3-"+b.Code);
   if(b.HasTerm){
    Core.NoLink(c.Terminal);
    Core.Need(!File.Exists(Path.Combine(c.Terminal,Core.Term+".exe"))||File.Exists(mark),"Önceden kurulu terminal uygulaması korunuyor.");
    Directory.CreateDirectory(c.Terminal);Core.NoLink(mark);
    if(!File.Exists(mark))using(var m=File.Open(mark,FileMode.CreateNew,FileAccess.Write,FileShare.None)){}
   }
   Core.Apply(b,plan);
   }
   string report=c.Register(b,chosen);
   if(chosen.Count<available.Length)report+="\r\nİşaretlenmeyenler atlandı.";
   if(gaps.Length>0)report+="\r\nBulunamadı   "+String.Join(", ",gaps);
   bool issue=gaps.Length>0||report.Contains("HATA");
   MessageBox.Show("Makine dosyaları doğrulandı.\r\n"+report+"\r\nUygulama ve cihaz testleri ayrıca yapılmalıdır.",TitleText,MessageBoxButtons.OK,issue?MessageBoxIcon.Warning:MessageBoxIcon.Information);
   return issue?2:0;
 }
 [STAThread] public static int Main(string[] args){
  try{
   Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
   Core.Need(Environment.OSVersion.Platform==PlatformID.Win32NT&&Environment.Is64BitProcess,"Windows x64 gereklidir.");
   var c=Core.PC();
   if(args.Length==3&&(args[0]=="/makine"||args[0]=="/onar"))return Machine(c,args[1],args[2],args[0]=="/onar");
   if(Core.Admin()&&!Confirm("Bu pencere yönetici olarak açıldı. Başka hesaba ait VirtualStore dosyalarını kaçırabilirsiniz. Günlük Sentez hesabını kullandığınızdan emin misiniz?"))return 1;
   Application.Run(new UI(c));return 0;
  }catch(Exception ex){Error(ex.Message);return 1;}
 }
}
}
