using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

// Skin sprites are displayed at native size before Windows DPI scaling.
public static class DownloadIcons {
    static bool Rect(double x, double y, double l, double t, double r, double b, double radius) {
        double dx = Math.Max(0, Math.Max(l+radius-x,x-r+radius));
        double dy = Math.Max(0, Math.Max(t+radius-y,y-b+radius));
        return dx*dx + dy*dy <= radius*radius;
    }
    static int Sample(double x, double y, int size) {
        if(size == 16) {
            // Keep the outline inside the existing 16px button glyph.
            bool outside = Rect(x,y,1,4,15,14,1.65) ||
                (Rect(x,y,1,2,9,9,1.65) && x <= 4.55+y);
            bool inside = Rect(x,y,2.65,5.65,13.35,12.35,0.48) ||
                (Rect(x,y,2.65,3.65,9,8,0.45) && x <= 2.15+y);
            return outside && !inside ? 0x37434A : -1;
        }
        // Opaque tab, visible fold and a separate front face.
        x *= 42.0/size;
        y *= 42.0/size;
        bool back = Rect(x,y,3,10.5,39,35.5,3.6) ||
            (Rect(x,y,3,6,24,22,3.6) && x <= 10.75+y);
        if(!back) return -1;
        if(Rect(x,y,3,15,39,35.5,3.6)) return 0x10AE65;
        if(Rect(x,y,5.5,12.75,36.5,27,1.4)) return 0xD2F5DF;
        return 0x087C50;
    }
    public static void Main(string[] args) {
        const int N=16;
        foreach(int size in new[]{42,16}) {
            using(var icon = new Bitmap(size,size,PixelFormat.Format32bppArgb)) {
                for(int row=0;row<size;row++) for(int col=0;col<size;col++) {
                    int r=0,g=0,b=0,n=0;
                    for(int j=0;j<N;j++) for(int i=0;i<N;i++) {
                        int rgb=Sample(col+(i+0.5)/N,row+(j+0.5)/N,size);
                        if(rgb<0) continue;
                        r+=rgb>>16; g+=(rgb>>8)&255; b+=rgb&255; n++;
                    }
                    if(n>0) icon.SetPixel(col,row,Color.FromArgb((n*255+N*N/2)/(N*N),r/n,g/n,b/n));
                }
                icon.Save(Path.Combine(args[0],size==16?"OpenFolder.png":"FolderIcon"+size+".png"),ImageFormat.Png);
            }
        }
    }
}
