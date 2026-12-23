using System;

namespace Reusable.TooltipAnchor
{
 /// <summary>候选锚点方向。</summary>
 public enum Side { Above, Below, Left, Right, UpperRight, LowerRight, UpperLeft, LowerLeft }
 /// <summary>屏幕坐标矩形，以左下和右上界限表示。</summary>
 public readonly struct Box
 {
  /// <summary>矩形左界。</summary>
  public readonly float MinX;
  /// <summary>矩形下界。</summary>
  public readonly float MinY;
  /// <summary>矩形右界。</summary>
  public readonly float MaxX;
  /// <summary>矩形上界。</summary>
  public readonly float MaxY;
  /// <summary>屏幕坐标矩形，以左下和右上界限表示。</summary>
  /// <param name="minX">左界。</param>
  /// <param name="minY">下界。</param>
  /// <param name="maxX">右界。</param>
  /// <param name="maxY">上界。</param>
  public Box(float minX,float minY,float maxX,float maxY)
  {
   if(!Finite(minX)||!Finite(minY)||!Finite(maxX)||!Finite(maxY)||maxX<minX||maxY<minY) throw new ArgumentException("Invalid box");
   MinX=minX;MinY=minY;MaxX=maxX;MaxY=maxY;
  }
  internal static bool Finite(float v)=>!float.IsNaN(v)&&!float.IsInfinity(v);
 }
 /// <summary>定位结果：中心坐标、候选方向和可容纳标记。</summary>
 public readonly struct Placement
 {
  /// <summary>X 分量或中心坐标。</summary>
  public readonly float X;
  /// <summary>Y 分量或中心坐标。</summary>
  public readonly float Y;
  /// <summary>候选锚点方向。</summary>
  public readonly Side Side;
  /// <summary>是否可以容纳提示框。</summary>
  public readonly bool Fits;
  /// <summary>定位结果：中心坐标、候选方向和可容纳标记。</summary>
  /// <param name="x">中心 X。</param>
  /// <param name="y">中心 Y。</param>
  /// <param name="side">选中方向。</param>
  /// <param name="fits">是否可容纳。</param>
  public Placement(float x,float y,Side side,bool fits){X=x;Y=y;Side=side;Fits=fits;}
 }
 /// <summary>纯数学八向定位和边界夹紧。</summary>
 public static class TooltipPlacement
 {
  private static readonly Side[] Sides={Side.Above,Side.Below,Side.Left,Side.Right,Side.UpperRight,Side.LowerRight,Side.UpperLeft,Side.LowerLeft};
  /// <summary>优先尝试首选方向，寻找完全可放入的位置或最小溢出后夹紧。</summary>
  /// <param name="target">目标矩形。</param>
  /// <param name="bounds">可用屏幕矩形。</param>
  /// <param name="width">提示框宽度。</param>
  /// <param name="height">提示框高度。</param>
  /// <param name="preferred">优先方向。</param>
  /// <param name="gap">与目标的距离，屏幕像素。</param>
  /// <param name="padding">屏幕边缘留白。</param>
  /// <param name="offsetX">屏幕 X 偏移。</param>
  /// <param name="offsetY">屏幕 Y 偏移。</param>
  /// <returns>含中心位置、方向、是否可容纳的 Placement。</returns>
  public static Placement Solve(Box target,Box bounds,float width,float height,Side preferred,float gap=8,float padding=4,float offsetX=0,float offsetY=0)
  {
   if(!Box.Finite(width)||!Box.Finite(height)||!Box.Finite(gap)||!Box.Finite(padding)||!Box.Finite(offsetX)||!Box.Finite(offsetY)||width<0||height<0||gap<0||padding<0||!Enum.IsDefined(typeof(Side),preferred)) throw new ArgumentException("Invalid size or preference.");
   float lx=Math.Min(bounds.MinX+padding,(bounds.MinX+bounds.MaxX)/2),rx=Math.Max(bounds.MaxX-padding,(bounds.MinX+bounds.MaxX)/2);
   float by=Math.Min(bounds.MinY+padding,(bounds.MinY+bounds.MaxY)/2),ty=Math.Max(bounds.MaxY-padding,(bounds.MinY+bounds.MaxY)/2);
   float w=width/2,h=height/2,bestScore=float.NegativeInfinity,bx=0, yy=0; Side chosen=preferred;
   for(int i=-1;i<Sides.Length;i++)
   {
    Side side=i<0?preferred:Sides[i]; if(i>=0&&side==preferred)continue;
    float x=(target.MinX+target.MaxX)/2,y=(target.MinY+target.MaxY)/2;
    if(side==Side.Left||side==Side.UpperLeft||side==Side.LowerLeft)x=target.MinX-gap-w;
    if(side==Side.Right||side==Side.UpperRight||side==Side.LowerRight)x=target.MaxX+gap+w;
    if(side==Side.Above||side==Side.UpperLeft||side==Side.UpperRight)y=target.MaxY+gap+h;
    if(side==Side.Below||side==Side.LowerLeft||side==Side.LowerRight)y=target.MinY-gap-h;
    x+=offsetX;y+=offsetY;
    if(x-w>=lx&&x+w<=rx&&y-h>=by&&y+h<=ty)return new Placement(x,y,side,true);
    float score=-(Math.Max(lx-(x-w),0)+Math.Max((x+w)-rx,0)+Math.Max(by-(y-h),0)+Math.Max((y+h)-ty,0));
    if(score>bestScore){bestScore=score;bx=x;yy=y;chosen=side;}
   }
   // If a panel is larger than the viewport, center along that axis; no inverted clamp.
   bx=ClampCenter(bx,lx,rx,w); yy=ClampCenter(yy,by,ty,h);
   return new Placement(bx,yy,chosen,width<=rx-lx&&height<=ty-by);
  }
  private static float ClampCenter(float v,float lo,float hi,float half)=>lo+half>hi-half?(lo+hi)/2:Math.Max(lo+half,Math.Min(hi-half,v));
 }
}
