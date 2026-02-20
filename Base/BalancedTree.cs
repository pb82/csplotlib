using System;
using Visual.Base;
using Visual.Interfaces;

namespace Visual.Base
{
	public class BalancedTree
	{			
		private Coordinate 	point;
		
		private BalancedTree leftBranch;
		public BalancedTree LeftBranch 
		{ 			
			get 
			{
				if(leftBranch == null) leftBranch = new BalancedTree();
				return leftBranch;
			}
			
			set { this.leftBranch = value; }
		}
		
		private BalancedTree rightBranch;
		public BalancedTree RightBranch 
		{ 			
			get 
			{
				if(rightBranch == null) rightBranch = new BalancedTree();
				return rightBranch;
			}
			
			set { this.leftBranch = value; }
		}
				
		public void Insert(Coordinate p)
		{
			if(point == null) point = p;
			else
			{
				if(p.X < point.X) LeftBranch.Insert(p);
				else RightBranch.Insert(p);
			}
		}
		
		public Coordinate Lookup(Coordinate c, double tolerance)
		{
			if(this.point == null) return null;
			if(PointInsideRaster(c, tolerance)) return this.point;
			else if(c.X < point.X) return LeftBranch.Lookup(c, tolerance);
			else return RightBranch.Lookup(c, tolerance);
		}
				
		private bool PointInsideRaster(Coordinate c, double tolerance)
		{
			if((point.X) >= ((c.X) - tolerance) &&
			   (point.X) <= ((c.X) + tolerance) &&
			   (point.Y) >= ((c.Y) - tolerance) &&
			   (point.Y) <= ((c.Y) + tolerance))
				return true;
			
			return false;
		}

		public void Clear()
		{
			this.point = null;
			LeftBranch.Clear();
		 	RightBranch.Clear();
			this.LeftBranch = null;
			this.RightBranch = null;
		}

	}
}
