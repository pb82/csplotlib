using System;

namespace Visual.Base
{	
	public enum TransformType
	{
		ShiftLeft,
		ShiftRight,
		MoveUp,
		MoveDown,
		ZoomIn,
		ZoomOut,
		StretchX,
		CompressX,
		StretchY,
		CompressY
	}
	
	public class CoordinateSystem
	{
		public double MinX 		    { get; set; }
		public double MaxX 		    { get; set; }
		public double MinY 		    { get; set; }
		public double MaxY 		    { get; set; }
								
		public double RasterStepX   { get; set; }
		public double RasterStepY   { get; set; }
		public double LabelStepX    { get; set; }
		public double LabelStepY    { get; set; }
		public double LabelNumberX  { get; set; }
		public double LabelNumberY  { get; set; }
		
		public double UpDownStep    { get; set; }
		public double LeftRightStep { get; set; }
		public double ZoomStepX		{ get; set; }
		public double ZoomStepY		{ get; set; }
		
		public double Width  	    { get { return (MaxX) - (MinX); } }
		public double Height 	    { get { return (MaxY) - (MinY); } }
		
		public bool AllowNegativeX  { get; set; }
		public bool AllowNegativeY  { get; set; }		
				
		public CoordinateSystem(double minX, double maxX,
		                        double minY, double maxY)
		{
			this.MinX = minX;
			this.MaxX = maxX;
			this.MinY = minY;
			this.MaxY = maxY;			
			
			LabelNumberX = 10;
			LabelNumberY = 10;
			RasterStepX = 1;
			RasterStepY = 1;
			LabelStepX =  1;
			LabelStepY =  1;
			UpDownStep = 1;
			LeftRightStep = 1;
			ZoomStepX = 1;
			ZoomStepY = 1;
			
			this.AllowNegativeX = true;
			this.AllowNegativeY = true;			
		}
		
		public void Transform(TransformType type)
		{
			double _minX = this.MinX;
			double _maxX = this.MaxX;
			double _minY = this.MinY;
			double _maxY = this.MaxY;
			
			try
			{
				switch(type)
				{
					case TransformType.CompressX:  this.CompressX();  break;
					case TransformType.CompressY:  this.CompressY();  break;
					case TransformType.StretchX:   this.StretchX();   break;
					case TransformType.StretchY:   this.StretchY();   break;
					case TransformType.MoveUp:	   this.MoveUp();     break;
					case TransformType.MoveDown:   this.MoveDown();   break;
					case TransformType.ShiftLeft:  this.ShiftLeft();  break;
					case TransformType.ShiftRight: this.ShiftRight(); break;
					case TransformType.ZoomIn:	   this.ZoomIn(); 	  break;
					case TransformType.ZoomOut:	   this.ZoomOut();	  break;					
				}
				
				if(!CoordinateSystemOk()) throw new Exception();
			}
			catch
			{
				this.MinX = _minX;
				this.MaxX = _maxX;
				this.MinY = _minY;
				this.MaxY = _maxY;				
			}
		}
		
		private bool CoordinateSystemOk()
		{
			bool result = true;
			result &= Width  > RasterStepX;
			result &= Height > RasterStepY;
			
			if(!AllowNegativeX) result &= MinX >= 0;
			if(!AllowNegativeY) result &= MinY >= 0;			
			
			return result;
		}
		
		public void ShiftLeft()
		{			
			MinX += LeftRightStep;
			MaxX += LeftRightStep;
		}
		
		public void ShiftRight()
		{
			MinX -= LeftRightStep;
			MaxX -= LeftRightStep;
		}
		
		public void MoveDown()
		{
			MinY += UpDownStep;
			MaxY += UpDownStep;
		}
		
		public void MoveUp()
		{
			MinY -= UpDownStep;
			MaxY -= UpDownStep;
		}
		
		public void ZoomIn()
		{
			MinY += ZoomStepY;
			MaxY -= ZoomStepY;			
			MinX += ZoomStepX;
			MaxX -= ZoomStepX;	
		}
		
		public void ZoomOut()
		{
			MinY -= ZoomStepY;
			MaxY += ZoomStepY;			
			MinX -= ZoomStepX;
			MaxX += ZoomStepX;	
		}
		
		public void StretchX()
		{
			MinX -= ZoomStepX;
			MaxX += ZoomStepX;	
		}
		
		public void CompressX()
		{
			MinX += ZoomStepX;
			MaxX -= ZoomStepX;	
		}
		
		public void StretchY()
		{
			MinX += ZoomStepY;
			MaxX -= ZoomStepY;	
		}
		
		public void CompressY()
		{
			MinX -= ZoomStepY;
			MaxX += ZoomStepY;	
		}
	}
}
