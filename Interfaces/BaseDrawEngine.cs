using System;
using Visual.Base;

namespace Visual.Interfaces
{	
	public abstract class BaseDrawEngine<T> : IDrawEngine where T : IDrawSurface
	{
		protected Coordinate Cursor { get; set; }
		protected T Surface { get; set; }
		
		public BaseDrawEngine(T Surface) { this.Surface = Surface; }

    public virtual void MoveTo(double x, double y) { this.Cursor = new Coordinate(x, y); }

		public virtual void MoveTo(Coordinate c) { this.Cursor = c; }
		
		public virtual void SetDash(VLineStyle style) { }
				
		public virtual void LineTo(Coordinate c) { }
						
		public virtual void LineTo(double x, double y) { }
		
		public virtual void SetColor(VColor c) { }
		
		public virtual void EnableAntialias(bool enable) { }
		
		public virtual void SetFontSize(double size) { }
		
		public virtual void BeginDraw() { }
		
		public virtual void EndDraw() { }
		
		public virtual void RenderText(string text) { }
		
		public virtual void SetFontStyle(VFontStyle style) { }
		
		public virtual void SetLineWidth(double w) { }
		
		public virtual void CreateClipRegion(double x, double y, double w, double h) { }
		
		public virtual void Circle(Coordinate position, double radius) { }
				
		public virtual void DrawRectangle(Coordinate point, double width, double height) { }
		
		public virtual void DrawRectangle(Coordinate start, Coordinate end) { }
		
		public virtual void DrawRectangle(Coordinate start, Coordinate end, VColor fillColor) { }
	}
}
