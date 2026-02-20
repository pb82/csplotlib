using System;
using System.Collections.Generic;
using System.Text;
using Visual.Base;
using Visual.Interfaces;
using Visual;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Visual.GDIChart
{
  public class GDIDrawingEngine : BaseDrawEngine<GDISurface>
  {
    public Graphics Context     { get; set; }
    private Pen Pen             { get; set; }
    private Font Font           { get; set; }
    private FontStyle FontStyle { get; set; }
    private float FontSize      { get; set; }

    public GDIDrawingEngine(GDISurface surface)
      : base(surface)
    {
      Pen = new Pen(Color.Blue, 2);
      FontStyle = FontStyle.Regular;
      FontSize = 10;
      Font = new Font("Arial", FontSize, FontStyle);
    }

    private PointF cF(Coordinate c)
    {
      return new PointF((float)c.X, (float)c.Y);
    }

    public override void LineTo(Coordinate c)
    {
      try
      {
        Context.DrawLine(Pen, cF(Cursor), cF(c));
      }
      catch (Exception ex)
      {
        Console.WriteLine(ex.ToString());
      }
    }

    public override void LineTo(double x, double y)
    {
      LineTo(new Coordinate(x, y));
    }

    public override void Circle(Coordinate position, double radius)
    {
      try
      {
        Context.FillPie(Pen.Brush, (float)(position.X - (radius / 2)),
                       (float)(position.Y - (radius / 2)),
                       (float)radius,
                       (float)radius,
                       0,
                       (float)(360));
      }
      catch (Exception ex)
      {
        Console.WriteLine(ex.ToString());
      }
    }

    public override void DrawRectangle(Coordinate point, double width, double height)
    {
      Context.DrawRectangle(Pen, (float)point.X, (float)point.Y, (float)width, (float)height);
    }

    public override void DrawRectangle(Coordinate start, Coordinate end)
    {
      DrawRectangle(start, (end.X - start.X), (end.Y - start.Y));
    }

    public override void DrawRectangle(Coordinate start, Coordinate end, VColor fillColor)
    {
      Color _tmp = Pen.Color;
      Pen.Color = GDIColor(fillColor);

      Context.FillRectangle(Pen.Brush, (float)start.X, (float)start.Y,
                                       (float)Math.Abs((end.X - start.X)),
                                       (float)Math.Abs((end.Y - start.Y)));

      Pen.Color = _tmp;
    }

    public override void SetFontSize(double size)
    {
      this.FontSize = (float)size;
      CreateFont();
    } 

    public override void SetFontStyle(VFontStyle style)
    {
      switch (style)
      {
        case VFontStyle.Bold:
          FontStyle = FontStyle.Bold;
          CreateFont();
          break;
        case VFontStyle.BoldItalic:
          FontStyle = FontStyle.Bold | 
                      FontStyle.Italic;
          CreateFont();
          break;
        case VFontStyle.Italic:
          FontStyle = FontStyle.Italic;
          CreateFont();
          break;
        case VFontStyle.Normal:
          FontStyle = FontStyle.Regular;
          CreateFont();
          break;
        case VFontStyle.Underline:
          FontStyle = FontStyle.Underline;
          CreateFont();
          break;
        case VFontStyle.ItalicUnderline:
          FontStyle = FontStyle.Italic | FontStyle.Underline;
          CreateFont();
          break;
        case VFontStyle.BoldUnderline:
          FontStyle = FontStyle.Bold | FontStyle.Underline;
          CreateFont();
          break;
        case VFontStyle.BoldItalicUnderline:
          FontStyle = FontStyle.Bold | FontStyle.Italic | FontStyle.Underline;
          CreateFont();
          break;
      }
    }

    public override void SetDash(VLineStyle style)
    {
      switch (style)
      {
        case VLineStyle.Dash:
          Pen.DashStyle = DashStyle.Dash;
          break;
        case VLineStyle.Dotted:
          Pen.DashStyle = DashStyle.Dot;
          break;
        case VLineStyle.HalfDotted:
          Pen.DashStyle = DashStyle.DashDot;
          break;
        case VLineStyle.Solid:
          Pen.DashStyle = DashStyle.Solid;
          break;
      }
    }

    public override void RenderText(string text)
    {
      Coordinate textPosition = new Coordinate(Cursor.X, Cursor.Y - 10);
      Context.DrawString(text, Font, Pen.Brush, cF(textPosition));
    }

    private void CreateFont()
    {
      this.Font = new Font("Arial", this.FontSize, this.FontStyle);
    }

    public override void SetColor(VColor c)
    {
      Pen.Color = GDIColor(c);
    }

    public override void EnableAntialias(bool enable)
    {
      Context.SmoothingMode = enable 
        ? SmoothingMode.AntiAlias 
        : SmoothingMode.None;
    }

    public override void SetLineWidth(double w)
    {
      Pen.Width = (float)w;
    }

    public override void CreateClipRegion(double x, double y, double w, double h)
    {
      Context.SetClip(new RectangleF((float)x, (float)y, (float)w, (float)h));
    }

    public static Color GDIColor(VColor color)
    {
      if (color == null) return Color.Black;

      int _R = (int)(color.R * 255);
      int _G = (int)(color.G * 255);
      int _B = (int)(color.B * 255);

      return Color.FromArgb(_R, _G, _B);
    }

    public static VColor ToVColor(Color color)
    {
      if (color == null) return VColor.Black();

      double _R = (double)((double)1 / (double)255) * Convert.ToDouble(color.R);
      double _G = (double)((double)1 / (double)255) * Convert.ToDouble(color.G);
      double _B = (double)((double)1 / (double)255) * Convert.ToDouble(color.B);
      
      return new VColor(_R, _G, _B);
    }
  }
}
