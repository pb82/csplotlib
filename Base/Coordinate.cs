using System;

namespace Visual.Base
{	
	public class Coordinate
	{		
		public double X { get; set; }
		public double Y { get; set; }
		
		public Coordinate(double x, double y)
		{
			this.X = x;
			this.Y = y;
		}

    public override bool Equals(object obj)
    {
      Coordinate c = obj as Coordinate;
      if (c == null) return false;

      if (c.X == this.X && c.Y == this.Y) return true;
      else return false;
    }

    public override int GetHashCode()
    {
      return base.GetHashCode();
    }
	}
	
	public class VRectangle
	{
		public Coordinate TopLeft 	 { get; set; }
		public Coordinate LowerRight { get; set; }
		
		public VRectangle(Coordinate TopLeft, Coordinate LowerRight)
		{
			this.TopLeft = TopLeft; this.LowerRight = LowerRight;
		}
		
		public VRectangle(double x1, double y1, double x2, double y2)
		{
			this.TopLeft = new Coordinate(x1, y1);
			this.LowerRight = new Coordinate(x2, y2);
		}
	}
}
