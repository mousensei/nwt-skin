using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Security.Cryptography;
using System.Threading;

namespace NwtStyle {
internal sealed class Skin {
    const string Backup = "NwtUI-original-3045.zip";
    static readonly Encoding Utf8 = new UTF8Encoding(false, true);
    readonly string root;
    readonly string[][] rows;
    readonly Dictionary<string,byte[]> parts = new Dictionary<string,byte[]>();
    public static readonly string[] Titles={"原版","浅色","深色","混合状态"};
    internal bool ClientRunning(){
        bool blocked=false;
        foreach(var p in Process.GetProcessesByName("ShiYeLine"))using(p){
            try{
                if(string.Equals(Path.GetDirectoryName(p.MainModule.FileName).TrimEnd('\\'),root.TrimEnd('\\'),StringComparison.OrdinalIgnoreCase))blocked=true;
            }catch{blocked=true;}
        }
        return blocked;
    }
    void Closed(){
        if(ClientRunning()) throw new InvalidOperationException("请先保存草稿，等待文件传完，从托盘退出内网通后重试。");
    }
    public static string Locate(string path){
        if(string.IsNullOrWhiteSpace(path))return null;
        path=path.Trim().Trim('"');
        if(File.Exists(path))path=Path.GetDirectoryName(path);
        if(!Path.IsPathRooted(path)||path.StartsWith(@"\\"))return null;
        foreach(var d in new[]{path,Path.Combine(path,"Nwt")})
            if(File.Exists(Path.Combine(d,"ShiYeLine.exe"))&&Directory.Exists(Path.Combine(d,@"res\ShiYeLine")))return Path.GetFullPath(d);
        return null;
    }
    static string Digest(byte[] data){
        if(data==null)return "-";
        using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(data)).Replace("-","");
    }
    static byte[] Unpack(ZipArchiveEntry e){
        if(e==null || e.Length>8388608) throw new InvalidDataException("资源包不完整。");
        using(var s=e.Open())using(var b=new MemoryStream()){s.CopyTo(b);return b.ToArray();}
    }
    public Skin(string path){
        root=Locate(path);
        if(root==null)throw new InvalidOperationException("请选择含 ShiYeLine.exe 的内网通安装目录。");
        using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("themes"))
        using(var z=new ZipArchive(s,ZipArchiveMode.Read)){
            rows=Utf8.GetString(Unpack(z.GetEntry("resources.tsv"))).Split('\n').Select(l=>l.Split('\t')).ToArray();
            if(rows.Length!=532)throw new InvalidDataException("皮肤清单不完整。");
            foreach(var e in z.Entries) if(e.Name!="resources.tsv"){
                var data=Unpack(e);
                if(Digest(data)!=e.Name)throw new InvalidDataException("皮肤校验失败，请重新获取工具。");
                parts.Add(e.Name,data);
            }
        }
    }
    string Safe(string rel){return SafeAt(root,rel);}
    static string SafeAt(string d,string rel){
        foreach(var name in rel.Split('\\')){
            if(name=="."||name==".."||name.IndexOfAny(Path.GetInvalidFileNameChars())>=0)throw new InvalidDataException();
            if((File.GetAttributes(d)&FileAttributes.ReparsePoint)!=0)throw new IOException("不支持链接目录。");
            d=Path.Combine(d,name);
        }
        try{if((File.GetAttributes(d)&FileAttributes.ReparsePoint)!=0)throw new IOException("不支持链接文件。");}
        catch(FileNotFoundException){}
        return d;
    }
    static byte[] Read(string path){
        if(!File.Exists(path))return null;
        if(new FileInfo(path).Length>8388608)throw new IOException("皮肤资源异常，请检查安装目录。");
        return File.ReadAllBytes(path);
    }
    static void Verify(string key,byte[] data,string expected){
        if(Digest(data)!=expected)throw new InvalidDataException("文件校验不符，请检查版本或其他皮肤修改。  "+Path.GetFileName(key));
    }
    // Trailing digests are recognized upgrade sources, never target states.
    static bool Known(string[] row,string hash){
        return row.Skip(1).Take(3).Contains(hash)||row.Skip(6).Contains(hash);
    }
    public int Current(){
        bool[] match={true,true,true};
        foreach(var row in rows){
            var sha=Digest(Read(Safe(row[0])));
            if(!Known(row,sha))throw new InvalidDataException("与 3.4.3045 资源不匹配，已停止。  "+Path.GetFileName(row[0]));
            for(int i=0;i<3;i++)match[i]&=row[i+1]==sha;
        }
        int state=Array.IndexOf(match,true);
        return state<0?3:state;
    }
    void SaveOriginal(string backup){
        string tmp=backup+"."+Guid.NewGuid().ToString("N");
        try{
            using(var stream=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write))
            using(var zip=new ZipArchive(stream,ZipArchiveMode.Create)){
                foreach(var r in rows){
                    if(r[1]=="-"||(r[1]==r[2]&&r[1]==r[3]))continue;
                    var data=Read(Safe(r[0])); Verify(r[0],data,r[1]);
                    using(var s=zip.CreateEntry(r[0].Replace('\\','/')).Open())s.Write(data,0,data.Length);
                }
            }
            File.Move(tmp,backup);
        }finally{if(File.Exists(tmp))File.Delete(tmp);}
    }
    // v1.0.0 left four layouts intact. v1.0.0 through v1.0.4 also left
    // config.xml intact. Only add missing entries from verified stock files.
    void ExtendOriginalBackup(string backup){
        var additions=new[]{@"layout\RecvMsgItem.xml",@"layout\SendMsgItem.xml",
            @"layout\RecvQGroupMsgItem.xml",@"layout\ShareDownloadDialog.xml",@"value\config.xml"};
        var entries=new Dictionary<string,byte[]>();
        using(var file=File.OpenRead(backup))
        using(var z=new ZipArchive(file,ZipArchiveMode.Read)){
            foreach(var name in additions){
                string rel=@"res\ShiYeLine\"+name, key=rel.Replace('\\','/');
                if(z.GetEntry(key)!=null)continue;
                var data=Read(Safe(rel));
                Verify(rel,data,rows.Single(r=>r[0]==rel)[1]);
                entries.Add(key,data);
            }
        }
        if(entries.Count==0)return;
        string tmp=backup+"."+Guid.NewGuid().ToString("N")+".tmp";
        try{
            File.Copy(backup,tmp);
            using(var file=File.Open(tmp,FileMode.Open,FileAccess.ReadWrite,FileShare.None))
            using(var z=new ZipArchive(file,ZipArchiveMode.Update)){
                foreach(var pair in entries)
                    using(var s=z.CreateEntry(pair.Key).Open())s.Write(pair.Value,0,pair.Value.Length);
            }
            using(var file=File.OpenRead(tmp))
            using(var z=new ZipArchive(file,ZipArchiveMode.Read)){
                foreach(var r in rows){
                    if(r[1]=="-"||(r[1]==r[2]&&r[1]==r[3]))continue;
                    Verify(r[0],Unpack(z.GetEntry(r[0].Replace('\\','/'))),r[1]);
                }
            }
            Closed();
            File.Replace(tmp,backup,backup+"."+Guid.NewGuid().ToString("N")+".bak");
        }finally{if(File.Exists(tmp))File.Delete(tmp);}
    }

    byte[] Render(string[] row,int mode,byte[] stock){
        if(mode==0||row[3+mode]=="-")return stock;
        var payload=parts[row[3+mode]];
        if(!row[0].EndsWith(".xml"))return payload;
        var lines=System.Text.RegularExpressions.Regex.Split(Utf8.GetString(stock),"(?<=\n)");
        var result=new StringBuilder();
        foreach(var part in Utf8.GetString(payload).Split('\0')){
            result.Append(part[0]=='+'?part.Substring(1):lines[int.Parse(part,System.Globalization.CultureInfo.InvariantCulture)]);
        }
        return Utf8.GetBytes(result.ToString());
    }
    // Nwt reads this machine-wide preference after loading the message layout.
    // Keep the original file bytes (including its BOM and any non-XML data).
    const string Black="<CharColor>255,0,0,0</CharColor>";
    const string White="<CharColor>255,255,255,255</CharColor>";
    const string Marker="NwtUI-CharColor-3045.txt";
    const string Options=@"Nwt\cache\cfg\Option.xml";
    internal string ColorNotice {get; private set;}
    string OptionsFolder(){
#if SKIN_TEST
        return Path.Combine(root,"MockPublic");
#else
        string install=Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Nwt","InstallPath",null) as string;
        if(!String.Equals(root.TrimEnd('\\'),Locate(install),StringComparison.OrdinalIgnoreCase))return null;
        var folder=Environment.GetEnvironmentVariable("PUBLIC");
        if(String.IsNullOrEmpty(folder)||!Path.IsPathRooted(folder)||folder.StartsWith(@"\\"))return null;
        return Path.GetFullPath(folder);
#endif
    }
    void PlanColor(int mode,List<Change> changes){
        ColorNotice=null;
        var mark=Read(Safe(Marker));
        var original=Utf8.GetBytes(Black);
        if(mark!=null&&!mark.SequenceEqual(original))throw new IOException("字色备份不匹配，已保留原文件。");
        if(mode!=2 && mark==null)return;
        var folder=OptionsFolder();
        if(folder==null||!File.Exists(Path.Combine(folder,Options))){
            if(mode==2)ColorNotice="未找到对应的字色设置。如出现黑字，请在聊天窗口将字体颜色设为白色。";
            else ColorNotice="未找到对应的字色设置，已保留字色备份。";
            return;
        }
        var path=SafeAt(folder,Options);
        var bytes=Read(path);
        if(bytes==null)throw new IOException("字色设置发生变化，请重试。");
        var raw=Encoding.GetEncoding(28591);
        string text=raw.GetString(bytes);
        var change=new Change{Key=Options,Folder=folder,Before=bytes};
        int index=text.IndexOf("<CharColor>",StringComparison.Ordinal);
        if(index<0||index!=text.LastIndexOf("<CharColor>",StringComparison.Ordinal)){
            ColorNotice="未识别统一字色设置，已保留原配置。";
            return;
        }
        if(mode==2){
            if(text.Contains(White))return;
            if(!text.Contains(Black)){
                ColorNotice="已保留自定义字色。如果文字偏暗，可在聊天窗口改成白色。";
                return;
            }
            if(mark==null)changes.Add(new Change{Key=Marker,After=original});
            change.After=raw.GetBytes(text.Replace(Black,White));
            changes.Add(change);
        }else{
            if(text.Contains(White)){
                change.After=raw.GetBytes(text.Replace(White,Black));
                changes.Add(change);
            }
            changes.Add(new Change{Key=Marker,Before=mark});
        }
    }
    sealed class Change {public string Key,Folder;public byte[] Before,After;}
    void Write(Change change,bool revert){
        string path=SafeAt(change.Folder??root,change.Key);
        byte[] expected=revert?change.After:change.Before;
        byte[] target=revert?change.Before:change.After;
        Verify(path,Read(path),Digest(expected));
        if(target==null){File.Delete(path);return;}
        string tmp=path+"."+Guid.NewGuid().ToString("N");
        try{
            using(var f=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write)){f.Write(target,0,target.Length);f.Flush(true);}
            Verify(tmp,Read(tmp),Digest(target));
            if(expected==null)File.Move(tmp,path);
            else File.Replace(tmp,path,null);
        }finally{if(File.Exists(tmp))File.Delete(tmp);}
    }
    internal void Apply(int mode,Action<int> progress){
        if(mode<0||mode>2)throw new ArgumentException();
        using(var gate=new Mutex(false,@"Local\NwtSkinDeploy")){
            bool held=false;
            try{
                try{held=gate.WaitOne(0);}catch(AbandonedMutexException){held=true;}
                if(!held)throw new IOException("另一个换肤任务正在运行。");
                Closed();
                int state=Current();
                var colors=new List<Change>();
                PlanColor(mode,colors);
                if(state==mode && colors.Count==0)return;
                var parent=Directory.GetParent(root);
                if(parent!=null && File.Exists(Path.Combine(parent.FullName,@"wechat4_tools\release.json")))
                    throw new IOException("这是维护版目录，请用原有深浅色切换工具。");
                string backup=Safe(Backup);
                if(!File.Exists(backup)){
                    if(state!=0)throw new IOException("找不到原版备份，请先用原来的工具恢复原版。");
                    SaveOriginal(backup);
                }
                ExtendOriginalBackup(backup);
                var changes=new List<Change>();
                using(var stream=File.OpenRead(backup))
                using(var zip=new ZipArchive(stream,ZipArchiveMode.Read)){
                    foreach(var r in rows){
                        if(r[1]==r[2]&&r[1]==r[3]){
                            if(r.Length==6 || Digest(Read(Safe(r[0])))==r[1])continue;
                            // Old releases saved stock copies of menu and branding files.
                        }
                        var orig=r[1]=="-"?null:Unpack(zip.GetEntry(r[0].Replace('\\','/')));
                        Verify(r[0],orig,r[1]);
                        var before=Read(Safe(r[0]));
                        var key=Digest(before);
                        if(!Known(r,key))throw new IOException("资源已变化，请重试。");
                        if(key==r[mode+1])continue;
                        var after=Render(r,mode,orig);
                        Verify(r[0],after,r[mode+1]);
                        changes.Add(new Change{Key=r[0],Before=before,After=after});
                    }
                }
                changes.AddRange(colors);
                var done=new Stack<Change>();
                try{
                    Closed();
                    foreach(var item in changes){
                        if(done.Count%50==0||item.Folder!=null)Closed();
                        Write(item,false); done.Push(item);
                        if(done.Count%10==0)progress(done.Count*95/changes.Count);
                    }
                    Closed();
                    if(Current()!=mode)throw new IOException("最终校验未通过。");
                    progress(100);
                }catch(Exception err){
                    int failed=0;
                    foreach(var item in done)try{Write(item,true);}catch{failed++;}
                    if(failed!=0)throw new IOException("有文件被占用。请退出内网通后重新选择原版，保留安装目录下的备份。",err);
                    throw;
                }
            }finally{if(held)gate.ReleaseMutex();}
        }
    }
}
}
