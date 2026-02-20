using System;
using System.Collections.Generic;
using System.Text;
using Visual.Interfaces;
using System.Windows.Forms;
using System.Drawing;
using Visual.Base;
using System.Diagnostics;

namespace Visual.GDIChart
{
  public delegate void PaintDone(long milliseconds);

	public class GDISurface : UserControl, IDrawSurface
	{
    private IDictionary<string, ILayer> Layers = new Dictionary<string, ILayer>();
    private Stopwatch sw = new Stopwatch();

    public long LastPaintTime { get; set; }
    public PaintDone doneDelegate;

    public double PixelWidth
    {
      get { return this.Width; }
    }

    public double PixelHeight
    {
      get { return this.Height; }
    }

    public GDISurface()
    {
      this.DoubleBuffered = true;
      this.RedrawGraphs = true;

      this.BorderStyle = BorderStyle.None;
      this.BackColor = Color.WhiteSmoke;
      this.Engine = new GDIDrawingEngine(this);

      this.MouseClick += new MouseEventHandler(GDISurface_MouseClick);
      this.MouseMove += new MouseEventHandler(GDISurface_MouseMove);
      this.MouseDown += new MouseEventHandler(GDISurface_MouseDown);
      this.MouseUp += new MouseEventHandler(GDISurface_MouseUp);
    }

    void GDISurface_MouseUp(object sender, MouseEventArgs e)
    {
      foreach (ILayer layer in Layers.Values)
      {
        layer.MouseButtonPressed = false;
        layer.MouseUp();
      }
    }
    
    void GDISurface_MouseDown(object sender, MouseEventArgs e)
    {
      foreach (ILayer layer in Layers.Values)
      {
        layer.MouseButtonPressed = true;
        layer.MouseDown();
      }
    }

    void GDISurface_MouseMove(object sender, MouseEventArgs e)
    {
      foreach (ILayer layer in Layers.Values)
      {
        layer.MouseX = e.X;
        layer.MouseY = e.Y;
        layer.MouseMove();
      }
    }

    void GDISurface_MouseClick(object sender, MouseEventArgs e)
    {
      foreach (ILayer layer in Layers.Values)
      {
        layer.MouseX = e.X;
        layer.MouseY = e.Y;
        layer.MouseClick();
      }
    }

    public bool RedrawGraphs   { get; set; }
    public double TopMargin    { get; set; }
    public double BottomMargin { get; set; }
    public double LeftMargin   { get; set; }
    public double RightMargin  { get; set; }
    public IDrawEngine Engine  { get; set; }

    private ChartLegend legend;
    public ChartLegend Legend
    {
      get 
      {
        if (legend == null)
        {
          legend = new ChartLegend();
        }
        return legend;
      }
      set
      {
        this.legend = value;
      }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
      base.OnPaint(e);

      (Engine as GDIDrawingEngine).Context = e.Graphics;
      Engine.EnableAntialias(true);
      DrawLegend();
      DrawLayers();
    }

    private void DrawLayers()
    {
      foreach (ILayer layer in Layers.Values)
      {
        layer.ExternDrawCoordinateSystem();
      }

      foreach (ILayer layer in Layers.Values)
      {
        layer.Draw();
      }
    }

    private void DrawLegend()
    {
      Engine.BeginDraw();
      Legend.ClearAll();

      try
      {
        // Force the layers to register their legends				
        foreach (ILayer layer in Layers.Values)
        {
          layer.ExportLegend();
        }

        DrawTopLegend();
        DrawRightLegend();
      }
      finally
      {
        Engine.EndDraw();
      }
    }

    private void DrawRightLegend()
    {
      double xOffset = Legend.XOffset;
      double yOffset = Legend.YOffset;

      foreach (LegendItem item in Legend.GetItems(VLegendPosition.Right))
      {
        Coordinate start = new Coordinate(this.Width - Legend.RightOffset, yOffset);
        Coordinate end = new Coordinate(start.X + 10, start.Y + 10);

        if (item.ItemColor != null) Engine.SetColor(item.ItemColor);
        else Engine.SetColor(VColor.Blue());

        Engine.DrawRectangle(start, end, item.ItemColor != null ? item.ItemColor : VColor.Blue());
        Engine.MoveTo(start.X + 20, start.Y + 6);
        
        Engine.RenderText(item.ItemText);
        yOffset += 20;
      }
    }

    private void DrawTopLegend()
    {
      double xOffset = Legend.XOffset;
      double yOffset = Legend.YOffset;

      foreach (LegendItem item in Legend.GetItems(VLegendPosition.Top))
      {
        Coordinate start = new Coordinate(xOffset, yOffset);
        Coordinate end = new Coordinate(xOffset + 10, yOffset + 10);

        if (item.ItemColor != null) Engine.SetColor(item.ItemColor);
        else Engine.SetColor(VColor.Blue());

        Engine.DrawRectangle(start, end,
                             item.ItemColor != null
                              ? item.ItemColor
                              : VColor.Blue());
        
        Engine.MoveTo(start.X + 20, start.Y + 6);
        Engine.RenderText(item.ItemText);

        xOffset += (30 + (item.ItemText.Length * 8));
      }
    }

    protected override void OnResize(EventArgs e)
    {
      this.Redraw();
    }

    public void RegisterLayer(string id, ILayer layer)
    {
      layer.Surface = this;
      Layers.Add(id, layer);
    }

    public void SetBackColor(Visual.Base.VColor c)
    {
      int _R = (int)(255 * c.R);
      int _G = (int)(255 * c.G);
      int _B = (int)(255 * c.B);

      this.BackColor = Color.FromArgb(_R, _G, _B);
    }

    public void Redraw()
    {
      this.Invalidate(true);
    }
    
    private void InitializeComponent()
    {
      this.SuspendLayout();
      // 
      // GDISurface
      // 
      this.BackColor = System.Drawing.Color.WhiteSmoke;
      this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      this.Name = "GDISurface";
      this.Size = new System.Drawing.Size(148, 148);
      this.ResumeLayout(false);

    }
  }
}
