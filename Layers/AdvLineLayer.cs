using System;
using Visual.Base;
using Visual.Interfaces;
using System.Collections.Generic;
using System.Diagnostics;

namespace Visual.Layers
{
	public delegate void ParameterlessDelegate();
									
	public class AdvLineLayer : BaseLayer
	{
		// Line Layer Settings
    public bool YAxisRight { get; set; }
		public double 	  IndicatorSize 	       { get; set; }
		public double 	  SnapTolerance			   { get; set; }
		public bool   	  RoundLabels			   { get; set; }
		public bool		  EnableCursor			   { get; set; }
		public bool		  HorizontalLines		   { get; set; }
		public bool		  StrictlyRaster		   { get; set; }
		public bool		  VerticalLines		   	   { get; set; }
		public bool		  DragDrop				   { get; set; }
    public bool EnableSelection { get; set; }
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
		
		// The currently selected point and the line in which it
		// is contained is accesible from outside
		public Coordinate SelectedPoint		  	   { get; set; }
		public Line		  SelectedLine			   { get; set; }
    public Coordinate CurrentPoint { get; set; }

    public event ParameterlessDelegate GraphMouseUpEvent;

    public AdvLineLayer() 
			: base()
		{
			// Standard values for all settings
			IndicatorSize = 5;				
			SnapTolerance = 10;
      YAxisRight = false;
			VerticalLines = false;
			StrictlyRaster = false;
      EnableSelection = false;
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

    public override void ExternDrawCoordinateSystem()
    {
      Surface.Engine.SetColor(VColor.Blue());
      DrawCoordinateSystem();
      DrawXIndicators();
      DrawYIndicators();
    }

		// Entry point for all drawing operations
		public override void Draw()
		{
			Engine.BeginDraw();
			try 
			{
				Surface.Engine.SetColor(VColor.Blue());
        /*
				DrawCoordinateSystem();							
				DrawXIndicators();
				DrawYIndicators();
        */

				SetClipRegion();				
				ConnectPoints();								
				DrawUserMarks();
				
				// Interactive Mode
				DrawCursor();
				SelectPoint();
        DrawSelection();
			}
			finally 
			{
				Engine.EndDraw();
			}
		}
		
		// Draws the lines of the coordinate system
		private void DrawCoordinateSystem()
		{
			Engine.MoveTo(sT(LeftMost));
			Engine.LineTo(sT(RightMost));
      if (!YAxisRight)
      {
        Engine.MoveTo(sT(TopMost));
        Engine.LineTo(sT(BottomMost));
      }
      else
      {
        Engine.MoveTo(sX(TopMostRight.X) - 1, sY(TopMostRight.Y));
        Engine.LineTo(sX(BottomMostRight.X)- 1, sY(BottomMostRight.Y));
      }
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
					
          /*
					if(RoundLabels) lX = Math.Round(x, 2);
					else			lX = x;
					*/

          if (RoundLabels) lX = (double)((int)x);
          else lX = x;
					

					if(lX == 0) continue;
					
					Engine.MoveTo(sX(x) 
					              - (lX.ToString().Length * 3)
					              + offset - 2, 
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
            if (!YAxisRight)
            {
              Engine.MoveTo(sX(0), sY(y));
              Engine.LineTo(sX(0) - IndicatorSize, sY(y));
            }
            else
            {
              Engine.MoveTo(sX(CoordinateSystem.MaxX), sY(y));
              Engine.LineTo(sX(CoordinateSystem.MaxX) + IndicatorSize, sY(y));
            }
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

          /*
					if(RoundLabels) lY = Math.Round(y, 2);
					else			lY = y;
           */

          if (RoundLabels) lY = (double)((int)y);
          else lY = y;
          

					if(lY == 0) continue;


          if (!YAxisRight)
          {
            Engine.MoveTo(sX(0)
                          - (IndicatorSize + 10)
                          - (lY.ToString().Length * 5),
                      sY(y)
                          + 2
                          + offset);
          }
          else
          {
            Engine.MoveTo(sX(CoordinateSystem.MaxX)
               + (IndicatorSize)
               ,
              sY(y)
               + 2
               + offset);

          }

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
					
					if(MarkStyle == UserMarkStyle.Dot  ||
					   MarkStyle == UserMarkStyle.Both) 
						DrawColoredXDot(x);
				}
				
				// Y Axis Marks
				foreach(double y in YMarks.Keys)
				{
					if(MarkStyle == UserMarkStyle.Line ||
					   MarkStyle == UserMarkStyle.Both)
						DrawColoredYLine(y);
					
					if(MarkStyle == UserMarkStyle.Dot  ||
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
		private void DrawPointMarking(Coordinate point, double radius, VMarkStyle style)
		{
      if (style == VMarkStyle.Circle)
      {
        Engine.Circle(sT(point), radius);
        Engine.MoveTo(sT(point));
      }
      else if (style == VMarkStyle.Box)
      {
        Coordinate start = sT(point);
        Coordinate end = sT(point);

        start.X -= radius / 2;
        start.Y += radius / 2;

        end.X += radius / 2;
        end.Y -= radius / 2;

        Engine.DrawRectangle(start, end);
      }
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
        //Engine.MoveTo(sT(new Coordinate(0, 0)));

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
					if(line.DrawPointMark)	DrawPointMarking(point, line.MarkRadius, line.PointMarkStyle);
					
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
				// Legend is possibly turned off for this line
				if(!l.ShowInLegend) continue;
				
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
		
		// Removes all lines from the chart and thus
		// clears the surface
		public void Clear()
		{
			Lines.Clear();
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

    // Returns the topmost right coordinate in the coordinate system
    private Coordinate TopMostRight
    {
      get { return new Coordinate(CoordinateSystem.MaxX, CoordinateSystem.MinY); }
    }

    // Returns the bottommost right  coordinate in the coordinate system
    private Coordinate BottomMostRight
    {
      get { return new Coordinate(CoordinateSystem.MaxX, CoordinateSystem.MaxY); }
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

		// Track mouse move events for drag and drop
		// points
		public override void MouseMove()
		{
      if (EnableSelection && MouseButtonPressed)
      {
        CurrentPoint = new Coordinate(MouseX, MouseY);
        Surface.Redraw();
      }

			if(!DragDrop) return;
			
			if(SelectedPoint != null 					&&
			   SelectedLine  != null					&&
			   SelectedPoint.X != 0						&&
			   SelectedPoint.X != CoordinateSystem.MaxX &&			   
			   MouseButtonPressed						&&
			   MouseInsideCoordinateSystem()			   
			  )
			{		
				try 
				{
					// Current coordinates
					double xS = SelectedPoint.X;
					double yS = SelectedPoint.Y;
					
					// Rasterized Mouse Coordinates
					double xN = RasterX(uX(MouseX));
					double yN = RasterY(uY(MouseY));
					
					// Move vector
					double dX = (xN - xS);
					double dY = (yN - yS);								
					
					if((SelectedPoint.X + dX) < CoordinateSystem.MaxX &&
					   (SelectedPoint.Y + dY) < CoordinateSystem.MaxY &&
					   (SelectedPoint.X + dX) > 0 &&
					   (SelectedPoint.Y + dY) > 0)
					{
					
						// The new coordinates of the selected point					
						Coordinate nC = 
						SelectedLine.MovePoint(SelectedPoint, dX, dY);														
						
						if(nC != null) 
							SelectedPoint = nC;
					}
					else
					{
						Console.WriteLine((SelectedPoint.X + dX).ToString());
						Console.WriteLine((SelectedPoint.Y + dY).ToString());						
					}
				}
				finally
				{
					Surface.Redraw();
				}				
			}
		}

    public override void MouseDown()
    {
      if (EnableSelection)
      {
        SelectedPoint = new Coordinate(MouseX, MouseY);
      }
    }

    public override void MouseUp()
    {
      if (EnableSelection && (CurrentPoint != null) && (SelectedPoint != null))
      {
        double minX = uX(SelectedPoint.X);
        double maxX = uX(CurrentPoint.X);

        double minY = uY(CurrentPoint.Y);
        double maxY = uY(SelectedPoint.Y);

        CoordinateSystem.MinX = minX;
        CoordinateSystem.MaxX = maxX;
        CoordinateSystem.MinY = minY;
        CoordinateSystem.MaxY = maxY;

        if (GraphMouseUpEvent != null)
          GraphMouseUpEvent();

        Surface.Redraw();
      }
    }

    private void DrawSelection()
    {
      if (EnableSelection && MouseButtonPressed)
      {
        Engine.SetLineWidth(1);
        Engine.DrawRectangle(SelectedPoint, CurrentPoint);
        Engine.SetLineWidth(2);
      }
    }

		// User mouse click on chart
		public override void MouseClick()
		{
			// Nothing to do...			
			if(!MouseInsideCoordinateSystem())
				return;

      if (EnableSelection) return;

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
					// Unselect currently selected point and line
					SelectedLine = null;
					SelectedPoint = null;
					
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
      c.X += 25;
      c.Y += 10;
      Engine.MoveTo(c);
      Engine.RenderText(string.Format("X:{0} Y:{1}", Math.Round(SelectedPoint.X, 1), Math.Round(SelectedPoint.Y, 1)));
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
					{
						SelectedLine = line;
						return c;
					}
				}
			}
			return null;
		}
	}
	
	public class Line
	{		
		public SortedDictionary<double, Coordinate> Points { get; set; }
		public IList<Coordinate> RelevantPoints 		   { get; set; }
		
		// Line drawing options
		// --------------------
		
		// DrawXMarks    : Straight line from point's coordinate to x axis
		// DrawYMarks    : Straight line form point's coordinate to y axis
		// DrawPointMark : Marks the concrete points with a dot
		// Show lines    : User can turn off/on drawing of lines
		// Enable events : User can turn off/on if this line fires events
		// Visible	     : User can turn off/on complete drawing of line
		// CanSelect	 : Determines if points of this line can be selected
		// ShowInLegend	 : Determines if the line contributes to the legend
		// MarkRadius 	 : Radius of point markings when DrawPointMark is on
		// LineWidth	 : Width of the line to be drawn
		// LineStyle	 : What kind of line: Solid, Dashed, Dotted
		// LineColor	 : Color of lind and all markings
		public string LineKey  	  	  { get; set; } 	
		public string LineDescription { get; set; }		
		public bool   DrawXMarks 	  { get; set; }
		public bool   DrawYMarks 	  { get; set; }
		public bool   DrawPointMark   { get; set; }
		public bool	  ShowLines		  { get; set; }
		public bool   EnableEvents	  { get; set; }
		public bool   Visible		  { get; set; }
		public bool   CanSelect		  { get; set; }
		public bool   ShowInLegend	  { get; set; }
		public double MarkRadius	  { get; set; }
		public double LineWidth		  { get; set; }
		public VLineStyle LineStyle	  { get; set; }
		public VLineStyle XMarkStyle  { get; set; }
		public VLineStyle YMarkStyle  { get; set; }
		public VColor LineColor 	  { get; set; }
    public VMarkStyle PointMarkStyle { get; set; }
		
		// Events
		// ------
		
		// Definition of all events
		public event DrawPointEventHandler BeforeDrawPoint;
		
		// Event can only be fired from inside it's defining class
		public void FireBeforeDrawPointEvent(DrawPointEventArgs args)
		{
			if(BeforeDrawPoint != null) BeforeDrawPoint(args);
		}
				
		// Constructor
		public Line(string key)
		{
			Points = new SortedDictionary<double, Coordinate>(); 
			RelevantPoints = new List<Coordinate>();
			
			// Default draw settings		
      PointMarkStyle = VMarkStyle.Circle;
			XMarkStyle = VLineStyle.Dotted;
			YMarkStyle = VLineStyle.Dotted;
			LineStyle = VLineStyle.Solid;
			EnableEvents = false;
			ShowInLegend = true;
			CanSelect = false;
			ShowLines = true;						
			DataDensity = 1;
			MarkRadius = 5;
			Visible = true;
			LineWidth = 2;			
			LineKey = key;						
		}
				
		// Add a single point
		public void AddPoint(Coordinate point)
		{
			// Nothing to do
			if(point == null) 
				return;
			
			// Insert a new point...
			if(!Points.ContainsKey(point.X))
			{
				Points.Add(point.X, point);
			}
			
			// ...or if already present at given x, update y
			else
			{
				Points[point.X].Y = point.Y;
			}
		}
		
		// Add a number of points
		public void AddPoints(IEnumerable<Coordinate> points)
		{
			foreach(Coordinate c in points)
			{
				AddPoint(c);
			}
		}
    
		// Remove a single point at the given x location
		public void RemovePoint(double position)
		{
			if(Points.ContainsKey(position))
			{
				Points.Remove(position);
			}
		}
		
    // Removes all points that are currently not drawn by setting points = relevantpoints
    public void CutOffIrrelevantPoints()
    {
      Points.Clear();
      foreach (Coordinate c in RelevantPoints) Points.Add(c.X, c);
    }

		// Remove a number of points
		public void RemovePoints(IEnumerable<double> positions)
		{
			foreach(double position in positions)
			{
				RemovePoint(position);
			}
		}
		
		// Moves a given point and returns the new position as the result
		public Coordinate MovePoint(Coordinate point, double dx, double dy)
		{
			// Nothing to do...
			if(point == null 		||
			   (dx == 0 && dy == 0)) 
				return null;
			
			if(Points.ContainsKey(point.X))
			{	
				// If the x value changes the point has to be re-inserted
				// because all points are identified by x position
				if(dx != 0)
				{
					RemovePoint(point.X);
					Coordinate _point =  
						new Coordinate(point.X + dx, 
						               point.Y + dy);
							
					AddPoint(_point);
					return _point;
				}
				else
 				{
					Points[point.X].Y += dy;
					return Points[point.X];
				}
			}
			else
			{
				return null;
			}
		}
		
		// Always returns the first point in the list of points.
		// If the list is empty then always return (0, 0).
		public Coordinate FirstPoint 
		{
      get
      {
        if (Points.Count == 0) return new Coordinate(0, 0);
        List<Coordinate> tmp = new List<Coordinate>(Points.Values);
        return tmp[0];
      }
		}

    // Always returns the last point in the list of points
    // If the list is empty return (0, 0).
    public Coordinate LastPoint
    {
      get
      {
        List<Coordinate> tmp = new List<Coordinate>(Points.Values);
        return tmp[tmp.Count - 1];
      }
    }
				
		// High performance settings
		// -------------------------
		
		// Data densitiy reduces the number of points that are drawn on
		// the screen. A value of 1 causes every point to be drawn. A
 		// value of 2 causes every second point to be draw and so on.
		private double dataDensity;
		public double DataDensity	  
		{
			get { return this.dataDensity; }
			set 
			{				
				if(value <= 0)	 value = 1;
				dataDensity = value;
			}
		}

		// lines are always identified by their key
    
		public override bool Equals (object obj)
		{
			if(obj == null) return false;
			
			Line foreignLine = obj as Line;
			if(foreignLine == null) return false;
			
			return this.LineKey == foreignLine.LineKey;
		}	
    
		// Line cloning
		// ------------
		
		// Return a clone of the line including all settings
		// and points
		public Line Clone()
		{
			Line clone = new Line(this.LineKey);
			 
			// Copy properties and settings
			// ----------------------------
			clone.LineDescription = this.LineDescription;
			clone.DrawPointMark = this.DrawPointMark;
			clone.ShowInLegend = this.ShowInLegend;
			clone.EnableEvents = this.EnableEvents;
			clone.DataDensity = this.DataDensity;
			clone.MarkRadius = this.MarkRadius;
			clone.DrawXMarks = this.DrawXMarks;
			clone.DrawYMarks = this.DrawYMarks;
			clone.DrawXMarks = this.DrawXMarks;
			clone.DrawYMarks = this.DrawYMarks;
			clone.XMarkStyle = this.XMarkStyle;
			clone.YMarkStyle = this.YMarkStyle;
			clone.LineColor = this.LineColor;
			clone.LineStyle = this.LineStyle;
			clone.LineWidth = this.LineWidth;
			clone.CanSelect = this.CanSelect;
			clone.ShowLines = this.ShowLines;
			clone.Visible = this.Visible;
			
			// Clone points
			// ------------
			
			foreach(Coordinate c in this.Points.Values)
			{
				clone.AddPoint(c);
			}
			
			// Return clone
			// ------------
			
			return clone;
		}
	}
}
