using UnityEngine;

namespace Reusable.TooltipAnchor
{
 /// <summary>屏幕空间 Canvas 的提示框定位器；不负责显示内容。</summary>
 [DisallowMultipleComponent]
 public sealed class SmartTooltipAnchor : MonoBehaviour
 {
  [SerializeField] private Canvas canvas;
  [SerializeField] private RectTransform panel;
  [SerializeField] private Side preferred=Side.Above;
  [SerializeField,Min(0)] private float gap=8;
  [SerializeField,Min(0)] private float padding=4;
  [SerializeField] private Vector2 pixelOffset;
  private readonly Vector3[] corners=new Vector3[4];
  private RectTransform target;
  /// <summary>设定当前锚点并立即尝试刷新；之后在 LateUpdate 跟随。</summary>
  /// <param name="anchor">同一根 Canvas 下的目标 RectTransform。</param>
  public void Follow(RectTransform anchor){target=anchor;Refresh();}
  /// <summary>清除当前锚点；不隐藏提示框。</summary>
  public void StopFollowing(){target=null;}
  private void LateUpdate(){if(target!=null)Refresh();}
  /// <summary>立即定位，适用于内容或布局改变后。</summary>
  /// <returns>成功且提示框尺寸可容纳时 true；否则 false。</returns>
  public bool Refresh()
  {
   if(target==null||canvas==null||panel==null||!panel.gameObject.activeInHierarchy||canvas.renderMode==RenderMode.WorldSpace)return false;
   // Both target and tooltip must belong to the configured Screen Space canvas.
   var parent=panel.parent as RectTransform;
   if(parent==null||target.GetComponentInParent<Canvas>()?.rootCanvas!=canvas.rootCanvas||panel.GetComponentInParent<Canvas>()?.rootCanvas!=canvas.rootCanvas)return false;
   var camera=canvas.renderMode==RenderMode.ScreenSpaceOverlay?null:canvas.worldCamera;
   if(canvas.renderMode==RenderMode.ScreenSpaceCamera&&camera==null)return false;
   var anchor=ScreenBounds(target,camera); var tooltip=ScreenBounds(panel,camera);
   var r=canvas.pixelRect;
   var result=TooltipPlacement.Solve(anchor,new Box(r.xMin,r.yMin,r.xMax,r.yMax),tooltip.MaxX-tooltip.MinX,tooltip.MaxY-tooltip.MinY,preferred,gap,padding,pixelOffset.x,pixelOffset.y);
   var center=new Vector2((tooltip.MinX+tooltip.MaxX)/2,(tooltip.MinY+tooltip.MaxY)/2);
   if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(parent,center,camera,out var current)||
      !RectTransformUtility.ScreenPointToLocalPointInRectangle(parent,new Vector2(result.X,result.Y),camera,out var desired))return false;
   panel.anchoredPosition+=desired-current;
   return result.Fits;
  }
  private Box ScreenBounds(RectTransform r,Camera camera)
  {
   r.GetWorldCorners(corners); var lo=new Vector2(float.PositiveInfinity,float.PositiveInfinity); var hi=new Vector2(float.NegativeInfinity,float.NegativeInfinity);
   for(int i=0;i<4;i++){var v=RectTransformUtility.WorldToScreenPoint(camera,corners[i]);lo=Vector2.Min(lo,v);hi=Vector2.Max(hi,v);}
   return new Box(lo.x,lo.y,hi.x,hi.y);
  }
 }
}
