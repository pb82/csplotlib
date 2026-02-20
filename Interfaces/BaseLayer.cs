using System;
using Visual.Base;
using Visual.Interfaces;

namespace Visual.Interfaces
{	
	public abstract class BaseLayer : ILayer
	{
		// Until now each layer is meant to have a coordinate system
		// maybe in the future there will be chart types that do not
		// require a coordinate system. 
		private CoordinateSystem cS;
		
		// Common layer properties
		public IDrawSurface Surface { get; set; }	
		public double MouseX { get; set; }
		public double MouseY { get; set; }
    public bool MouseButtonPressed { get; set; }
				
		// Constructor can be overridden if necessary
		public virtual void SetCoordinateSystem(CoordinateSystem c)
		{
			this.CoordinateSystem = c;
		}

    public virtual void ExternDrawCoordinateSystem() { }

		// Virtual methods that should be overridden in the layer
		// implementation
		public virtual void MouseWheel(VDirection direction) { }
		public virtual void ExportLegend() { }				
		public virtual void MouseClick() { }		
		public virtual void MouseMove() { }
    public virtual void MouseDown() { }
    public virtual void MouseUp() { }
    public virtual void Clip() { }
		public virtual void Draw() { }

    public virtual void DrawForegroundObjects() { }

		// Coordinate Transformation methods
		// ---------------------------------
		
		// Transforms the given x pixel coordinate to a pixel coordinate
		// in respect to the given left and right margins
		private double TransformToXMargin(double x)
		{
			double marginPercentage = 1 - ((1 / Surface.PixelWidth) * (Surface.LeftMargin + Surface.RightMargin));
			return (x * marginPercentage) + Surface.LeftMargin;
		}
		
		// Transforms the given y pixel coordinate to a pixel coordinate
		// in respect to the given top and bottom margins
		private double TransformToYMargin(double y)
		{
			double marginPercentage = 1 - ((1 / Surface.PixelHeight) * (Surface.TopMargin + Surface.BottomMargin));
			return (y * marginPercentage) + Surface.TopMargin;
		}
		
		// sX (screenX) converts a given X point of the coordinate system to
		// a pixel coordinate for drawing
		protected double sX(Coordinate c)
		{
			// Min and Max coordinates might be greater/smaller 
			// than zero and in that case the X axis should not			
			// be drawn outside the coordinate system.
			if(CoordinateSystem.MinX > 0 && c.X == 0) c.X = CoordinateSystem.MinX;
			if(CoordinateSystem.MaxX < 0 && c.X == 0) c.X = CoordinateSystem.MaxX;			
			
			// rel represents Pixels per Coordinate System step
			double rel = Surface.PixelWidth / (CoordinateSystem.Width);			
			
			// res represents the pixel coordinate corresponding to the whole
			// width of the surface
			double res = (rel * (c.X + (-1) * (CoordinateSystem.MinX)));										

			// Incorporate the side margins to the pixel coordinate
			return TransformToXMargin(res);					
		}
		
		// sY (screenY) converts a given Y point of the coordinate system to
		// a pixel coordinate for drawing
		protected double sY(Coordinate c)
		{
			// Min and Max coordinates might be greater/smaller 
			// than zero and in that case the Y axis should not 
			// be drawn outside the coordinate system.
			if(CoordinateSystem.MinY > 0 && c.Y == 0) c.Y = CoordinateSystem.MinY;			
			if(CoordinateSystem.MaxY < 0 && c.Y == 0) c.Y = CoordinateSystem.MaxY;
			
			// rel represents Pixels per Coordinate System step
			double rel = Surface.PixelHeight / (CoordinateSystem.Height);
			
			// res represents the pixel coordinate corresponding to the whole
			// width of the surface
			double res = (rel * ((CoordinateSystem.Height - (c.Y + (-1) * (CoordinateSystem.MinY)))));				
			
			// Incorporate the top and bottom margins to the pixel coordinate
			return TransformToYMargin(res);			
		}	
		
		// Converts a given pixel x value into a coordinate system value
		protected double uX(double x)
		{
			double rel = (Surface.PixelWidth - (Surface.LeftMargin + Surface.RightMargin)) / CoordinateSystem.Width;
			return ((x - Surface.LeftMargin) / rel) + CoordinateSystem.MinX;
		}
		
		// Converts a given pixel y value into a coordinate system value
		protected double uY(double y)
		{
			double rel = (Surface.PixelHeight - (Surface.TopMargin + Surface.BottomMargin)) / CoordinateSystem.Height;
			return (((Surface.PixelHeight - y) - Surface.TopMargin) / rel) + CoordinateSystem.MinY;
		}
		
		// Converts a given pixel coordinate into a coordinate system coord.
		protected Coordinate uT(double x, double y)
		{
			return new Coordinate(uX(x), uY(y));
		}
		
		// Converts a given pixel coordinate into a coordinate system coord.
		protected Coordinate uT(Coordinate c)
		{
			return new Coordinate(uX(c.X), uY(c.Y));
		}
						
		// Converts a given coordinate system coordinate into a pixel coord.
		protected Coordinate sT(Coordinate c)
		{			
			return new Coordinate(sX(c), sY(c));
		}
		
		// Converts a given coordinate system coordinate into a pixel coord
		protected Coordinate sT(double cX, double cY)
		{
			return sT(new Coordinate(cX, cY));
		}
		
		// Converts coordinate system x value to pixel x value
		protected double sX(double x)
		{
			return sX(new Coordinate(x, 0));
		}
		
		// Converts coordinate system y value to pixel y value
		protected double sY(double y)
		{
			return sY(new Coordinate(0, y));
		}
		
		// Coordinate transform methods for user access
		// --------------------------------------------
		
		// Turns unit coordinate to pixel
		public Coordinate UnitToScreen(Coordinate c)
		{
			return sT(c);
		}
		
		// Turns pixel coordinate to unit
		public Coordinate ScreenToUnit(Coordinate c)
		{
			return uT(c);
		}
							
		// Returns the coordinate system of this layer
		public CoordinateSystem CoordinateSystem 
		{ 
			get 
			{ 
				if(cS == null) throw new Exception("No coordinate system.");
				return cS;
			}
				  
			set
			{
				this.cS = value;
			}
		}

		// Returns the coordinate systems origin
		public Coordinate Origin
		{
			get { return sT(new Coordinate(0, 0)); }
		}
		
		// Surface invalidation causes the chart to be redrawn
		public virtual void Invalidate() { Surface.Redraw(); }
	}
}
