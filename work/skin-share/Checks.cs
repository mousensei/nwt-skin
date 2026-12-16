using System;
using System.IO;
using System.Linq;
using System.Text;
namespace NwtStyle {
class Checks {
 static void Must(bool b){if(!b)throw new Exception("check failed");}
 static void Fails(Action f){bool failed=false;try{f();}catch(Exception e){failed=true;Console.WriteLine("expected: "+e.Message);}Must(failed);}
 [STAThread]static void Main(string[] args){
    string root=Path.GetFullPath(args[0]);
    Must(File.Exists(Path.Combine(root,"fixture.test")));
    Must(new FileInfo(Path.Combine(root,"ShiYeLine.exe")).Length==0);
    Must(Skin.Locate(Path.GetDirectoryName(root))==root);
    string home=Path.GetDirectoryName(root);
    string desk=Path.Combine(home,"Desktop"),prog=Path.Combine(home,"Programs");
    string d=Path.Combine(desk,"内网通.lnk"),p=Path.Combine(prog,@"内网通\内网通.lnk");
    Shortcuts.Sync(root,false,home,desk,prog);
    Must(File.Exists(d)&&File.Exists(p));
    var first=File.ReadAllBytes(p);
    Shortcuts.Sync(root,false,home,desk,prog);
    Must(first.SequenceEqual(File.ReadAllBytes(p)));
    dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
    dynamic existing=shell.CreateShortcut(d);
    Must(existing.IconLocation==Path.Combine(root,"ShiYeLine.exe")+",0");
    existing.IconLocation=Path.Combine(home,"NwtUI","Green-06.ico")+",0";
    existing.Save();
    Shortcuts.Sync(root,false,home,desk,prog);
    existing=shell.CreateShortcut(d);
    Must(existing.IconLocation==Path.Combine(root,"ShiYeLine.exe")+",0");
    existing.Arguments="user-edit";existing.Save();
    Shortcuts.Sync(root,true,home,desk,prog);
    Must(!File.Exists(p)&&File.Exists(d));
    Shortcuts.Sync(root,false,home,desk,prog);
    Must(File.Exists(Path.Combine(desk,"内网通（新版）.lnk")));
    Shortcuts.Sync(root,true,home,desk,prog);
    Must(!File.Exists(p)&&!File.Exists(Path.Combine(desk,"内网通（新版）.lnk"))&&File.Exists(d));
    Console.WriteLine("Shortcut install, conflict, repeat and restore OK");
    var s=new Skin(root);
    Must(s.Current()==0);
    string sentinel=Path.Combine(root,"test-data.txt");File.WriteAllText(sentinel,"keep");
    string edited=Path.Combine(root,@"res\ShiYeLine\layout\MainDialog.xml");
    var data=File.ReadAllBytes(edited);
    File.AppendAllText(edited,"foreign");
    Fails(()=>s.Apply(1,i=>{}));Must(File.ReadAllText(edited).EndsWith("foreign"));
    File.WriteAllBytes(edited,data);
    Fails(()=>s.Apply(1,i=>{if(i>=15)throw new Exception("test interruption");}));
    Must(s.Current()==0);
    var backup=Path.Combine(root,"NwtUI-original-3045.zip");var bytes=File.ReadAllBytes(backup);
    File.WriteAllText(backup,"damaged");
    Fails(()=>s.Apply(2,i=>{}));Must(s.Current()==0);
    File.WriteAllBytes(backup,bytes);
    string logo=Path.Combine(root,@"res\ShiYeLine\image\LogoBkg.png");
    var origLogo=File.ReadAllBytes(logo);
    foreach(int m in new[]{2,2,1,0,1,2,0}){
        
        s.Apply(m,i=>{});
        Must(s.Current()==m);Must(File.ReadAllBytes(logo).SequenceEqual(origLogo));Must(bytes.SequenceEqual(File.ReadAllBytes(backup)));
        Must(File.ReadAllText(sentinel)=="keep");Console.WriteLine(Skin.Titles[m]+" OK");
    }
    Must(File.ReadAllBytes(edited).SequenceEqual(data));
    if(args.Length>1){
        string previous=Path.GetFullPath(args[1]);
        Must(File.Exists(Path.Combine(previous,"fixture.test")));
        var old=new Skin(previous);
        Must(old.Current()==3);
        old.Apply(2,i=>{});
        Must(old.Current()==2);
        old.Apply(0,i=>{});
        Must(old.Current()==0);
        Console.WriteLine("1.6.3 upgrade and restore OK");
    }
    Console.WriteLine("PASS");
 }
}
}