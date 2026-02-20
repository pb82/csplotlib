using System;
using System.Collections.Generic;
using Visual.Interfaces;

namespace Visual.Base
{			
	public class ChartLegend
	{	
		public double XOffset						 { get; set; }
		public double YOffset						 { get; set; }
    public double RightOffset        { get; set; }
    public double BottomOffset       { get; set; }

		private ICollection<LegendItem> TopItems  	 { get; set; }
		private ICollection<LegendItem> BottomItems  { get; set; }
		private ICollection<LegendItem> LeftItems 	 { get; set; }
		private ICollection<LegendItem> RightItems 	 { get; set; }		
		
		public ChartLegend()
		{
			this.TopItems = 	new List<LegendItem>();
			this.BottomItems = 	new List<LegendItem>();
			this.LeftItems = 	new List<LegendItem>();
			this.RightItems = 	new List<LegendItem>();			
		}		
		
		public void ClearAll()
		{
			this.TopItems.Clear();
			this.BottomItems.Clear();
			this.LeftItems.Clear();
			this.RightItems.Clear();			
		}
		
		public void AddItem(LegendItem item)
		{
			if(item == null) return;
			switch(item.ItemPosition)
			{
				case VLegendPosition.Top:
					this.TopItems.Add(item);
					break;
        case VLegendPosition.Right:
          this.RightItems.Add(item);
          break;
			}
		}
		
		public ICollection<LegendItem> GetItems(VLegendPosition position)
		{
			switch(position) 
			{
				case VLegendPosition.Top:
					return this.TopItems;
        case VLegendPosition.Right:
          return this.RightItems;
			}
			
			return new List<LegendItem>();
		}
	}
	
	public class LegendItem
	{		
		public VLegendPosition ItemPosition { get; set; }
		public string 		   ItemText	    { get; set; }
		public VColor 		   ItemColor	{ get; set; }
		
		public LegendItem(VLegendPosition position, string text, 
		                  VColor color)
		{
			this.ItemPosition = position;
			this.ItemText = text;
			this.ItemColor = color;
		}
	}
}
