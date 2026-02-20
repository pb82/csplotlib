using System;

namespace Visual.Base
{		
	public class VColor
	{
		public double R { get; set; }
		public double G { get; set; }
		public double B { get; set; }
		
		public VColor(double r, double g, double b)
		{
			R = r;
			G = g;
			B = b;
		}
		
		// Gradient Converter
		// ------------------
		
		public VGradient ToSimpleGradient()
		{
			return new VGradient(R,   G,   B, 
			                     1.0, 1.0, 1.0);
		}
				
    // VColor froom string
    public static VColor FromString(string colorString)
    {
      colorString = colorString.ToLowerInvariant();
      switch (colorString)
      {
        case "red"    : return VColor.Red();
        case "green": return VColor.Green();
        case "blue": return VColor.Blue();
        case "black": return VColor.Black();
        case "orange": return VColor.Orange();
        case "darkviolet": return VColor.DarkViolet();
        case "lightyellow": return VColor.LightYellow();
        case "pink": return VColor.Pink();
        case "royalblue": return VColor.RoyalBlue();
        case "slateblue": return VColor.SlateBlue();
        case "white": return VColor.White();
        case "yellow": return VColor.Yellow();
        default: return VColor.Blue();
      }
    }

		// Color Definitions
		// -----------------
		
		public static VColor Red()
		{
			return new VColor(1.0, 0.0, 0.0);
		}		
		
		public static VColor Green()
		{
			return new VColor(0.0, 1.0, 0.0);
		}
		
		public static VColor Blue()
		{
			return new VColor(0.0, 0.0, 1.0);
		}
		
		public static VColor Black()
		{
			return new VColor(0.0, 0.0, 0.0);			
		}
		
		public static VColor White()
		{
			return new VColor(1.0, 1.0, 1.0);			
		}
		
		public static VColor Pink()
		{
			return new VColor(1.0, .24, .59);
		}
		
		public static VColor RoyalBlue()
		{
			return new VColor(.25, .41, .88);
		}
		
		public static VColor SlateBlue()
		{
			return new VColor(.27, .24, .55);
		}
		
		public static VColor Orange()
		{
			return new VColor(1.0, .65, 0.0);
		}
		
		public static VColor Yellow()
		{
			return new VColor(1.0, 1.0, 0.0);
		}
		
		public static VColor LightYellow()
		{
			return new VColor(1.0, .98, .80);
		}
		
		public static VColor DarkViolet()
		{
			return new VColor(.80, .20, .47);
		}
	}
	
	// Gradients
	// ---------
	
	public class VGradient : VColor
	{
		public double R2 { get; set; }
		public double G2 { get; set; }
		public double B2 { get; set; }
		
		public VGradient(double r1, double g1, 
		                 double b1, double r2, 
		                 double g2, double b2)		
						 : base(r1, g1, b1)									
		{
			R2 = r2; G2 = g2; B2 = b2;
		}
		
		public static VGradient GrayToWhite()
		{
			return new 
				VGradient(0.8, 0.8, 0.8, 
				          1.0, 1.0, 1.0);			
		}	

	}
}
