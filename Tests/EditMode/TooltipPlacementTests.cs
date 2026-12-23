using NUnit.Framework;
namespace Reusable.TooltipAnchor.Tests
{
 public class TooltipPlacementTests
 {
 [Test] public void TopFlips(){var p=TooltipPlacement.Solve(new Box(40,90,60,100),new Box(0,0,100,100),20,20,Side.Above,2,0);Assert.AreEqual(Side.Below,p.Side);}
 [Test] public void OversizeSafe(){var p=TooltipPlacement.Solve(new Box(5,5,6,6),new Box(0,0,100,100),120,20,Side.Above,2,0);Assert.IsFalse(p.Fits);Assert.AreEqual(50,p.X);}
 }
}
