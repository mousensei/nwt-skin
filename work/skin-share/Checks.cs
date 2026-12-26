using System;
using System.IO;
using System.Linq;
using System.Text;
namespace NwtStyle {
class Checks {
 static void Must(bool b){if(!b)throw new Exception("check failed");}
 static void Fails(Action f){bool failed=false;try{f();}catch(Exception e){failed=true;Console.WriteLine("expected: "+e.Message);}Must(failed);}
 static void CheckReadability(string root, bool dark){
    var config=File.ReadAllText(Path.Combine(root,@"res\ShiYeLine\value\config.xml"));
    Must(config.Contains("<DialogRadius>8</DialogRadius>"));
    Must(config.Contains("<MenuMinWidth>150</MenuMinWidth>") && config.Contains("<MenuItemHeight>24</MenuItemHeight>"));
    string layout=Path.Combine(root,@"res\ShiYeLine\layout");
    foreach(string item in new[]{"RecvMsgItem","RecvQGroupMsgItem","SendMsgItem"}){
        string text=File.ReadAllText(Path.Combine(layout,item+".xml"));
        bool sent=item.StartsWith("Send");
        if(dark && item=="RecvQGroupMsgItem"){
            Must(text.Contains("NwtGroupRecvText.png") && text.Contains("ID_COLOR_NWT_RECEIVED") && text.Contains("RichEdit=\"true\""));
            using(var bitmap=new System.Drawing.Bitmap(Path.Combine(root,@"res\ShiYeLine\image\NwtGroupRecvText.png")))
                Must((bitmap.GetPixel(40,18).ToArgb()&0xffffff)==0x2f2f30);
        }else Must(text.Contains(sent?"NwtSendText.png":"NwtRecvText.png")&&text.Contains(dark&&!sent?"ID_COLOR_NWT_RECEIVED":"ID_COLOR_NWT_CHAT_INK"));
        string card=File.ReadAllText(Path.Combine(layout,item.Replace("Msg","File")+".xml"));
        Must(card.Contains(sent?"EditSendMsg.png":"EditRecvMsg.png"));
    }
    foreach(string view in new[]{"QGroupHeadButton","QGroupItem","QGroupItem2","QGroupChatListItem","QGroupMessageItem","SearchResultQGroupItem"}){
        string xml=File.ReadAllText(Path.Combine(layout,view+".xml"));
        Must(xml.Contains("<QGroupHeadView ") && !xml.Contains("GroupAvatar"));
    }
    using(var group=new System.Drawing.Bitmap(Path.Combine(root,@"res\ShiYeLine\image\QGroup.png"))){
        if(!dark){
            Must(group.GetPixel(0,24).A==255 && group.GetPixel(47,24).A==255);
            Must(group.GetPixel(24,0).A==255 && group.GetPixel(24,47).A==255);
        }
        Must(group.Width==48 && group.Height==48);
        Must((group.GetPixel(24,24).ToArgb() & 0xffffff)==(dark ? 0x234B3F : 0x2A9B75));
        Must(group.GetPixel(24,24).A==255 && group.GetPixel(0,0).A==0);
    }
    if(dark){
        string colors=File.ReadAllText(Path.Combine(root,@"res\ShiYeLine\value\color.xml"));
        Must(colors.Contains("ID_COLOR_NWT_RECEIVED" + "\">255,255,255,255<"));
        Must(colors.Contains("ID_COLOR_NWT_CHAT_INK" + "\">255,255,255,255<"));
        Must(!File.ReadAllText(Path.Combine(layout,"QGroupHeadButton.xml")).Contains("HeadFrame="));
        using(var avatar=new System.Drawing.Bitmap(Path.Combine(root,@"res\ShiYeLine\image\GroupAvatar76.png"))){
            for(int y=0;y<avatar.Height;y++)for(int x=0;x<avatar.Width;x++){
                var p=avatar.GetPixel(x,y);
                Must(p.G<=Math.Max(p.R,p.B)+2);
            }
        }
        string[] images={"NwtRecvText","NwtSendText","ChatRightBkg","ChatFullBkg","EditRecvMsg"};
        int[] rgb={0x2f2f30,0x2f2f30,0x2b2c2f,0x2b2c2f,0x2f2f30};
        for(int k=0;k<images.Length;k++){
            using(var bitmap=new System.Drawing.Bitmap(Path.Combine(root,@"res\ShiYeLine\image",images[k]+".png")))
                Must((bitmap.GetPixel(bitmap.Width/2,bitmap.Height/2).ToArgb()&0xffffff)==rgb[k]);
        }
    }
    // Keep the selected tab's upper and lower stretch regions visually symmetric.
    using(var tabs=new System.Drawing.Bitmap(Path.Combine(root,@"res\ShiYeLine\image\TabButton.png"))){
        Must(tabs.Width==72&&tabs.Height==26);
        for(int x=54;x<66;x++)for(int y=0;y<6;y++){
            var top=tabs.GetPixel(x,y);
            var bottom=tabs.GetPixel(x,25-y);
            Must(Math.Abs(top.A-bottom.A)<=5);
            if(top.A>128)Must(Math.Abs(top.G-bottom.G)<=5&&Math.Abs(top.R-bottom.R)<=5);
        }
    }
    string popup=File.ReadAllText(Path.Combine(layout,"ShareDownloadDialog.xml"));
    Must(popup.Contains("CLOSE,Close2.png")&&popup.Contains("BatchSendBkg.png"));
    var layers=new System.Xml.XmlDocument();
    layers.LoadXml(popup);
    var bg=layers.SelectNodes("/SkinDialog/SkinLayout");
    Must(bg.Count==(dark?1:2));
    if(!dark){
        Must(bg[0].Attributes["BkgColor"].Value=="ID_COLOR_WC_SURFACE");
        foreach(string edge in new[]{"Left","Top","Right","Bottom"})
            Must(bg[0].Attributes["AlignParent"+edge].Value=="0");
        Must(bg[1].Attributes["BkgImage"].Value=="BatchSendBkg.png");
        using(var folder=new System.Drawing.Bitmap(Path.Combine(root,@"res\ShiYeLine\image\FolderIcon42.png"))){
            Must(folder.Width==42 && folder.Height==42 && folder.GetPixel(0,0).A==0);
            Must(folder.GetPixel(10,8).A==255 && folder.GetPixel(10,8).G<150);
            Must(folder.GetPixel(28,8).A==0 && folder.GetPixel(28,12).A==255);
            Must(folder.GetPixel(22,13).G>220 && folder.GetPixel(22,18).G<190);
        }
        using(var open=new System.Drawing.Bitmap(Path.Combine(root,@"res\ShiYeLine\image\OpenFolder.png"))){
            Must(open.Width==16 && open.Height==16 && open.GetPixel(8,9).A==0);
            Must(open.GetPixel(1,8).A==255 && open.GetPixel(1,8).G<80);
            Must(open.GetPixel(4,2).A==255 && open.GetPixel(12,2).A==0);
        }
    }
    Must(popup.Contains("ShareDownloadListView Id=\"101\"")&&popup.Contains("SkinHyperlink Id=\"100\""));
    Must(File.ReadAllText(Path.Combine(layout,"ShareDownloadItem.xml")).Contains("ID_COLOR_NWT_DOWNLOAD_STATUS"));
 }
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
    string configPath=Path.Combine(root,@"res\ShiYeLine\value\config.xml");
    var originalConfig=File.ReadAllBytes(configPath);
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
    string opt=Path.Combine(root,@"MockPublic\Nwt\cache\cfg\Option.xml");
    string marker=Path.Combine(root,"NwtUI-CharColor-3045.txt");
    Directory.CreateDirectory(Path.GetDirectoryName(opt));
    var black=Encoding.UTF8.GetBytes("\uFEFF<UserOption>\r\n<CharColor>255,0,0,0</CharColor>\r\n<Other>示例</Other></UserOption>");
    var white=Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(black).Replace("255,0,0,0","255,255,255,255"));
    File.WriteAllBytes(opt,black);
    Fails(()=>s.Apply(2,i=>{if(i==100)throw new Exception("test color rollback");}));
    Must(s.Current()==0 && black.SequenceEqual(File.ReadAllBytes(opt))&&!File.Exists(marker));
    foreach(int m in new[]{2,2,1,0,1,2,0}){
        
        s.Apply(m,i=>{});
        Must((m==2?white:black).SequenceEqual(File.ReadAllBytes(opt)));
        Must(File.Exists(marker)==(m==2));
        Must(File.Exists(Path.Combine(root,@"res\ShiYeLine\image\NwtGroupRecvText.png"))==(m==2));
        if(m!=0)CheckReadability(root,m==2);
        else Must(originalConfig.SequenceEqual(File.ReadAllBytes(configPath)));
        Must(s.Current()==m);Must(File.ReadAllBytes(logo).SequenceEqual(origLogo));Must(bytes.SequenceEqual(File.ReadAllBytes(backup)));
        Must(File.ReadAllText(sentinel)=="keep");Console.WriteLine(Skin.Titles[m]+" OK");
    }
    Must(File.ReadAllBytes(edited).SequenceEqual(data));
    // Recreate v1.0.4: a themed install with the stock config and no config backup.
    s.Apply(1,i=>{});
    File.WriteAllBytes(configPath,originalConfig);
    using(var file=File.Open(backup,FileMode.Open,FileAccess.ReadWrite,FileShare.None))
    using(var z=new System.IO.Compression.ZipArchive(file,System.IO.Compression.ZipArchiveMode.Update))
        z.GetEntry("res/ShiYeLine/value/config.xml").Delete();
    byte[] oldBackup=File.ReadAllBytes(backup);
    Must(s.Current()==3);
    s.Apply(2,i=>{});
    CheckReadability(root,true);
    File.WriteAllBytes(opt,black);
    s.Apply(2,i=>{});
    Must(File.ReadAllBytes(opt).SequenceEqual(white));
    var custom=Encoding.UTF8.GetBytes("<UserOption><CharColor>255,80,160,190</CharColor></UserOption>");
    File.WriteAllBytes(opt,custom);
    s.Apply(2,i=>{});
    Must(File.ReadAllBytes(opt).SequenceEqual(custom));
    Must(Directory.GetFiles(root,"NwtUI-original-3045.zip.*.bak").Any(f=>File.ReadAllBytes(f).SequenceEqual(oldBackup)));
    s.Apply(0,i=>{});
    Must(s.Current()==0 && originalConfig.SequenceEqual(File.ReadAllBytes(configPath)));
    Must(File.ReadAllBytes(opt).SequenceEqual(custom)&&!File.Exists(marker));
    Console.WriteLine("Color sync, custom color, rollback, legacy config and restore OK");
    if(args.Length>1){
        string previous=Path.GetFullPath(args[1]);
        Must(File.Exists(Path.Combine(previous,"fixture.test")));
        Must(new FileInfo(Path.Combine(previous,"ShiYeLine.exe")).Length==0);
        var old=new Skin(previous);
        Must(old.Current()==(args.Length>2?int.Parse(args[2]):3));
        old.Apply(1,i=>{});
        Must(old.Current()==1);
        CheckReadability(previous,false);
        old.Apply(2,i=>{});
        Must(old.Current()==2);
        CheckReadability(previous,true);
        old.Apply(0,i=>{});
        Must(old.Current()==0);
        Must(originalConfig.SequenceEqual(File.ReadAllBytes(Path.Combine(previous,@"res\ShiYeLine\value\config.xml"))));
        Console.WriteLine("Previous release upgrade and restore OK");
    }
    Console.WriteLine("PASS");
 }
}
}
