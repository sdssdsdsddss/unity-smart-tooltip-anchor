using Reusable.TooltipAnchor;
using System;
static void Check(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);}
var bounds=new Box(0,0,100,100);
var c=TooltipPlacement.Solve(new Box(40,40,60,60),bounds,10,10,Side.Above,2,0);
Check(c.Side==Side.Above&&c.X==50&&c.Y==67,"preferred");
c=TooltipPlacement.Solve(new Box(40,90,60,100),bounds,20,20,Side.Above,2,0);
Check(c.Side==Side.Below&&c.Y==78,"flip top");
c=TooltipPlacement.Solve(new Box(95,40,100,60),bounds,20,20,Side.Right,2,0);
Check(c.Side!=Side.Right&&c.X>=10&&c.X<=90,"right edge fallback");
c=TooltipPlacement.Solve(new Box(0,0,100,100),bounds,20,20,Side.Left,1,2);
Check(c.Fits&&c.X>=12&&c.X<=88&&c.Y>=12&&c.Y<=88,"clamp when every side is obstructed");
c=TooltipPlacement.Solve(new Box(5,5,6,6),bounds,120,20,Side.Above,2,0);
Check(!c.Fits&&c.X==50,"oversize center");
c=TooltipPlacement.Solve(new Box(40,40,60,60),bounds,10,10,Side.Above,2,0,5,-5);
Check(c.X==55&&c.Y==62,"offset");
c=TooltipPlacement.Solve(new Box(110,110,120,120),new Box(100,100,200,200),20,20,Side.UpperRight,2,5);
Check(c.X>=115&&c.Y>=115,"nonzero viewport origin");
