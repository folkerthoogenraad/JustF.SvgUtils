namespace JustF.Svg.Nodes;

public class SvgSymbolNode : SvgNode
{
    public SvgViewBox ViewBox { get; set; } = new SvgViewBox(0, 0, 100, 100);
    
    public override SvgNode Clone()
    {
        return CloneTo(new SvgSymbolNode()
        {
            ViewBox = ViewBox,
        });
    }
    
    public SvgRootNode ToRoot()
    {
        return CloneTo(new SvgRootNode()
        {
            ViewBox = ViewBox,
            Width = ViewBox.Width,
            Height = ViewBox.Height,
        });
    }
}