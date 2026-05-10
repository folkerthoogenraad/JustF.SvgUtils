namespace JustF.Svg.Nodes;

public class SvgPathNode : SvgNode
{
    public string? D { get; set; }
    
    public override SvgNode Clone()
    {
        return CloneTo(new SvgPathNode()
        {
            D = D,
        });
    }
}