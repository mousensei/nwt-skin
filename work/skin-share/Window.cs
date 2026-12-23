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
[assembly:System.Reflection.AssemblyVersion("1.0.14.0")]
[assembly:System.Reflection.AssemblyInformationalVersion("1.0.14")]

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
            box(dark?"2f2f30":"ffffff",71,23,47,12,4);
            box(dark?"2f2f30":"97ed71",98,41,46,12,4);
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

internal sealed class ApplyButton : Button {
    protected override void OnPaint(PaintEventArgs e){
        if(Enabled){base.OnPaint(e);return;}
        e.Graphics.Clear(Color.FromArgb(225,245,236));
        TextRenderer.DrawText(e.Graphics,Text,Font,ClientRectangle,Color.FromArgb(0,105,69),
            TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine);
    }
}

internal sealed class Window : Form {
    readonly TextBox path=new TextBox();
    readonly Choice[] options={new Choice(2),new Choice(1),new Choice(0)};
    readonly Button browse=new Button(),apply=new ApplyButton();
    readonly LinkLabel cancelWait=new LinkLabel{Text="取消等待",Visible=false,TextAlign=ContentAlignment.MiddleLeft};
    System.Threading.CancellationTokenSource waiting;
    bool closeAfterWait;
    readonly Label status=new Label();
    readonly ProgressBar progress=new ProgressBar();
    readonly CheckBox links=new CheckBox{Checked=true,Text="在桌面和开始菜单创建快捷方式",AutoSize=false};
    readonly Label restoring=new Label{Text="同时移除本工具创建且未改动的快捷方式",AutoSize=false,TextAlign=ContentAlignment.MiddleLeft};
    int selected=-1;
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
        Text="内网通换肤 1.0.14";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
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
        LabelAt("深色模式将默认黑字改为白字，切回浅色或原版时还原。自定义字色保留。",32,354,516,23,12);
        status.ForeColor=Color.FromArgb(84,91,98);status.Font=Face(13);
        status.TextAlign=ContentAlignment.MiddleLeft;status.AutoEllipsis=true;Place(status,30,400,354,74);
        cancelWait.LinkColor=Color.FromArgb(0,105,69);
        Place(cancelWait,30,449,100,25);
        cancelWait.LinkClicked+=delegate{if(waiting!=null)waiting.Cancel();};
        Place(progress,32,387,516,5);progress.Visible=false;
        StyleButton(apply,"",true);Place(apply,399,418,149,42);
        apply.FlatAppearance.MouseDownBackColor=Color.FromArgb(0,94,62);
        apply.FlatAppearance.MouseOverBackColor=Color.FromArgb(0,117,77);
        apply.Click+=async delegate{await Install();};
        path.TextChanged+=delegate{Hint();};
        links.CheckedChanged+=delegate{Hint();};
        FormClosing+=(s,e)=>{
            if(!busy)return;
            e.Cancel=true;
            if(waiting!=null){closeAfterWait=true;waiting.Cancel();}
        };
        Pick(2);
        using(var g=CreateGraphics()){
            var scale=g.DpiX/96f;
            if(scale!=1)Scale(new SizeF(scale,scale));
        }
        Shown+=delegate{path.Text=Discover.Find()??"";Hint();apply.Focus();};
    }
    string ActionTitle(){return selected==0?"恢复原版":"应用"+Skin.Titles[selected]+"模式";}
    void Hint(){
        if(busy)return;
        apply.Enabled=true;
        apply.Text=ActionTitle();
        progress.Visible=false;
        status.ForeColor=Color.FromArgb(84,91,98);
        status.Text=string.IsNullOrWhiteSpace(path.Text)?"请选择原版内网通的安装目录。":
            "首次换肤会自动备份原版界面。若内网通仍在运行，点击后会等待你从托盘退出。";
    }
    void Pick(int mode){
        if(busy||selected==mode)return;
        selected=mode;
        links.Visible=mode!=0;
        restoring.Visible=mode==0;
        foreach(var c in options){c.Chosen=mode==c.Mode;c.Invalidate();}
        Hint();
    }
    async Task WaitForExit(Skin skin){
        if(!await Task.Run(()=>skin.ClientRunning()))return;
        // Wait before acquiring the deployment mutex. Apply still checks before and during writes.
        int height=status.Height;
        using(var cancel=new System.Threading.CancellationTokenSource()){
            waiting=cancel;
            try{
                apply.Text="等待退出…";
                status.Height=cancelWait.Top-status.Top;
                status.ForeColor=Color.FromArgb(139,80,0);
                status.Text="保存草稿并等传输完成，右键托盘图标选「退出」。\r\n内网通退出后将自动继续，无需再点。";
                cancelWait.Visible=true;
                var elapsed=Stopwatch.StartNew();
                while(true){
                    await Task.Delay(500,cancel.Token);
                    bool running=await Task.Run(()=>skin.ClientRunning());
                    cancel.Token.ThrowIfCancellationRequested();
                    if(elapsed.Elapsed>=TimeSpan.FromMinutes(2))
                        throw new TimeoutException("等待已超时，尚未更改界面。请确认内网通已完全退出后重试。");
                    if(!running)return;
                }
            }finally{
                waiting=null;
                cancelWait.Visible=false;
                status.Height=height;
            }
        }
    }
    static Task SyncLinks(string dir,bool remove){
        // WScript.Shell uses COM. Keep shortcut I/O off the UI thread in its own STA.
        var done=new TaskCompletionSource<bool>();
        var thread=new System.Threading.Thread(()=>{
            try{Shortcuts.Sync(dir,remove);done.SetResult(true);}
            catch(Exception ex){done.SetException(ex);}
        });
        thread.SetApartmentState(System.Threading.ApartmentState.STA);
        thread.IsBackground=true;
        thread.Start();
        return done.Task;
    }
    async Task Install(){
        if(busy||!apply.Enabled)return;
        busy=true;
        string dir=path.Text;
        bool success=false,reporting=false,applied=false;
        try{
            apply.Text="正在检查…";
            links.Enabled=path.Enabled=browse.Enabled=apply.Enabled=false;
            foreach(var c in options)c.Enabled=false;
            progress.Value=0;progress.Style=ProgressBarStyle.Marquee;progress.Visible=true;
            status.ForeColor=Color.FromArgb(84,91,98);
            status.Text="正在检查安装目录和内网通运行状态…";
            var skin=await Task.Run(()=>new Skin(dir));
            await WaitForExit(skin);
            string action=selected==0?"正在恢复":"正在应用";
            apply.Text=action+"…";
            status.ForeColor=Color.FromArgb(84,91,98);
            status.Text="正在核对界面资源，请保持内网通关闭…";
            reporting=true;
            var updates=new Progress<int>(n=>{
                if(!reporting||n>=100)return;
                progress.Style=ProgressBarStyle.Continuous;
                progress.Value=n;
                apply.Text=action+" "+n+"%";
                status.Text="正在更新界面，请保持内网通关闭…";
            });
            await Task.Run(()=>skin.Apply(selected,((IProgress<int>)updates).Report));
            reporting=false;
            applied=true;
            if(selected==0||links.Checked){
                apply.Text="正在收尾…";
                progress.Style=ProgressBarStyle.Marquee;
                status.Text="正在更新桌面和开始菜单快捷方式…";
                await SyncLinks(dir,selected==0);
            }
            success=true;
            progress.Style=ProgressBarStyle.Continuous;progress.Value=100;
            apply.Text=selected==0?"已恢复原版":"已应用"+Skin.Titles[selected]+"模式";
            status.ForeColor=Color.FromArgb(0,105,69);
            status.Text=skin.ColorNotice??("已完成。"+(selected!=0&&links.Checked?"请从快捷方式打开内网通。":"现在可以重新打开内网通。"));
        }catch(OperationCanceledException){
            apply.Text=ActionTitle();
            status.ForeColor=Color.FromArgb(84,91,98);
            status.Text="已取消等待，未更改界面。";
        }catch(Exception e){
            reporting=false;
            apply.Text=applied?"重试快捷方式":"重试"+(selected==0?"恢复":"应用");
            string msg=e is UnauthorizedAccessException&&!applied?"安装目录不可写，请联系电脑管理员。":e.Message;
            status.ForeColor=Color.FromArgb(168,61,27);
            status.Text=applied?"界面已切换，快捷方式未完全更新。"+msg:msg;
        }finally{
            busy=false;
            if(!success)progress.Visible=false;
            links.Enabled=path.Enabled=browse.Enabled=true;
            foreach(var c in options)c.Enabled=true;
            apply.Enabled=!success;
            if(closeAfterWait)BeginInvoke(new Action(Close));
        }
    }
    [STAThread]static void Main(){
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new Window());
    }
}
}