using System;
using System.IO;
using System.Runtime.InteropServices;

namespace NwtStyle {
internal static class Shortcuts {
    const string Mark="内网通 · 新版界面快捷方式";
    static bool Same(string a,string b){return string.Equals(a,b,StringComparison.OrdinalIgnoreCase);}
    static bool Ours(dynamic link,string root,string ico){
        return link.Description==Mark && Same(link.TargetPath,Path.Combine(root,"ShiYeLine.exe"))
            && Same(link.WorkingDirectory,root) && link.Arguments==""
            && (Same(((string)link.IconLocation).Replace(", ",","),ico+",0") ||
                Same(((string)link.IconLocation).Replace(", ",","),Path.Combine(root,"ShiYeLine.exe")+",0"));
    }
    // User-local shortcuts only. Never overwrite an existing link or start the client.
    static void Update(dynamic shell,string folder,string root,string ico,bool remove){
        if(!Path.IsPathRooted(folder))throw new IOException("用户目录不可用。");
        string free=null;
        foreach(var name in new[]{"内网通.lnk","内网通（新版）.lnk"}){
            string file=Path.Combine(folder,name);
            if(!File.Exists(file)){if(free==null)free=file;continue;}
            if((File.GetAttributes(file)&FileAttributes.ReparsePoint)!=0)continue;
            dynamic prior=shell.CreateShortcut(file);
            bool owned;
            try{
                owned=Ours(prior,root,ico);
                if(owned && !remove){
                    prior.IconLocation=Path.Combine(root,"ShiYeLine.exe")+",0";
                    prior.Save();
                }
            }finally{Marshal.FinalReleaseComObject(prior);}
            if(!owned)continue;
            if(remove)File.Delete(file);
            return;
        }
        if(remove)return;
        if(free==null)throw new IOException("同名快捷方式已存在，已保留。");
        Directory.CreateDirectory(folder);
        string tmp=Path.Combine(folder,".nwt-"+Guid.NewGuid().ToString("N")+".lnk");
        try{
            dynamic link=shell.CreateShortcut(tmp);
            try{
                link.TargetPath=Path.Combine(root,"ShiYeLine.exe");
                link.WorkingDirectory=root;
                link.Description=Mark;
                link.IconLocation=link.TargetPath+",0";
                link.Save();
            }finally{Marshal.FinalReleaseComObject(link);}
            dynamic check=shell.CreateShortcut(tmp);
            try{if(!Ours(check,root,ico))throw new IOException("快捷方式校验失败。");}
            finally{Marshal.FinalReleaseComObject(check);}
            File.Move(tmp,free);
        }finally{if(File.Exists(tmp))File.Delete(tmp);}
    }
    internal static void Sync(string path,bool remove,string home,string desktop,string programs){
        var root=Skin.Locate(path);
        if(root==null || !Path.IsPathRooted(home) || !Path.IsPathRooted(programs))
            throw new IOException("无法确定快捷方式目录。");
        // Recognize shortcuts owned by 1.6.3 when upgrading.
        string ico=Path.Combine(home,"NwtUI","Green-06.ico");
        dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell",true));
        try{
            Exception error=null;
            foreach(var folder in new[]{desktop,Path.Combine(programs,"内网通")}){
                try{Update(shell,folder,root,ico,remove);}
                catch(Exception e){error=e;}
            }
            if(error!=null)throw error;
        }finally{Marshal.FinalReleaseComObject(shell);}
    }
    internal static void Sync(string path,bool remove){
        Sync(path,remove,Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),
            Environment.GetFolderPath(Environment.SpecialFolder.Programs));
    }
}
}