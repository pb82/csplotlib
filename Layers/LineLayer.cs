using System;
using Visual.Base;
using Visual.Interfaces;
using System.Collections.Generic;

namespace Visual.Layers
{				
	public enum UserMarkStyle
	{
		Dot,
		Line,
		Both
	}
						
	public class LineLayer : BaseLayer
	{		
		// Line Layer Settings
		public double 	  IndicatorSize 	       { get; set; }
		public double 	  SnapTolerance			     { get; set; }
		public bool   	  RoundLabels			       { get; set; }
		public bool		  EnableCursor			   { get; set; }
		public bool		  HorizontalLines		   { get; set; }
		public bool		  StrictlyRaster		   { get; set; }
		public bool		  VerticalLines		   	   { get; set; }
		public VLineStyle VerticalLineStyle 	   { get; set; }		
		public VLineStyle HorizontalLineStyle 	   { get; set; }
		public VLabelMode LabelMode				   { get; set; }
		public UserMarkStyle MarkStyle			   { get; set; }
		
		// Label override. Must be indexable
		public IList<string> OverrideLabelsX 	   { get; set; }
		public IList<string> OverrideLabelsY 	   { get; set; }
		
		// Line dictionary
		public IDictionary<string, Line> Lines     { get; set; }
		
		// Mark List
		private	IDictionary<double, VColor> XMarks { get; set; }
		private IDictionary<double, VColor> YMarks { get; set; }
			
		// The current point nearest to mouse position
		public Coordinate Cursor				   { get; set; }
		private Coordinate SnapPoint			   { get; set; }
		
		// The currently selected point is accesible from outside
		public Coordinate SelectedPoint		   { get; set; }
		
		public LineLayer() 
			: base()
		{
			// Standard values for all settings
			IndicatorSize = 5;				
			SnapTolerance = 10;
			VerticalLines = false;
			StrictlyRaster = false;
			HorizontalLines = false;
			LabelMode = VLabelMode.ByStep;			
			MarkStyle = UserMarkStyle.Line;
			VerticalLineStyle = VLineStyle.Dotted;
			HorizontalLineStyle = VLineStyle.Dotted;
			
			// Base ressource initialization
			InitLineTable();
			InitMarkLists();
			InitLabelOverrideList();
		}
		
		// Create the list of chart lines
		private void InitLineTable()
		{
			this.Lines = new Dictionary<string, Line>();
		}
		
		// Init the label override list
		private void InitLabelOverrideList()
		{
			this.OverrideLabelsX = new List<string>();
			this.OverrideLabelsY = new List<string>();			
		}
		
		// Init Mark lists
		private void InitMarkLists()
		{
			this.XMarks = new Dictionary<double, VColor>();
			this.YMarks = new Dictionary<double, VColor>();
		}
				
		// Entry point for all drawing operations
		public override void Draw()
		{
			Engine.BeginDraw();
			try 
			{
				Surface.Engine.SetColor(VColor.Blue());
				DrawCoordinateSystem();							
				DrawXIndicators();
				DrawYIndicators();
				SetClipRegion();				
				ConnectPoints();								
				DrawUserMarks();
				
				// Interactive Mode
				DrawCursor();
				SelectPoint();				
			}
			finally 
			{
				Engine.EndDraw();
			}
		}
		
		// Draws the lines of the coordinate system
		private void DrawCoordinateSystem()
		{
			Engine.MoveTo(sX(LeftMost.X), sY(LeftMost.Y));
			Engine.LineTo(sX(RightMost.X), sY(RightMost.Y));
			Engine.MoveTo(sT(TopMost));
			Engine.LineTo(sT(BottomMost));
		}
				
		// Set the clip region to prevent out-of-system drawing
		private void SetClipRegion()
		{
			Engine.CreateClipRegion(sX(CoordinateSystem.MinX),
			                        sY(CoordinateSystem.MinY),
			                        (sX(CoordinateSystem.MaxX) - sX(CoordinateSystem.MinX)),
			                        (sY(CoordinateSystem.MaxY) - sY(CoordinateSystem.MinY)));

		}
		
		// Draws the indicators on the x axis, depending of the indicator
		// size and the given label step.
		private void DrawXIndicators()
		{
			Engine.SetLineWidth(1);
			try 
			{
				double step = GetLabelStep(true);
				
				for(double x = CoordinateSystem.MinX; 
			    	x <= CoordinateSystem.MaxX; 
			    	x += step)
				{
					// Don't draw the zero indicator.
					if(x == 0) { continue;}
					
					// Indicator
					if(!VerticalLines) 
					{
						Engine.MoveTo(sX(x), sY(0));
						Engine.LineTo(sX(x), sY(0) + IndicatorSize);										
					}
					else
					{
						DrawVerticalLine(x);
					}
						
					// Label					
					double lX = 0.0;
					double offset = 0.0;
					
					// Shift the labels in case of vertical lines
					// to prevent lines drawn through labels
					if(VerticalLines &&
					   CoordinateSystem.MinY < 0) 
						offset = 18.0;
					
					if(RoundLabels) lX = Math.Round(x, 2);
					else			lX = x;
					
					if(lX == 0) continue;
					
					Engine.MoveTo(sX(x) 
					              - (lX.ToString().Length * 3)
					              + offset, 
			 					    sY(0) 
					              + (IndicatorSize + 15));	
					
					Engine.RenderText(lX.ToString());		
				}
			}
			finally
			{
				Engine.SetLineWidth(2);
			}
		}
								
		// Draws the indicators on the y axis, depending of the indicator
		// size and the given label step.
		private void DrawYIndicators()
		{
			Engine.SetLineWidth(1);
			try
			{
				double step = GetLabelStep(false);
				
				for(double y = CoordinateSystem.MinY; 
			    	y <= CoordinateSystem.MaxY; 
			    	y += step)
				{
					// Don't draw the zero indicator.
					if(y == 0) { continue;}
					
					// Indicator
					if(!HorizontalLines)
					{
						Engine.MoveTo(sX(0), sY(y));
						Engine.LineTo(sX(0) - IndicatorSize, sY(y));								
					}
					else
					{
						DrawHorizontalLine(y);
					}
					
					// Label					
					double lY = 0.0;
					double offset = 0.0;
					
					// Shift the labels in case of horizontal lines to
					// prevent lines drawn through labels
					if(HorizontalLines &&
					   CoordinateSystem.MinX < 0) 
						offset = 10.0;

					if(RoundLabels) lY = Math.Round(y, 2);
					else			lY = y;
					
					if(lY == 0) continue;
					
					Engine.MoveTo(sX(0)
					              - (IndicatorSize + 10) 
					              - (lY.ToString().Length * 5), 
							      sY(y) 
					              + 2
					              + offset);

					Engine.RenderText(lY.ToString());		
				}
			}
			finally
			{
				Engine.SetLineWidth(2);
			}
		}
		
		// Draws a vertical line according to some settings
		private void DrawVerticalLine(double x)
		{
			Engine.EnableAntialias(false);
			Engine.SetDash(VerticalLineStyle);
						
			Engine.MoveTo(sX(x), sY(CoordinateSystem.MinY));
			Engine.LineTo(sX(x), sY(CoordinateSystem.MaxY));										
			Engine.EnableAntialias(true);
			Engine.SetDash(VLineStyle.Solid);
		}
		
		// Draws a horizontal line according to some settings
		private void DrawHorizontalLine(double y)
		{
			Engine.EnableAntialias(false);
			Engine.SetDash(HorizontalLineStyle);
						
			Engine.MoveTo(sX(CoordinateSystem.MinX), sY(y));
			Engine.LineTo(sX(CoordinateSystem.MaxX), sY(y));								
			Engine.EnableAntialias(true);
			Engine.SetDash(VLineStyle.Solid);
		}
		
		// Returns the step size for labels. Depends on the setting 'LabelMode'
		// ByNumber: Always the specified number of labels is displayed
		// ByStep:   The number of labels depends on the coordinate range
		private double GetLabelStep(bool x)
		{
			if(LabelMode == VLabelMode.ByNumber) 
			{
				if(x) return (CoordinateSystem.Width / CoordinateSystem.LabelNumberX);
				else  return (CoordinateSystem.Height / CoordinateSystem.LabelNumberY);
			}
			else
			{
				if(x) return CoordinateSystem.LabelStepX;
				else  return CoordinateSystem.LabelStepY;
			}
		}
		
		// Draws the user defined X and Y Axis Marks
		private void DrawUserMarks()
		{
			Engine.SetDash(VLineStyle.Dash);
			Engine.SetLineWidth(1);
			try 
			{
				// X Axis Marks
				foreach(double x in XMarks.Keys)
				{
					if(MarkStyle == UserMarkStyle.Line ||
					   MarkStyle == UserMarkStyle.Both)
						DrawColoredXLine(x);
					
					if(MarkStyle == UserMarkStyle.Dot ||
					   MarkStyle == UserMarkStyle.Both) 
						DrawColoredXDot(x);
				}
				
				// Y Axis Marks
				foreach(double y in YMarks.Keys)
				{
					if(MarkStyle == UserMarkStyle.Line ||
					   MarkStyle == UserMarkStyle.Both)
						DrawColoredYLine(y);
					
					if(MarkStyle == UserMarkStyle.Dot ||
					   MarkStyle == UserMarkStyle.Both)
						DrawColoredYDot(y);
				}	
			}
			finally
			{				
				Engine.SetDash(VLineStyle.Solid);
				Engine.SetLineWidth(2);
				Engine.SetColor(VColor.Blue());
			}
		}
		
		// Draws a line parallel to the x axis
		private void DrawColoredXLine(double x)
		{
			Engine.SetColor(XMarks[x]);
			Engine.MoveTo(sT(new Coordinate(x, CoordinateSystem.MinY)));
			Engine.LineTo(sT(new Coordinate(x, CoordinateSystem.MaxY)));					
		}
		
		// Draws a line parallel to the y axis
		private void DrawColoredYLine(double y)
		{
			Engine.SetColor(YMarks[y]);
			Engine.MoveTo(sT(new Coordinate(CoordinateSystem.MinX, y)));
			Engine.LineTo(sT(new Coordinate(CoordinateSystem.MaxX, y)));					
		}
		
		// Draws a dot on the x axis at the given position
		private void DrawColoredXDot(double x)
		{
			Engine.SetColor(XMarks[x]);
			Engine.Circle(sT(new Coordinate(x, 0)), 5);
		}
		
		// Draws a dot on the y axis at the given position
		private void DrawColoredYDot(double y)
		{
			Engine.SetColor(YMarks[y]);
			Engine.Circle(sT(new Coordinate(0, y)), 5);
		}
				
		// Draws a line from the selected x point to the axis
		private void InternalSetXPointMark(Coordinate point, VLineStyle style)
		{
			Engine.EnableAntialias(false);
			Engine.SetLineWidth(1);
			Engine.SetDash(style);
			try 
			{
				Engine.MoveTo(sT(point));			
				Engine.LineTo(sX(point.X), sY(0));
				Engine.MoveTo(sT(point));
			}
			finally
			{
				Engine.SetDash(VLineStyle.Solid);
				Engine.EnableAntialias(true);
				Engine.SetLineWidth(2);				
			}
		}
		
		// Draws a line from the selected y point to the axis
		private void InternalSetYPointMark(Coordinate point, VLineStyle style)
		{
			Engine.EnableAntialias(false);			
			Engine.SetLineWidth(1);
			Engine.SetDash(style);
			try 
			{
				Engine.MoveTo(sT(point));			
				Engine.LineTo(sX(0), sY(point.Y));
				Engine.MoveTo(sT(point));
			}
			finally
			{
				Engine.SetDash(VLineStyle.Solid);
				Engine.EnableAntialias(true);
				Engine.SetLineWidth(2);
			}
		}
		
		// Draws a point with the given radius at the specified position
		private void DrawPointMarking(Coordinate point, double radius)
		{						
			Engine.Circle(sT(point), radius);
			Engine.MoveTo(sT(point));
		}
				
		// Draws the cursor lines to the point where the user clicked
		private void DrawCursor()
		{
			if(!EnableCursor) return;
			if(Cursor == null) return;
			
			Engine.SetDash(VLineStyle.Dash);
			Engine.SetColor(VColor.Blue());
			
			try
			{
				Engine.MoveTo(sT(Cursor));
				Engine.LineTo(sX(0), sY(Cursor.Y));				
				
				Engine.MoveTo(sT(Cursor));
				Engine.LineTo(sX(Cursor.X), sY(0));								
			}
			finally
			{
				Engine.SetDash(VLineStyle.Solid);
			}
		}
		
		// Connects the points in the coordinate system with lines
		private void ConnectPoints()
		{			
			foreach(Line line in Lines.Values) 
			{
				// Check visibility
				if(!line.Visible) continue;
				
				// Nothing to do...
				if(line.Points.Count == 0) continue;
				
				// Prepare reference point
				Coordinate lastPoint = new 
					Coordinate(CoordinateSystem.MinX, CoordinateSystem.MaxX);
								
				// Counts the number of points that have been drawn on
				// the screen. Points are counted for each line.
				int pointCount = 0;
																
				// Set the line drawing color and line width
				if(line.LineColor == null) Engine.SetColor(VColor.Blue());
				else Engine.SetColor(line.LineColor);
					 Engine.SetLineWidth(line.LineWidth);
				
				// Set the line style drawing mode
				Engine.SetDash(line.LineStyle);
				
				// Move the cursor to the first point in the list
				Engine.MoveTo(sT(line.FirstPoint));
				
				// Clear the visible point list of the line
				line.RelevantPoints.Clear();
				
				// Draw a line to the next point				
				foreach(Coordinate point in line.Points.Values)
				{					
					// Optimization
					// ------------
					
					// Ignore the points that are outside the coordinate system
					if(PLocationX(point) == VPointLocation.Smaller) continue;
					if(PLocationX(point) == VPointLocation.Greater 		   && 
					   PLocationX(lastPoint) == VPointLocation.Greater)
							break;
					
					// Increase point count
					pointCount++;

					// Check if point is filtered out by high performance
					// settings
					if((line.DataDensity != 0) 			  && 
					   (pointCount%line.DataDensity != 0) &&
					    pointCount != 1)
						continue;
					
					// Check events for this line before drawing the point
					if(line.EnableEvents)
					{
						DrawPointEventArgs args = 
							new DrawPointEventArgs(point, line, Surface, this);
						
						args.PointNumber = pointCount;
						
						// BeforeDrawPoint event
						line.FireBeforeDrawPointEvent(args);
						
						// Did the user cancel the drawing?
						if(args.Cancel) continue;
					}
					
					// User might have turned off showing lines
					if(line.ShowLines) 
					{
						Engine.LineTo(sT(point));
						Engine.MoveTo(sT(point));
					}
					
					// Check the line options and work them
					if(line.DrawXMarks) 	InternalSetXPointMark(point, line.XMarkStyle);
					if(line.DrawYMarks) 	InternalSetYPointMark(point, line.YMarkStyle);
					if(line.DrawPointMark)	DrawPointMarking(point, 
					                                        line.MarkRadius);
					
					line.RelevantPoints.Add(point);
					lastPoint = point;
				}
			}		
			
			// Reset the drawing mode to standard
			Engine.SetLineWidth(2);
			Engine.SetDash(VLineStyle.Solid);
		}
				
		// Checks the point location against the coordinate
		// system by x direction		
		private VPointLocation PLocationX(Coordinate point)
		{
			if(point.X < CoordinateSystem.MinX) return VPointLocation.Smaller;
			if(point.X > CoordinateSystem.MaxX) return VPointLocation.Greater;
			return VPointLocation.Inside;
		}
		
		// Checks the point location against the coordinate
		// system by y direction		
		private VPointLocation PLocationY(Coordinate point)
		{
			if(point.Y < CoordinateSystem.MinY) return VPointLocation.Smaller;
			if(point.Y > CoordinateSystem.MaxY) return VPointLocation.Greater;
			return VPointLocation.Inside;
		}
		
		// Sets up the chart legend. The legend is drawn by the surface 
		// itself for better multi legend handling
		public override void ExportLegend()
		{
			foreach(Line l in Lines.Values)
			{
				Surface.Legend.AddItem(
				                       new LegendItem(
				                                       VLegendPosition.Top, 
				                                       l.LineDescription, 
				                                       l.LineColor));
			}
		}
				
		// Add a line to the list		
		public void AddLine(Line line)
		{
			if(!(Lines.ContainsKey(line.LineKey)))
			{
				Lines.Add(line.LineKey, line);
			} 
		}
		
		// Remove a line from the list
		public void RemoveLine(Line line)
		{
			if(Lines.ContainsKey(line.LineKey))
			{
				Lines.Remove(line.LineKey);
			}
		}
		
		// Public methods that allow the user to set marks on the x and y axis
		// -------------------------------------------------------------------
		
		// Insert a mark on the x axis
		public void InsertXMark(double position, VColor color)
		{
			if(!XMarks.ContainsKey(position)) XMarks.Add(position, color);
		}
		
		// Insert a mark on the y axis
		public void InsertYMark(double position, VColor color)
		{
			if(!YMarks.ContainsKey(position)) YMarks.Add(position, color);
		}
		
		// Remove an x axis mark
		public void RemoveXMark(double position)
		{
			if(XMarks.ContainsKey(position)) XMarks.Remove(position);
		}
		
		// Remove an y axis mark
		public void RemoveYMark(double position)
		{
			if(YMarks.ContainsKey(position)) YMarks.Remove(position);
		}
		
		// Standard coordinates
		// --------------------
		
		// Returns the leftmost coordinate in the coordinate system
		private Coordinate LeftMost
		{
			get { return new Coordinate(CoordinateSystem.MinX, 0); }
		}
		
		// Returns the rightmost coordinate in the coordinate system
		private Coordinate RightMost
		{
			get { return new Coordinate(CoordinateSystem.MaxX, 0); }
		}
		
		// Returns the topmost coordinate in the coordinate system
		private Coordinate TopMost
		{
			get { return new Coordinate(0, CoordinateSystem.MinY); }
		}
		
		// Returns the bottommost coordinate in the coordinate system
		private Coordinate BottomMost
		{
			get { return new Coordinate(0, CoordinateSystem.MaxY); }
		}
		
		// Coordinate raster methods
		// -------------------------
		
		// Raster methods that allow the user to use the cursor in a
		// definable raster
		
		// Returns nearest raster coordinate for a given coordinate system
		// coordinate
		private Coordinate Raster(Coordinate point)
		{
			return new Coordinate(RasterX(point.X), RasterY(point.Y));
		}
		
		// Return nearest raster position for x
		private double RasterX(double x)
		{
			double step = CoordinateSystem.RasterStepX;
			double rest = x%step;
			double res = x - rest;
			
			if(rest < (step / 2)) res = (x - rest);
			if(rest >= (step / 2)) res = (x - rest) + step;						
			
			return res;
		}
		
		// Return nearest raster position for y 
		private double RasterY(double y)
		{
			double step = CoordinateSystem.RasterStepY;
			
			double rest = y%step;
			double res = y - rest;
			
			if(rest < (step / 2)) res = (y - rest);
			if(rest >= (step / 2)) res = (y - rest) + step;						
			
			return res;
		}
		
		// Drawing engine
		// --------------
		
		// A shortcut to the drawing engine
		private IDrawEngine Engine
		{
			get { return Surface.Engine; }
		}
		
		// Mouse handling (interactive mode)
		// ---------------------------------
		
		// User mouse click on chart
		public override void MouseClick()
		{
			// Nothing to do...			
			if(!MouseInsideCoordinateSystem())
				return;
			
			try 
			{
				// Snap to point (according to tolerance)
				SnapToCoordinate(new Coordinate(MouseX, MouseY));
				
				// If there is a point in snap range select this one
				if(SnapPoint != null) 
				{
					SelectedPoint = SnapPoint;				
					
					// Clear the cursor when a point is selected
					Cursor = null;
				}
				// If not set the 'Cursor' to this position
				else
				{
					// We use strictly positions that are in raster
					if(StrictlyRaster)
					{
						Cursor = Raster(uT(new Coordinate(MouseX, MouseY )));
					}					
					// We allow any position in the coordinate system
					else
					{						
						Cursor = uT(MouseX, MouseY);
					}
				}
			}
			finally
			{
				this.Surface.Redraw();				
			}
		}
		
		// Checks if the mouse cursor is inside the coordinate system range
		private bool MouseInsideCoordinateSystem()
		{
			Coordinate ct = uT(MouseX, MouseY);
			return (ct.X >= CoordinateSystem.MinX &&
			        ct.X <= CoordinateSystem.MaxX &&
			        ct.Y >= CoordinateSystem.MinY &&
			        ct.Y <= CoordinateSystem.MaxY);
		}
						
		// Selects the currently marked point and draws a
		// rectangle around it
		private void SelectPoint()
		{
			if(SelectedPoint == null) return;
			
			// Draw a blue box around the point
			Engine.SetColor(VColor.Blue());
			
			Coordinate c = new Coordinate(sX(SelectedPoint.X) - 10, 
			                              sY(SelectedPoint.Y) - 10);
			
			Engine.DrawRectangle(c, 20, 20);
		}
		
		// Checks if the mouse cursor is near a point and if yes
		// selects this point
		private void SnapToCoordinate(Coordinate point)
		{
			Coordinate snapPoint = PointInsideSnapRaster(point);
			
			// Clear old snap point
			SnapPoint = null;
			
			if(snapPoint != null)
			{
				try
				{
					SnapPoint = snapPoint;
				}
				finally
				{
					this.Surface.Redraw();
				}
			}
		}
		
		// Returns a point when there is one near enough to the mouse
		// position. Returns null when there is no such point.
		private Coordinate PointInsideSnapRaster(Coordinate position)
		{
			foreach(Line line in Lines.Values)
			{
				if(!line.CanSelect) continue;
				
				foreach(Coordinate c in line.RelevantPoints)
				{
					if(sX(c.X) >= ((position.X) - SnapTolerance) &&
					   sX(c.X) <= ((position.X) + SnapTolerance) &&
					   sY(c.Y) >= ((position.Y) - SnapTolerance) &&
					   sY(c.Y) <= ((position.Y) + SnapTolerance))
						return c;
				}
			}
			return null;
		}
	}
	
	// Custom events
	// -------------
	
	// The event arguments that are passed when the DrawPoint event is fired.
	// The properties allow the user to manipulate the drawing process.
	public class DrawPointEventArgs : EventArgs
	{		
		public Line Line 			{ get; set; }
		public bool Cancel			{ get; set; }
		public int PointNumber		{ get; set; }
		public Coordinate Point 	{ get; set; }
		
		public ILayer Layer 		{ get; set; }
		public IDrawSurface Surface { get; set; }
		
		public DrawPointEventArgs(Coordinate c, Line l, IDrawSurface s, ILayer ly) 
		{			
			this.Line = l; this.Point = c; this.Surface = s; this.Layer = ly;
			this.Cancel = false;
		}
	}
		
	// Delegate for draw point event
	public delegate void DrawPointEventHandler(DrawPointEventArgs args);
}
