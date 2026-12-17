using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Threading.Tasks;
using Microsoft.Win32;

[assembly:System.Reflection.AssemblyTitle("内网通换肤")]
[assembly:System.Reflection.AssemblyDescription("内网通 3.4.3045 本地界面切换工具")]
[assembly:System.Reflection.AssemblyVersion("1.0.5.0")]
[assembly:System.Reflection.AssemblyInformationalVersion("1.0.5")]

namespace NwtStyle {
internal static class Discover {
    static string FromUninstall(RegistryKey hive){
        try{
            using(var all=hive.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall")){
                if(all==null)return null;
                foreach(var name in all.GetSubKeyNames()){
                    using(var app=all.OpenSubKey(name)){
                        if(app==null || !Convert.ToString(app.GetValue("DisplayName")).Contains("内网通"))continue;
                        foreach(var key in new[]{"InstallLocation","DisplayIcon","UninstallString"}){
                            string v=Convert.ToString(app.GetValue(key)).Trim();
                            int ext=v.IndexOf(".exe",StringComparison.OrdinalIgnoreCase);
                            if(ext>=0)v=v.Substring(0,ext+4).Trim('"');
                            var dir=Skin.Locate(v);
                            if(dir!=null)return dir;
                        }
                    }
                }
            }
        }catch{}
        return null;
    }
    internal static string Find(){
        foreach(var p in Process.GetProcessesByName("ShiYeLine"))using(p){
            try{string live=Skin.Locate(p.MainModule.FileName);if(live!=null)return live;}catch{}
        }
        string local=Skin.Locate(AppDomain.CurrentDomain.BaseDirectory);
        if(local!=null)return local;
        foreach(var view in new[]{RegistryView.Registry32,RegistryView.Registry64})
            foreach(var hive in new[]{RegistryHive.CurrentUser,RegistryHive.LocalMachine})
                try{using(var key=RegistryKey.OpenBaseKey(hive,view)){
                    string installed=FromUninstall(key);
                    if(installed!=null)return installed;
                }}catch{}
        foreach(var parent in new[]{Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
            Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),@"D:\",@"C:\"}){
            foreach(var name in new[]{"内网通","Nwt","ShiYeLine"}){
                string dir=Skin.Locate(Path.Combine(parent,name));if(dir!=null)return dir;
            }
        }
        return null;
    }
}

internal sealed class Choice : Button {
    internal bool Chosen;
    internal readonly int Mode;
    internal Choice(int mode){
        Mode=mode;Text=Skin.Titles[mode];Cursor=Cursors.Hand;
        FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;
        AccessibleName=Text;
        DoubleBuffered=true;
    }
    protected override void OnPaint(PaintEventArgs e){
        Graphics g=e.Graphics;g.Clear(Color.White);
        float unit=ClientSize.Width/164f;
        g.ScaleTransform(unit,unit);g.SmoothingMode=SmoothingMode.AntiAlias;
        Action<string,int,int,int,int,int> box=(hex,x,y,w,h,r)=>{
            using(var p=new GraphicsPath())using(var b=new SolidBrush(ColorTranslator.FromHtml("#"+hex))){
                int d=r*2;p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);
                p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);
                p.CloseFigure();g.FillPath(b,p);
            }
        };
        bool dark=Mode==2;
        box(Chosen?"079566":Focused?"94cdb6":"dedfe2",0,0,164,138,12);
        box(Chosen?"f0fbf6":"ffffff",2,2,160,134,10);
        if(Mode==0){
            box("e9eef6",12,12,140,78,7);
            box("7099c8",12,12,140,25,6);
            box("ffffff",20,19,12,12,3);
            box("cfdef1",38,21,42,4,2);
            for(int i=0;i<3;i++){
                box("b2c6e0",22,42+i*15,10,10,3);
                box("a3b4c9",38,45+i*15,32+i*6,4,2);
            }
        }else{
            box(dark?"2b2c2f":"ececef",12,12,140,78,7);
            box(dark?"3b3b3d":"fafafb",17,17,47,68,4);
            box(dark?"454547":"e4e4e6",21,21,39,7,3);
            for(int i=0;i<3;i++){
                int y=34+i*17;
                box(i==0?"0eb779":dark?"818388":"bdbec0",21,y,11,11,3);
                box(dark?"9e9fa3":"a4a6aa",36,y+3,21,4,2);
            }
            box(dark?"3a3c40":"ffffff",71,23,47,12,4);
            box(dark?"35d28d":"97ed71",98,41,46,12,4);
            box(dark?"43454a":"ffffff",71,64,73,19,4);
            if(dark)box("2b2c2f",72,65,71,17,3);
            box("09ad70",124,73,16,6,2);
        }
        box(Chosen?"039768":"c9cdd1",18,105,17,17,8);
        if(!Chosen)box("ffffff",20,107,13,13,6);
        else using(var pen=new Pen(Color.White,2f))g.DrawLines(pen,new[]{new Point(22,113),new Point(25,116),new Point(31,110)});
        using(var f=new Font("Microsoft YaHei UI",14,FontStyle.Regular,GraphicsUnit.Pixel))
        using(var b=new SolidBrush(Color.FromArgb(38,42,46)))g.DrawString(Mode==0?"恢复原版":Text+"模式",f,b,41,103);
    }
}

internal sealed class Window : Form {
    readonly TextBox path=new TextBox();
    readonly Choice[] options={new Choice(2),new Choice(1),new Choice(0)};
    readonly Button browse=new Button(),apply=new Button();
    readonly Label status=new Label();
    readonly ProgressBar progress=new ProgressBar();
    readonly CheckBox links=new CheckBox{Checked=true,Text="在桌面和开始菜单创建快捷方式",AutoSize=false};
    readonly Label restoring=new Label{Text="同时移除本工具创建且未改动的快捷方式",AutoSize=false,TextAlign=ContentAlignment.MiddleLeft};
    int selected=2;
    bool busy;
    Font Face(int px,bool bold=false){return new Font("Microsoft YaHei UI",px,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);}
    void Place(Control c,int x,int y,int w,int h){
        c.SetBounds(x,y,w,h);Controls.Add(c);
    }
    void LabelAt(string s,int x,int y,int w,int h,int px,bool bold=false){
        var c=new Label{Text=s,AutoSize=false,TextAlign=ContentAlignment.MiddleLeft,
            ForeColor=bold?Color.FromArgb(32,36,40):Color.FromArgb(96,103,111),Font=Face(px,bold)};
        Place(c,x,y,w,h);
    }
    void StyleButton(Button b,string title,bool primary){
        b.Text=title;b.UseVisualStyleBackColor=false;b.FlatStyle=FlatStyle.Flat;
        b.ForeColor=primary?Color.White:Color.FromArgb(43,49,56);
        b.BackColor=primary?Color.FromArgb(0,133,87):Color.FromArgb(242,244,245);
        b.FlatAppearance.BorderSize=0;b.Cursor=Cursors.Hand;b.Font=Face(14,true);
    }
    internal Window(){
        Text="内网通换肤";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        StartPosition=FormStartPosition.CenterScreen;
        AutoScaleMode=AutoScaleMode.None;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
        ClientSize=new Size(580,499);BackColor=Color.White;Font=Face(14);
        LabelAt("内网通外观",30,20,310,37,23,true);
        LabelAt("适用于 Windows 版内网通  3.4.3045",32,60,514,24,13);
        for(int i=0;i<3;i++){
            var choice=options[i];
            choice.Click+=(s,e)=>Pick(choice.Mode);
            Place(choice,30+i*178,100,164,138);
        }
        LabelAt("内网通安装目录",31,257,450,26,14,true);
        path.Font=Face(14);path.BorderStyle=BorderStyle.FixedSingle;path.AutoSize=false;
        path.AccessibleName="安装目录";Place(path,32,289,427,30);
        StyleButton(browse,"选择目录",false);Place(browse,468,287,80,33);
        browse.Click+=delegate{
            using(var dlg=new OpenFileDialog{Title="选择内网通安装目录中的 ShiYeLine.exe",Filter="内网通主程序|ShiYeLine.exe",CheckFileExists=true}){
                if(dlg.ShowDialog(this)==DialogResult.OK)path.Text=Path.GetDirectoryName(dlg.FileName);
            }
        };
        Place(links,30,329,516,25);
        Place(restoring,30,329,516,25);
        LabelAt("快捷方式使用内网通原版图标，直接启动原版程序。",32,354,516,23,12);
        status.ForeColor=Color.FromArgb(84,91,98);status.Font=Face(13);
        status.TextAlign=ContentAlignment.MiddleLeft;Place(status,30,400,354,74);
        Place(progress,32,387,516,5);progress.Visible=false;
        StyleButton(apply,"",true);Place(apply,399,418,149,42);
        apply.Click+=async delegate{await Install();};
        path.TextChanged+=delegate{Hint();};
        FormClosing+=(s,e)=>{if(busy)e.Cancel=true;};
        Pick(2);
        using(var g=CreateGraphics()){
            var scale=g.DpiX/96f;
            if(scale!=1)Scale(new SizeF(scale,scale));
        }
        Shown+=delegate{path.Text=Discover.Find()??"";Hint();apply.Focus();};
    }
    void Hint(){
        status.Text=string.IsNullOrWhiteSpace(path.Text)?"请选择原版内网通的安装目录。":
            "请先从托盘退出内网通。首次换肤自动备份原版界面，聊天记录和个人设置保持不变。";
    }
    void Pick(int mode){
        selected=mode;
        links.Visible=mode!=0;
        restoring.Visible=mode==0;
        foreach(var c in options){c.Chosen=mode==c.Mode;c.Invalidate();}
        apply.Text=mode==0?"恢复原版":"应用"+Skin.Titles[mode]+"模式";
        Hint();
    }
    async Task Install(){
        if(busy)return;
        busy=true;
        links.Enabled=path.Enabled=browse.Enabled=apply.Enabled=false;
        foreach(var c in options)c.Enabled=false;
        progress.Value=0;progress.Visible=true;status.Text="正在核对资源，请保持内网通关闭…";
        string dir=path.Text;
        try{
            var updates=new Progress<int>(n=>{if(busy){progress.Value=n;status.Text="正在更新界面  "+n+"%";}});
            await Task.Run(()=>new Skin(dir).Apply(selected,((IProgress<int>)updates).Report));
            status.Text=Skin.Titles[selected]+"界面已就绪。可以重新打开内网通。";
            if(selected==0||links.Checked){
                try{
                    Shortcuts.Sync(dir,selected==0);
                    if(selected!=0)status.Text=Skin.Titles[selected]+"界面已就绪。请从快捷方式打开内网通。";
                }catch(Exception ex){
                    status.Text="界面已切换。部分快捷方式未更新，可从原版入口启动。";
                    MessageBox.Show(this,status.Text+"\n"+ex.Message,Text,MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
            }
        }catch(Exception e){
            string msg=e is UnauthorizedAccessException?"安装目录不可写，请联系电脑管理员。":e.Message;
            status.Text="未能完成切换，请按提示处理后重试。";
            MessageBox.Show(this,msg,Text,MessageBoxButtons.OK,MessageBoxIcon.Information);
        }finally{
            busy=false;progress.Visible=false;
            links.Enabled=path.Enabled=browse.Enabled=apply.Enabled=true;
            foreach(var c in options)c.Enabled=true;
        }
    }
    [STAThread]static void Main(){
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Window());
    }
}
}