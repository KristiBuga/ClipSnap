using System;
using System.Drawing;

public class ClipRegion {
 public double X{get;set;}public double Y{get;set;}public double Width{get;set;}public double Height{get;set;}
 public ClipRegion(){Width=1;Height=1;}
 static double Safe(double n,double fallback){return Double.IsNaN(n)||Double.IsInfinity(n)?fallback:n;}
 public ClipRegion Copy(){double w=Math.Max(.03,Math.Min(1,Safe(Width,1))),h=Math.Max(.03,Math.Min(1,Safe(Height,1)));return new ClipRegion{X=Math.Max(0,Math.Min(1-w,Safe(X,0))),Y=Math.Max(0,Math.Min(1-h,Safe(Y,0))),Width=w,Height=h};}
 public Rectangle Pixels(int w,int h){var c=Copy();int width=Math.Max(2,Math.Min(w/2*2,(int)(c.Width*w)/2*2)),height=Math.Max(2,Math.Min(h/2*2,(int)(c.Height*h)/2*2));return new Rectangle(Math.Max(0,Math.Min(w-width,(int)(c.X*w)/2*2)),Math.Max(0,Math.Min(h-height,(int)(c.Y*h)/2*2)),width,height);}
 public bool Same(ClipRegion other){if(other==null)return false;var a=Copy();var b=other.Copy();return Math.Abs(a.X-b.X)<.00001&&Math.Abs(a.Y-b.Y)<.00001&&Math.Abs(a.Width-b.Width)<.00001&&Math.Abs(a.Height-b.Height)<.00001;}
}
public class SplitLayout {
 public bool Enabled{get;set;}public int TopPercent{get;set;}public ClipRegion Top{get;set;}public ClipRegion Bottom{get;set;}
 public SplitLayout(){TopPercent=40;Top=new ClipRegion{X=.65,Y=0,Width=.35,Height=.45};Bottom=new ClipRegion();}
 public SplitLayout Copy(){return new SplitLayout{Enabled=Enabled,TopPercent=Math.Max(15,Math.Min(85,TopPercent)),Top=(Top??new ClipRegion()).Copy(),Bottom=(Bottom??new ClipRegion()).Copy()};}
 public static bool Same(SplitLayout a,SplitLayout b){bool on=a!=null&&a.Enabled,other=b!=null&&b.Enabled;if(on!=other)return false;if(!on)return true;var x=a.Copy();var y=b.Copy();return x.TopPercent==y.TopPercent&&x.Top.Same(y.Top)&&x.Bottom.Same(y.Bottom);}
 public static int TopHeight(int height,int percent){return Math.Max(2,Math.Min(height-2,height*Math.Max(15,Math.Min(85,percent))/100/2*2));}
 static string Pane(ClipRegion region,int width,int height,int targetWidth,int targetHeight){Rectangle c=region.Pixels(width,height);return "crop="+c.Width+":"+c.Height+":"+c.X+":"+c.Y+",scale="+targetWidth+":"+targetHeight+":force_original_aspect_ratio=increase:force_divisible_by=2,crop="+targetWidth+":"+targetHeight+",setsar=1";}
 public string Filter(int width,int height){var layout=Copy();int[] canvas=VideoExport.Canvas(width,height,1);int top=TopHeight(canvas[1],layout.TopPercent);return "scale=trunc(iw*sar/2)*2:ih,setsar=1,split[face][game];[face]"+Pane(layout.Top,width,height,canvas[0],top)+"[upper];[game]"+Pane(layout.Bottom,width,height,canvas[0],canvas[1]-top)+"[lower];[upper][lower]vstack=inputs=2,setsar=1";}
}
