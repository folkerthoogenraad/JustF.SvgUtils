namespace JustF.Svg.Nodes;

public class SvgCircleNode : SvgNode
{
    public float CX { get; set; }
    public float CY { get; set; }
    public float R { get; set; }
    
    public override SvgNode Clone()
    {
        return CloneTo(new SvgCircleNode()
        {
            CX = CX,
            CY = CY,
            R = R,
        });
    }
}