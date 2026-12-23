using System;
using System.Drawing;
using System.Drawing.Imaging;
public static class DefaultGroupTile {
    public static void Main(string[] args) {
        // QGroupHeadView paints the white glyph separately. At 150% scaling the
        // full-bleed 48-unit tile fills the same 57px slot as UserHeadView.
        const double side=48, radius=4.6, cx=24, cy=24, inner=side/2-radius;
        const int N=16;
        using(var bitmap = new Bitmap(48,48,PixelFormat.Format32bppArgb)) {
            for(int y=0;y<48;y++) for(int x=0;x<48;x++) {
                int inside=0;
                for(int j=0;j<N;j++) for(int i=0;i<N;i++) {
                    double dx=Math.Max(Math.Abs(x+(i+0.5)/N-cx)-inner,0);
                    double dy=Math.Max(Math.Abs(y+(j+0.5)/N-cy)-inner,0);
                    if(dx*dx+dy*dy<=radius*radius) inside++;
                }
                int a=(inside*255+N*N/2)/(N*N);
                bitmap.SetPixel(x,y,Color.FromArgb(a,42,155,117));
            }
            bitmap.Save(args[0], ImageFormat.Png);
        }
    }
}