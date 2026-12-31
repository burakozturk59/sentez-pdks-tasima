// Synthetic files only. No registry, UAC, network, terminal, or COM calls.
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Collections.Generic;
namespace PDKS {
class Tests {
 static int count;
 static string root;
 static Core NewPC(string name) {
   var r=Path.Combine(root,name);
   var c=new Core(Path.Combine(r,"Program Files (x86)"),Path.Combine(r,"Yerel"),Path.Combine(r,"SysWOW64"),Path.Combine(r,"Masaüstü"));
   Directory.CreateDirectory(c.Local); Directory.CreateDirectory(c.Sys);
   return c;
 }
 static string Put(string dir,string n,string content){
   Directory.CreateDirectory(dir);string p=Path.Combine(dir,n);File.WriteAllText(p,content,new UTF8Encoding(false));return p;
 }
 static void Pass(bool ok,string msg){
   if(!ok)throw new Exception(msg);Console.WriteLine("PASS "+(++count)+" "+msg);
 }
 static void Reject(Action fn,string msg){
   try{fn();}catch(IOException){Pass(true,msg);return;}throw new Exception("Not rejected: "+msg);
 }
 public static int Main(){
  string shipped=Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"..","..","PDKS-Tasima.exe"));
  var binary=System.Reflection.Assembly.LoadFrom(shipped);
  var engine=binary.GetType("PDKS.Core",true);
  var instance=Activator.CreateInstance(engine,new object[]{"p","l","s","d"});
  var valid=engine.GetMethod("Valid");
  Pass(binary.GetName().Version.ToString()=="3.1.0.0" && instance!=null &&
    (bool)valid.Invoke(null,new object[]{"Ana/Database.mdb"}) &&
    !(bool)valid.Invoke(null,new object[]{"Ana/../bad.exe"}) &&
    ((string[])engine.GetField("All").GetValue(null)).Length==23,
    "packaged EXE: version, startup, Split and component list");
  root=Path.Combine(Path.GetTempPath(),"PDKS-TEST-"+Guid.NewGuid().ToString("N").Substring(0,8));
  Directory.CreateDirectory(root);Console.WriteLine("Test folder "+root);
  try{
   Core a=NewPC("OLD");Core dest=NewPC("NEW");
   var usb=Path.Combine(root,"USB [test]");Directory.CreateDirectory(usb);
   Put(a.Old,Core.Launcher,"mock program");var db=Put(a.Old,Core.DB,"");
   Reject(()=>a.Backup(a.Old,db,usb),"empty database rejected");
   File.WriteAllBytes(db,new byte[26775552]);
   var oldHash=Core.Hash(db);
   var alt=Put(a.Virtual(a.Old),Core.DB,"different profile db");
   Put(a.Virtual(a.Old),"TR500.CPY","sample archive");
   Put(a.Virtual(a.Old),"Tr122026.tnf","test");
   Put(a.Old,"x.reg","skip"); Put(a.Old,"Uninstall.exe","skip");Put(a.Old,"AR2PROEVAL1170.EXE","skip");
   Put(a.Old,"NOTLAR.txt","ignore");
   Put(a.Terminal,Core.Term+".exe","terminal");Put(a.Terminal,"system.ini","old");Put(a.Terminal,"datEnrollDat.mdb","sample");
   Put(a.Virtual(a.Terminal),"system.ini","profile");Put(a.Virtual(a.Terminal),"system2.ini","profile2");
   Put(a.Virtual(a.Terminal),"timerecords.txt","mock events only");
   var support=Path.Combine(a.Terminal,"support");
   foreach(string name in Core.All)Put(support,name,"test data");
   Put(a.Sys,"SBXPC.ocx","active version");
   Pass(a.Candidates().Contains(a.Old)&&a.Data(a.Old).Count==2,"two source database choices");
   var l=Put(a.Virtual(a.Old),"Database.ldb","lock");
   Reject(()=>a.Backup(a.Old,db,usb),"lock in VirtualStore rejected"); File.Delete(l);
   Reject(()=>a.Backup(a.Old,db,a.Old),"destination inside source rejected");
   using(var s=File.Open(db,FileMode.Open,FileAccess.Write,FileShare.None))Reject(()=>a.Backup(a.Old,db,usb),"busy MDB rejected");
   var b=a.Backup(a.Old,db,usb);
   var index=Path.Combine(b.Root,Core.Index);
   Pass(oldHash==Core.Hash(db)&&b.H[b.Choice]==oldHash&&b.H.ContainsKey("Profil/Database.mdb"),"both database copies preserved");
   Pass(!b.H.Keys.Any(k=>k.Contains("NOTLAR")||k.Contains("AR2PRO")||k.Contains(".reg")||k.Contains("Uninstall")),"unrelated files omitted");
   Pass(Core.All.All(n=>b.H.ContainsKey("Bilesen/"+n))&&b.H["Bilesen/SBXPC.ocx"]==Core.Hash(Path.Combine(a.Sys,"SBXPC.ocx")),"all component groups and version priority");
   Reject(()=>Core.Verify(index,new string('A',64)),"wrong manifest digest rejected");
   var b2=Core.Verify(index,b.Stamp);
   Pass(b2.Code==b.Code&&b2.HasTerm,"portable manifest verified");
   dest.CheckTarget(b2);
   Core.Apply(b2,dest.MachinePlan(b2));Core.Apply(b2,dest.MachinePlan(b2));
   Pass(File.Exists(Path.Combine(dest.Shared,"akProgressBar.ocx"))&&File.Exists(Path.Combine(dest.Terminal,"GEN_FONT.dll"))&&Directory.GetFiles(dest.Sys).Length==0,"idempotent machine copy, no system directory writes");
   Reject(()=>dest.CheckTarget(b2),"non-V3 terminal install protected");
   Put(dest.Terminal,".pdks-v3-"+b2.Code,"");
   dest.CheckTarget(b2);Pass(true,"matching installation resumes before user step");
   dest.InstallUser(b2);
   var future=dest.Sources(dest.App);
   Pass(Core.All.All(n=>future.ContainsKey("Bilesen/"+n)),"future backup finds installed components");
   Pass(Core.Hash(Path.Combine(dest.App,Core.DB))==oldHash&&File.Exists(Path.Combine(dest.App,Core.Launcher))&&File.Exists(Path.Combine(dest.App,"TR500.CPY")),"restored app, selected 26,775,552 byte file and history");
   Pass(File.ReadAllText(Path.Combine(dest.Virtual(dest.Terminal),"system.ini"))=="profile","profile settings preferred");
   Pass(!File.Exists(Path.Combine(dest.Virtual(dest.Terminal),"timerecords.txt"))&&b.H.ContainsKey("TProfil/timerecords.txt"),"old transfer file archived only");
   Reject(()=>dest.CheckTarget(b2),"existing installation protected");
   Reject(()=>dest.InstallUser(b2),"second restore cannot overwrite user database");
   var changed=Put(dest.Terminal,"GEN_FONT.dll","existing different");
   Reject(()=>Core.Apply(b2,dest.MachinePlan(b2)),"component conflict rejected");
   Pass(File.ReadAllText(changed)=="existing different","conflicting file left intact");
   var d=NewPC("NEW2");
   string newer=Put(d.Virtual(d.Terminal),"system.ini","new data");
   Reject(()=>d.CheckTarget(b2),"conflicting terminal settings rejected");File.Delete(newer);
   string oldlog=Put(d.Terminal,"timerecords.txt","existing");
   Reject(()=>d.CheckTarget(b2),"preexisting import file rejected");File.Delete(oldlog);
   var rows=File.ReadAllBytes(index);File.AppendAllText(index,new string('0',64)+"\tAna/../bad.exe\n");
   Reject(()=>Core.Verify(index,null),"directory traversal rejected");File.WriteAllBytes(index,rows);
   Pass(!Core.Valid("Bilesen/other.dll")&&!Core.Valid("TProfil/a.reg")&&!Core.Valid("Ana/X:alt.ini")&&!Core.Valid("Ana/CON.ini"),"invalid target names blocked");
   File.AppendAllText(b.FileOf("Bilesen/SBXPC.ocx"),"change");
   Reject(()=>Core.Verify(index,null),"modified file rejected");
   var dv=NewPC("OLDPROFILE"); Put(dv.Old,Core.Launcher,"old");Put(dv.Old,Core.DB,"old db");
   Reject(()=>dv.CheckTarget(b2),"preexisting legacy installation protected");
   var userdb=Put(d.Virtual(d.Terminal),"datEnrollDat.mdb","unrelated db");
   Reject(()=>d.CheckTarget(b2),"unrelated terminal profile protected");File.Delete(userdb);
   var altBackup=a.Backup(a.Old,alt,usb);d.CheckTarget(altBackup);d.InstallUser(altBackup);
   Pass(Core.Hash(Path.Combine(d.App,Core.DB))==Core.Hash(alt),"user-selected virtual database");
   var trial=Path.Combine(a.Local,"Sentez-Deneme-123-456");Put(trial,Core.Launcher,"demo");Put(trial,Core.DB,"demo db");
   Pass(a.Candidates().Contains(trial),"V2 trial discovery");
   var plain=NewPC("PLAIN");Put(plain.App,Core.Launcher,"program");var p=Put(plain.App,Core.DB,"standalone");
   Pass(plain.Candidates().Contains(plain.App),"V3 discovery");
   var q=plain.Backup(plain.App,p,usb);
   Pass(!q.HasTerm&&plain.MachinePlan(q).Count==0,"standalone backup without terminal or components");
   File.Delete(q.FileOf(q.Choice));Reject(()=>Core.Verify(Path.Combine(q.Root,Core.Index),null),"missing file rejected");
   Console.WriteLine(count+" checks passed.");return 0;
  }finally{Directory.Delete(root,true);}
 }
}
}
