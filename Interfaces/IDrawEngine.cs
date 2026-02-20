using System;
using Visual.Base;

namespace Visual.Interfaces
{	
	public interface IDrawEngine
	{
		void BeginDraw();
		void EndDraw();
		
		void SetDash(VLineStyle style);
		void MoveTo(Coordinate c);
		void LineTo(Coordinate c);
		void MoveTo(double x, double y);
		void LineTo(double x, double y);		
		void Circle(Coordinate position, double radius);
		void SetColor(VColor c);
		void SetFontSize(double size);
		void SetLineWidth(double w);
		void EnableAntialias(bool enable);
		void RenderText(string text);
		void SetFontStyle(VFontStyle style);
		void CreateClipRegion(double x, double y, double w, double h);
		void DrawRectangle(Coordinate point, double width, double height);		
		void DrawRectangle(Coordinate start, Coordinate end);
		void DrawRectangle(Coordinate start, Coordinate end, VColor fillColor);		
	}
}
