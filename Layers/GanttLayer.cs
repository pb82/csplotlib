using System;
using Visual.Base;
using Visual.Interfaces;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;

namespace Visual.Layers
{
  public delegate void ButtonPressed(GanttLine l);
  public delegate void CheckedChanged(GanttLine l);

	public class GanttLayer : BaseLayer
	{
    // Events
    public event ButtonPressed ButtonPressedEvent;
    public event CheckedChanged CheckedChangedEvent;

		// Gantt chart properties
		public VLabelMode LabelMode  				      { get; set; }
		public bool RoundLabels 					      { get; set; }

		// Selection properties
		public GanttLine SelectedLine			 	      { get; set; }
		public GanttBar  SelectedBar				      { get; set; }
				
		// The Gantt lines
		private SortedDictionary<int, GanttLine> Lines    { get; set; }
		private IList<GanttLine> RelevantLines			  { get; set; }
		
		// Helper Dictionaries
		private IDictionary<int, VRange> LineYRanges      { get; set; }
		public  IDictionary<string, GanttLine> GanttLines { get; set; }
		
		// Returns the number of lines
		public int LineCount 		 	{ get { return Lines.Count; } }
				
		// Constructor
		// -----------
		
		public GanttLayer() 
			: base()
		{
			this.LabelMode = VLabelMode.ByStep;		
			this.RoundLabels = true;			
			InitDictionaries();
		}
		
		// Initialize the dictionary for gantt lines
		private void InitDictionaries()
		{
			this.GanttLines = new Dictionary<string, GanttLine>();			
			this.Lines = new SortedDictionary<int, GanttLine>();
			this.LineYRanges = new Dictionary<int, VRange>();	
			this.RelevantLines = new List<GanttLine>();			
		}
		
		// Entry point for all drawing operations. Note that default line
		// width for gantt is 1.
		public override void Draw()
		{
			Engine.BeginDraw();			
			Engine.SetLineWidth(1);			
			Engine.EnableAntialias(false);
			try
			{
				DrawCoordinateSystem();
				DrawRangeIndicators();
        //SetClipRegion();

				DrawGanttLines();
				DrawSelectedBar();
			}
			finally
			{
				Engine.EndDraw();
			}
		}
		
		// Draws the lines of the coordinate system. Axes are always drawn 
		// with a line width of 2. Standard color for helper lines is black
		private void DrawCoordinateSystem()
		{
			Engine.SetLineWidth(2);
			Engine.SetColor(VColor.Blue());
			
			try 
			{
				Engine.MoveTo(sT(LeftMost));
				Engine.LineTo(sT(RightMost));
				Engine.MoveTo(sT(TopMost));
				Engine.LineTo(sT(BottomMost));
			}
			finally
			{
				Engine.SetColor(VColor.Black());
				Engine.SetLineWidth(1);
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
			
		// Draws the gantt lines which also contains the description text for
		// this line as well as the bars
		private void DrawGanttLines()
		{
			// Determine the Y Start value
			double minY = sY(CoordinateSystem.MaxY);
			
			// Clear the ranges dict and the relevant lines
			LineYRanges.Clear();
			RelevantLines.Clear();
			
			for(double i = CoordinateSystem.MinY; 
			    i < CoordinateSystem.MaxY + 1; 
			    i++)
			{
				// Don't exceed array bounds
				if(i > Lines.Count - 1) break;
				
				// Set the line
				GanttLine line = Lines[(int)i];
				
				// Range checks
				// ------------
				
				// Dont' draw a line which would intersect the clip region
				if((minY + line.LineHeight) >= 
				   sY(CoordinateSystem.MinY)) 
					break;
				
				// Don't draw lines which are out of displayed y range
				// of the coordinate system
				if(LineYPos(line) == VPointLocation.Smaller) continue;
				if(LineYPos(line) == VPointLocation.Greater) break;
								
				// Drawing 
				// -------
				
				// Move to Y middle of line
				minY += (line.LineHeight / 2);
				
				// Draw the bars of the line
				DrawBars(line, minY);

        minY -= (line.LineHeight / 2);

				// Draw the label (the line description)
        
        // GDI specific
        /*
        Engine.MoveTo(10, minY + 25);
				Engine.RenderText(line.Description.ToString());		
        */
        
        Button b = new Button();
        b.Text = line.Description;
        b.Location = new System.Drawing.Point(10, (int)minY + 2);
        b.Width = 130;
        b.BackColor = System.Drawing.Color.LightGray;
        b.FlatStyle = FlatStyle.Flat;
        b.Height = (int)line.LineHeight - 2;
        b.Visible = true;
        b.Parent = (Surface as Control);
        b.Tag = line;
        b.MouseUp += new MouseEventHandler(b_MouseUp);
        b.Show();

				// Increase Line Y Position
				//minY += (line.LineHeight / 2);
        minY += line.LineHeight;
								
				// Draw Y End of line
				DrawYLine(minY);
				
				// Remember the line as relevant (drawn)
				RelevantLines.Add(line);
				
				// Remember the lines YPos
				LineYRanges.Add(
				  line.Index, 
				  new VRange(
				  	minY 
				    - line.LineHeight, 
				      	minY));				
			}

      // GDI specific
      // ------------

      Engine.SetDash(VLineStyle.Solid);
		}

    void box_CheckedChanged(object sender, EventArgs e)
    {
      CheckBox source = sender as CheckBox;
      GanttLine l = source.Tag as GanttLine;
      if (CheckedChangedEvent != null)
      {
        CheckedChangedEvent(l);
      }
    }

    void b_MouseUp(object sender, MouseEventArgs e)
    {
      Button source = sender as Button;
      GanttLine l = source.Tag as GanttLine;
      if (ButtonPressedEvent != null)
      {
        ButtonPressedEvent(l);
      }
    }
				
		// Draws the range indicators for the chart
		private void DrawRangeIndicators()
		{
			double step = GetLabelStep();
			double maxYPos = GetMaximumRelevantYPosition();
			
			Engine.SetDash(VLineStyle.Dotted);
			
			for(double x = CoordinateSystem.MinX; 
			   	x <= CoordinateSystem.MaxX; 
			   	x += step)
			{
				// Don't draw the zero indicator.
				if(x == 0) { continue; }
				
				// Indicator				
				DrawXLine(x, maxYPos);
				
				// Draw the label (Current position in range)
				double lX = 0.0;
								
				if(RoundLabels) lX = Math.Round(x, 2);
				else			lX = x;
								
				Engine.MoveTo(sX(x) - (lX.ToString().Length * 3.5), 
			 				       sY(CoordinateSystem.MaxY)- 8);	
				
				Engine.RenderText(lX.ToString());	
			}			
		}
		
		// Draws the bars of a given line
		private void DrawBars(GanttLine line, double yPos)
		{							
			foreach(GanttBar bar in line.Bars.Values)
			{
				// Y Positions for the bar corresponding to the line
				double yStart = yPos - (bar.BarHeight);
        double yEnd = yPos + bar.BarHeight;
				
				// X Positions as defined by the bar instance
				double xStart = bar.Range.From;
				double xEnd = bar.Range.To;
				
				// Create coordinates from the positions
				Coordinate start = new Coordinate(sX(xStart), yStart);
				Coordinate end = new Coordinate(sX(xEnd), yEnd);
								
				// Draw the bar
				Engine.DrawRectangle(start, end, bar.FillColor);
				
				// Draw the optional border
				if(bar.HasBorder)
				{					
					DrawColorRectangle(start, end, bar.BorderSize, 
					                   			   bar.BorderColor,
					                   			   bar.BorderStyle);
					
					// Transform PixDim to fit to border
					start.Y   += 1 ; start.X -= 1;
					end.Y 	  -= 1 ; end.X 	 += 1;
				}
				
				// Set the bars pixel dimensions
				bar.PixelDim = new VRectangle(start, end);
			}
		}

		
		// Draws a line through the whole coordinate range at a
		// given y position
		private void DrawYLine(double y)
		{
      Engine.SetDash(VLineStyle.Dotted);
			Engine.SetColor(VColor.Black());
			Engine.MoveTo(sX(CoordinateSystem.MinX), y);							
			Engine.LineTo(sX(CoordinateSystem.MaxX), y);
		}
		
		// Draws a line through from topmost y to a
		// given y position below
		private void DrawXLine(double x, double y)
		{
			Engine.SetColor(VColor.Black());
			Engine.MoveTo(sX(x), sY(CoordinateSystem.MaxY));
			Engine.LineTo(sX(x), y);
		}
		
		// Draws a rectangle of given size, color and line width
		private void DrawColorRectangle(Coordinate start, Coordinate end, 
		                                double lineWidth, VColor color,
		                                VLineStyle style)
		{			
			Engine.SetColor(color);
			Engine.SetLineWidth(lineWidth);			
			Engine.SetDash(style);	
			Engine.DrawRectangle(start, end);			
			Engine.SetDash(VLineStyle.HalfDotted);
			Engine.SetLineWidth(1);
		}
				
		// Draws a blue rectangle around the selected bar
		private void DrawSelectedBar()
		{
			// Selected bar null or outside range. Nothing to do...
			if(SelectedBar == null 					 					 || 
			   (LineYPos(SelectedBar.Parent) != VPointLocation.Inside)	 || 
			    OutsideMarginRange(SelectedBar.Parent))
				return;
						
			// Coordinates of the bar
			double xStart = SelectedBar.PixelDim.TopLeft.X - 2;
			double yStart = SelectedBar.PixelDim.TopLeft.Y + 2;
			double xEnd   = SelectedBar.PixelDim.LowerRight.X + 2;
			double yEnd   = SelectedBar.PixelDim.LowerRight.Y - 2;
						
			// Create the coordinate instances and draw
			Coordinate start = new Coordinate(xStart, yStart);
			Coordinate end = new Coordinate(xEnd, yEnd);
			DrawColorRectangle(start, end, 2, VColor.Blue(),
				VLineStyle .Solid);
		}
		
		// Range checks
		// ------------
		
		// Check the y position of a line relative to the coordinate
		// system
		private VPointLocation LineYPos(GanttLine l)
		{
			if(l.Index < CoordinateSystem.MinY) return VPointLocation.Smaller;
			if(l.Index > CoordinateSystem.MaxY) return VPointLocation.Greater;
			return VPointLocation.Inside;
		}
		
		// Checks if a line was drawn on the screen
		private bool OutsideMarginRange(GanttLine l)
		{
			return !LineYRanges.ContainsKey(l.Index);
		}
		
		// Calculations
		// ------------
		
		// Returns the increase value for the label steps depending on
		// the current label mode
		private double GetLabelStep()
		{			
			return LabelMode == VLabelMode.ByNumber
				? (CoordinateSystem.Width / CoordinateSystem.LabelNumberX)
				:  CoordinateSystem.LabelStepX;
		}
		
		// Returns the maximum pixel y Position at which a line end mark
		// is drawn
		private double GetMaximumRelevantYPosition()
		{
			double yP = Surface.TopMargin;
			double yF = sY(CoordinateSystem.MinY);
			
			for(double i = CoordinateSystem.MinY; 
			    i < CoordinateSystem.MaxY + 1; 
			    i++)
			{
				if(i > Lines.Count - 1) break;
				
				GanttLine l = Lines[(int)i];
				VPointLocation lPos = LineYPos(l);
				
				if((yP + l.LineHeight) < yF)
				{
					yP += l.LineHeight;
				}
			}			
			
			return yP;						
		}
		
		// Drawing engine
		// --------------
		
		// A shortcut to the drawing engine
		public IDrawEngine Engine
		{
			get { return this.Surface.Engine; }
		}
		
		// Standard coordinates
		// --------------------
		
		// Returns the leftmost coordinate in the coordinate system
		private Coordinate LeftMost
		{
			get { return new Coordinate(CoordinateSystem.MinX, 
				                        CoordinateSystem.MaxY); }
		}
		
		// Returns the rightmost coordinate in the coordinate system
		private Coordinate RightMost
		{
			get { return new Coordinate(CoordinateSystem.MaxX, 
				                        CoordinateSystem.MaxY); }
		}
		
		// Returns the topmost coordinate in the coordinate system
		private Coordinate TopMost
		{
			get { return new Coordinate(CoordinateSystem.MinX, 
				                        CoordinateSystem.MinY); }
		}
		
		// Returns the bottommost coordinate in the coordinate system
		private Coordinate BottomMost
		{
			get { return new Coordinate(CoordinateSystem.MinX, 
				                        CoordinateSystem.MaxY); }
		}
		
		// Override this method because a gantt layer does not allow to have
		// a negative y index
		public override void SetCoordinateSystem 
			(Visual.Base.CoordinateSystem c)
		{
			base.SetCoordinateSystem (c);
			c.AllowNegativeY = false;
		}
		
		// Mouse handline (Interactive mode)
		// ---------------------------------
		
		// Selects the bar and the line at wich the user clicked
		public override void MouseClick ()
		{
			try 
			{
				SelectedLine = FindLine(MouseY);
				SelectedBar = FindBar(SelectedLine, MouseX);			
			}
			finally
			{
				this.Surface.Redraw();
				FireBarSelectedEvent();
			}
		}
		
		// Scrolls through the gantt by mouse wheel
		public override void MouseWheel (VDirection direction)
		{
			switch(direction)
			{
				case VDirection.Up:
					this.CoordinateSystem.Transform(TransformType.MoveUp);
					this.Invalidate();
					break;
				case VDirection.Down:
					this.CoordinateSystem.Transform(TransformType.MoveDown);
					this.Invalidate();
					break;
			}
		}

		// Line acces methods for the user
		// -------------------------------
		
		// Adds a line to the chart
		public void AddLine(GanttLine Line)
		{
			if(!GanttLines.ContainsKey(Line.Key)) 
			{
				Line.Index = Lines.Count;
				this.GanttLines.Add(Line.Key, Line);
				this.Lines.Add(Line.Index, Line);				
			}
		}
		
		// Removes a line from the chart
		public void RemoveLine(string Key)
		{
			if(GanttLines.ContainsKey(Key))
			{
				int Index = GanttLines[Key].Index;
				this.GanttLines.Remove(Key);
				this.Lines.Remove(Index);				
			}
		}
		
		// Line and bar lookup methods
		// ---------------------------
		
		// Find a line by y position. Return null if no line exists
		// at this position
		private GanttLine FindLine(double y)
		{
			foreach(GanttLine line in RelevantLines)
			{
				if(LineYRanges[line.Index]
					.ContainsPoint(y))
						return line;
			}
						
			return null;
		}
		
		// Returns the bar of the given line at the given x position
		private GanttBar FindBar(GanttLine line, double x)
		{
			if(line == null) return null;
			
			foreach(GanttBar bar in line.Bars.Values)
			{
				if(bar.Range.ContainsPoint(uX(x)))
				{
					return bar;
				}
			}
			
			return null;
		}
		
		// Gantt layer custom events
		// -------------------------
		
		// Bar selected event
		public event BarSelectedHandler BarSelectedEvent;
		
		public void FireBarSelectedEvent()
		{
			if(BarSelectedEvent != null) 
			{
				BarSelectedEvent(new BarSelectedEventArgs(SelectedBar));
			}
		}
	}
	
	// VRange specifies a range independent of the axis
	public class VRange
	{
		public double From 		{ get; set; }
		public double To   		{ get; set; }
		
		public VRange(double From, double To)
		{
			this.From = From; this.To = To;
		}
		
		public bool Intersects(VRange fR)
		{
			return ((fR.From > this.From) && 
			        (fR.From < this.To))  ||
				   ((this.From > fR.From) && 
				    (this.From < fR.To));
		}
		
		public bool ContainsPoint(double px)
		{
			return ((px >= this.From) &&
				    (px <= this.To));
		}				
	}
	
	// A Gantt line represents one line of the gantt chart and can contain
	// n GanttBars
	public class GanttLine
	{
		// Index property. Should not be set by the user
		public int Index						  { get; set; }
		
		// Visual line properties
		public double LineHeight				  { get; set; }
		public string Description 				  { get; set; }
		public string Key						  { get; set; }
		
		// Tag property
		public object Tag						  { get; set; }
		
		// The dictionary of bars for this line
		public IDictionary<string, GanttBar> Bars { get; set; }
						
		public GanttLine(string Key, string Description)
		{
			this.Description = Description;								
			this.LineHeight = 20;			
			this.InitBarsDict();
			this.Key = Key;
		}
		
		// Create the bars dictionary
		private void InitBarsDict()
		{
			this.Bars = 
				new Dictionary<string, GanttBar>();
		}
		
		// Add a bar to the line
		public void AddBar(string Key, GanttBar bar)
		{
			if(!Bars.ContainsKey(Key))
			{
				bar.Parent = this;
				Bars.Add(Key, bar);
			}
		}
		
		// Remove a bar from the line
		public void RemoveBar(string Key)
		{
			if(Bars.ContainsKey(Key))
			{
				Bars.Remove(Key);
			}
		}
	}
	
	// A Gantt Bar is always drawn in a Gantt line and represents an entry
	// in the Gantt chart
	public class GanttBar
	{
		// Range property
		public VRange Range		      { get; set; }
		public VRectangle PixelDim    { get; set; }
		
		// Parent Line
		public GanttLine Parent	      { get; set; }
		
		// Tag property
		public object Tag			  { get; set; }
		
		// Visual properties
		public VColor FillColor       { get; set; }
		public VColor BorderColor     { get; set; }	
		public VLineStyle BorderStyle { get; set; }
		public double BarHeight       { get; set; }
		public double BorderSize	  { get; set; }
		public bool	  HasBorder		  { get; set; }
				
		public GanttBar(double from, double to)
		{
			this.BarHeight = 10;
			this.BorderSize = 1;
			this.HasBorder = false;			
			this.BorderStyle = VLineStyle.Solid;
			
			// Set the bar range			
			this.Range = new VRange(from, to);
		}
		
		// Checks if the bar intersects another bar
		public bool Intersects(GanttBar bar)
		{
			return this.Range.Intersects(bar.Range);
		}
	}
	
	// Custom event definition
	// -----------------------
	
	// Bar selected event arguments
	public class BarSelectedEventArgs : EventArgs
	{
		public GanttBar Bar { get; set; }
		
		public BarSelectedEventArgs(GanttBar Bar)
		{
			this.Bar = Bar;
		}
	}
	
	// Bar selecte delegate
	public delegate void BarSelectedHandler(BarSelectedEventArgs args);
}
