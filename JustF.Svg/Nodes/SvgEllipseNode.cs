namespace JustF.Svg.Nodes;

public class SvgEllipseNode : SvgNode
{
    public float CX { get; set; }
    public float CY { get; set; }
    public float RX { get; set; }
    public float RY { get; set; }
    
    public override SvgNode Clone()
    {
        return CloneTo(new SvgEllipseNode()
        {
            CX = CX,
            CY = CY,
            RX = RX,
            RY = RY,
        });
    }
}