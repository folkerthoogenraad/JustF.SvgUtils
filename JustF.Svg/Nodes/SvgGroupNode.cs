namespace JustF.Svg.Nodes;

public class SvgGroupNode : SvgNode
{
    public string XmlNamespace { get; set; } = "http://www.w3.org/2000/svg";
    public int Width { get; set; }
    public int Height { get; set; }
    
    public override SvgNode Clone()
    {
        return CloneTo(new SvgGroupNode()
        {
            XmlNamespace = XmlNamespace,
            Width = Width,
            Height = Height,
        });
    }
}