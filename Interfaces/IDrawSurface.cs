using System;
using Visual.Base;

namespace Visual.Interfaces
{
	public interface IDrawSurface
	{
    bool RedrawGraphs   { get; set; }
		double PixelWidth   { get; }
		double PixelHeight  { get; }
		double TopMargin    { get; set; }
		double BottomMargin { get; set; }
		double LeftMargin   { get; set; }
		double RightMargin  { get; set; }
		IDrawEngine Engine  { get; set; }
		ChartLegend Legend  { get; set; }
		
		void RegisterLayer(string id, ILayer layer);
		void SetBackColor(VColor c);			
		void Redraw();
	}
}
