namespace JustF.Svg.Nodes;

public class SvgRectangleNode : SvgNode
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Width { get; set; }
    public float Height { get; set; }
    public float? RX { get; set; }
    public float? RY { get; set; }
    
    public override SvgNode Clone()
    {
        return CloneTo(new SvgRectangleNode()
        {
            X = X,
            Y = Y,
            Width = Width,
            Height = Height,
            RX = RX,
            RY = RY,
        });
    }
}