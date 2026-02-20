using System;
using Visual.Interfaces;
using Visual.Base;

namespace Visual.Interfaces
{	
	public interface ILayer
	{
		// Base properties
		CoordinateSystem CoordinateSystem { get; set; }
		IDrawSurface Surface { get; set; }
				
		// Coordinate system
		void SetCoordinateSystem(CoordinateSystem c);
    void ExternDrawCoordinateSystem();
		
		// Coordinate Transfer
		Coordinate UnitToScreen(Coordinate c);
		Coordinate ScreenToUnit(Coordinate c);
		
		// Prepare Legend
		void ExportLegend();
		
		// Base Drawing
		void Draw();
    void Clip();
    void DrawForegroundObjects();
		
		// Mouse events
		void MouseWheel(VDirection direction);
		void MouseClick();
		void MouseMove();
    void MouseDown();
    void MouseUp();
		
		// Mouse properties
		double MouseX   { get; set; }
		double MouseY   { get; set; }
    bool MouseButtonPressed { get; set; }
	}
}
