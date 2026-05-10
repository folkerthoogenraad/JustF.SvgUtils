namespace JustF.Svg.Nodes;

public class SvgRootNode : SvgNode
{
    public string XmlNamespace { get; set; } = "http://www.w3.org/2000/svg";
    public string? Version { get; set; } = "1.1";
    public SvgViewBox? ViewBox { get; set; } = null;
    public float Width { get; set; }
    public float Height { get; set; }
    
    public override SvgNode Clone()
    {
        return CloneTo(new SvgRootNode()
        {
            XmlNamespace = XmlNamespace,
            Version = Version,
            ViewBox = ViewBox,
            Width = Width,
            Height = Height,
        });
    }
    
    public SvgSymbolNode ToSymbol()
    {
        return CloneTo(new SvgSymbolNode()
        {
            ViewBox = ViewBox ??  new(0, 0, 100, 100),
        });
    }
}