using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
using JustF.Svg.Nodes;

namespace JustF.Svg;

public class SvgLoader
{
    public SvgNode? LoadNode(XmlElement element)
    {
        switch (element.Name)
        {
            case "svg": return LoadRoot(element);
            case "g": return LoadGroup(element);
            case "path": return LoadPath(element);
            
            case "circle": return LoadCircle(element);
            case "ellipse": return LoadEllipse(element);
            case "rect": return LoadRectangle(element);

            case "symbol": return LoadSymbol(element);
            
            default:
                return null;
        }
    }
    
    public SvgGroupNode LoadGroup(XmlElement? element)
    {
        if (element == null || element.Name != "g")
        {
            InvalidElement(element, "g");
        }
        
        var group = new SvgGroupNode();
        
        LoadDefaultAttributes(group, element);
        LoadChildren(group, element);
        
        return group;
    }
    
    public SvgPathNode LoadPath(XmlElement? element)
    {
        if (element == null || element.Name != "path")
        {
            InvalidElement(element, "path");
        }
        
        var path = new SvgPathNode();
        
        LoadDefaultAttributes(path, element);
        LoadChildren(path, element);
        
        path.D = element.GetAttributeOrDefault("d");
        
        return path;
    }
    
    public SvgCircleNode LoadCircle(XmlElement? element)
    {
        if (element == null || element.Name != "circle")
        {
            InvalidElement(element, "circle");
        }
        
        var circle = new SvgCircleNode();
        
        LoadDefaultAttributes(circle, element);
        LoadChildren(circle, element);
        
        circle.CX = element.GetAttributeOrDefaultAs<float>("cx");
        circle.CY = element.GetAttributeOrDefaultAs<float>("cy");
        circle.R = element.GetAttributeOrDefaultAs<float>("r");
        
        return circle;
    }
    
    public SvgEllipseNode LoadEllipse(XmlElement? element)
    {
        if (element == null || element.Name != "ellipse")
        {
            InvalidElement(element, "ellipse");
        }
        
        var ellipse = new SvgEllipseNode();
        
        LoadDefaultAttributes(ellipse, element);
        LoadChildren(ellipse, element);
        
        ellipse.CX = element.GetAttributeOrDefaultAs<float>("cx");
        ellipse.CY = element.GetAttributeOrDefaultAs<float>("cy");
        ellipse.RX = element.GetAttributeOrDefaultAs<float>("rx");
        ellipse.RY = element.GetAttributeOrDefaultAs<float>("ry");
        
        return ellipse;
    }
    
    public SvgRectangleNode LoadRectangle(XmlElement? element)
    {
        if (element == null || element.Name != "rect")
        {
            InvalidElement(element, "rect");
        }
        
        var rect = new SvgRectangleNode();
        
        LoadDefaultAttributes(rect, element);
        LoadChildren(rect, element);
        
        rect.X = element.GetAttributeOrDefaultAs<float>("x");
        rect.Y = element.GetAttributeOrDefaultAs<float>("y");
        rect.Width = element.GetAttributeOrDefaultAs<float>("width");
        rect.Height = element.GetAttributeOrDefaultAs<float>("height");
        rect.RX = element.GetAttributeOrNullAs<float>("rx");
        rect.RY = element.GetAttributeOrNullAs<float>("ry");
        
        return rect;
    }

    public SvgRootNode LoadRoot(XmlElement? element)
    {
        if (element == null || element.Name != "svg")
        {
            InvalidElement(element, "svg");
        }
        
        var root = new SvgRootNode();
        
        LoadDefaultAttributes(root, element);
        LoadChildren(root, element);
        
        root.ViewBox = element.GetAttributeOrDefaultAs<SvgViewBox>("viewBox");
        root.Version = element.GetAttributeOrDefault("version") ?? "1.1";
        root.Width = element.GetAttributeOrDefaultAs<float>("width");
        root.Height = element.GetAttributeOrDefaultAs<float>("height");

        return root;
    }

    public SvgSymbolNode LoadSymbol(XmlElement? element)
    {
        if (element == null || element.Name != "symbol")
        {
            InvalidElement(element, "symbol");
        }
        
        var symbol = new SvgSymbolNode();
        
        LoadDefaultAttributes(symbol, element);
        LoadChildren(symbol, element);
        
        symbol.ViewBox = element.GetAttributeOrDefaultAs<SvgViewBox>("viewBox") ?? new SvgViewBox(0, 0, 100, 100);

        return symbol;
    }

    private void LoadDefaultAttributes(SvgNode node, XmlElement element)
    {
        node.Id = element.GetAttributeOrDefault("id");
        
        node.Stroke = element.GetAttributeOrDefault("stroke");
        node.StrokeWidth = element.GetAttributeOrNullAs<float>("stroke-width");
        node.StrokeLineCap = element.GetAttributeOrDefault("stroke-linecap");
        node.StrokeLineJoin = element.GetAttributeOrDefault("stroke-linejoin");
        
        node.Fill = element.GetAttributeOrDefault("fill");
        node.FillRule = element.GetAttributeOrDefault("fill-rule");
        
        node.Transform = element.GetAttributeOrDefault("transform");
        
        foreach (var style in CssRules.FromInline(element.GetAttributeOrDefault("style")))
        {
            switch (style.Property)
            {
                case "fill": node.Fill = style.Value; break;
                case "stroke": node.Stroke = style.Value; break;
                case "stroke-width": node.StrokeWidth = float.Parse(style.Value); break;
                case "stroke-linecap": node.StrokeLineCap = style.Value; break;
                case "stroke-linejoin": node.StrokeLineJoin = style.Value; break;
                default:
                    Console.WriteLine($"Unknown style: '{style.Property}'");
                    continue;
            }
        }
    }
    
    private void LoadChildren(SvgNode parent, XmlElement element)
    {
        foreach (XmlElement child in element.ChildNodes)
        {
            var node = LoadNode(child);

            if (node == null)
            {
                // TODO: Do something with this?
                continue;
            }
            
            parent.AddChild(node);
        }
    }

    [DoesNotReturn]
    private static void InvalidElement(XmlElement? element, string expected)
    {
        if (element == null)
        {
            throw new FormatException($"Expected element of type '{expected}', got nothing instead.");
        }
        
        throw new FormatException($"Expected element of type '{expected}', got '{element.Name}' instead.");
    }
}