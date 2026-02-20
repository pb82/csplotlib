using System;

namespace Visual.Interfaces
{
	public enum VFontStyle
	{
		Normal,
		Bold,
		Italic,
		BoldItalic,
    Underline,
    BoldUnderline,
    ItalicUnderline,
    BoldItalicUnderline
	}
	
	public enum VDirection 
	{
		Up,
		Down,
		Left,
		Right		
	}
	
	public enum VLineStyle
	{
		Solid,
		Dash,
		Dotted,
		HalfDotted
	}
	
	public enum VLabelMode
	{
		ByStep,
		ByNumber
	}
	
	public enum VPointLocation
	{
		Smaller,
		Inside,
		Greater
	}
	
	public enum VLegendPosition
	{
		Top,
		Bottom,
		Left,
		Right
	}

  public enum VMarkStyle
  {
    Circle,
    Box
  }
}
