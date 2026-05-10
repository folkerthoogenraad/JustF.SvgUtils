namespace JustF.Svg.Nodes;

public abstract class SvgNode
{
    private List<SvgNode> _children = new();
    
    public SvgNode? Parent { get; private set; }
    public List<SvgNode> Children => _children;

    public string? Id { get; set; }
    
    public string? Stroke { get; set; }
    public float? StrokeWidth { get; set; }
    public string? StrokeLineCap { get; set; }
    public string? StrokeLineJoin { get; set; }

    public string? Transform { get; set; }
    
    public string? Fill { get; set; }
    public string? FillRule { get; set; }

    public virtual void AddChild(SvgNode node)
    {
        if (node.Parent != null)
        {
            throw new Exception("Node is already parented to another node.");
        }
        
        node.Parent = this;
        _children.Add(node);
    }

    public abstract SvgNode Clone();
    
    protected T CloneTo<T>(T target) where T : SvgNode
    {
        target.Id = Id;
        target.Stroke = Stroke;
        target.StrokeWidth = StrokeWidth;
        target.StrokeLineCap = StrokeLineCap;
        target.StrokeLineJoin = StrokeLineJoin;
        target.Transform = Transform;
        target.Fill = Fill;
        target.FillRule = FillRule;
        
        foreach (var child in _children)
        {
            target.AddChild(child.Clone());
        }
        
        return target;
    }

    public IEnumerable<SvgNode> EnumerateAll()
    {
        yield return this;

        foreach (var child in _children)
        {
            foreach(var c in child.EnumerateAll())
            {
                yield return c;
            }
        }
    }
}