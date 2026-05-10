using System.Globalization;
using System.Xml;
using JustF.Svg.Nodes;

namespace JustF.Svg;

public class SvgWriter(XmlDocument doc)
{
    public XmlElement? SaveNode(SvgNode node)
    {
        switch (node)
        {
            case SvgRootNode root: return SaveRoot(root);
            case SvgGroupNode group: return SaveGroup(group);
            case SvgPathNode path: return SavePath(path);
            case SvgCircleNode circle: return SaveCircle(circle);
            case SvgEllipseNode ellipse: return SaveEllipse(ellipse);
            case SvgRectangleNode rect: return SaveRectangle(rect);
            case SvgSymbolNode symbol: return SaveSymbol(symbol);
            default: return null;
        }
    }
    
    private XmlElement SaveRoot(SvgRootNode root)
    {
        var el = doc.CreateElement("svg");
        
        SaveDefaultAttributes(root, el);
        
        el.SetAttributeIfNotNull("xmlns", root.XmlNamespace);
        el.SetAttributeIfNotNull("viewBox", root.ViewBox?.ToString());
        el.SetAttributeIfNotNull("version", root.Version);
        el.SetAttribute("width", root.Width.ToString(CultureInfo.InvariantCulture));
        el.SetAttribute("height", root.Height.ToString(CultureInfo.InvariantCulture));
        
        SaveChildren(root, el);
        
        return el;
    }
    
    private XmlElement SaveGroup(SvgGroupNode group)
    {
        var el = doc.CreateElement("g");
        
        SaveDefaultAttributes(group, el);
        SaveChildren(group, el);
        
        return el;
    }
    
    private XmlElement SavePath(SvgPathNode path)
    {
        var el = doc.CreateElement("path");
        
        SaveDefaultAttributes(path, el);
        
        el.SetAttributeIfNotNull("d", path.D);
        
        SaveChildren(path, el);
        
        return el;
    }
    
    private XmlElement SaveCircle(SvgCircleNode circle)
    {
        var el = doc.CreateElement("circle");
        
        SaveDefaultAttributes(circle, el);
        
        el.SetAttribute("cx", circle.CX.ToString(CultureInfo.InvariantCulture));
        el.SetAttribute("cy", circle.CY.ToString(CultureInfo.InvariantCulture));
        el.SetAttribute("r", circle.R.ToString(CultureInfo.InvariantCulture));
        
        SaveChildren(circle, el);
        
        return el;
    }
    
    private XmlElement SaveEllipse(SvgEllipseNode ellipse)
    {
        var el = doc.CreateElement("ellipse");
        
        SaveDefaultAttributes(ellipse, el);
        
        el.SetAttribute("cx", ellipse.CX.ToString(CultureInfo.InvariantCulture));
        el.SetAttribute("cy", ellipse.CY.ToString(CultureInfo.InvariantCulture));
        el.SetAttribute("rx", ellipse.RX.ToString(CultureInfo.InvariantCulture));
        el.SetAttribute("ry", ellipse.RY.ToString(CultureInfo.InvariantCulture));
        
        SaveChildren(ellipse, el);
        
        return el;
    }
    
    private XmlElement SaveRectangle(SvgRectangleNode rect)
    {
        var el = doc.CreateElement("rect");
        
        SaveDefaultAttributes(rect, el);
        
        el.SetAttribute("x", rect.X.ToString(CultureInfo.InvariantCulture));
        el.SetAttribute("y", rect.Y.ToString(CultureInfo.InvariantCulture));
        el.SetAttribute("width", rect.Width.ToString(CultureInfo.InvariantCulture));
        el.SetAttribute("height", rect.Height.ToString(CultureInfo.InvariantCulture));
        el.SetAttributeIfNotNull("rx", rect.RX);
        el.SetAttributeIfNotNull("ry", rect.RY);
        
        SaveChildren(rect, el);
        
        return el;
    }
    
    private XmlElement SaveSymbol(SvgSymbolNode symbol)
    {
        var el = doc.CreateElement("symbol");
        
        SaveDefaultAttributes(symbol, el);
        
        el.SetAttribute("viewBox", symbol.ViewBox.ToString());
        
        SaveChildren(symbol, el);
        
        return el;
    }
    
    private void SaveDefaultAttributes(SvgNode node, XmlElement element)
    {
        element.SetAttributeIfNotNull("id", node.Id);
        
        element.SetAttributeIfNotNull("stroke", node.Stroke);
        element.SetAttributeIfNotNull("stroke-width", node.StrokeWidth);
        element.SetAttributeIfNotNull("stroke-linecap", node.StrokeLineCap);
        element.SetAttributeIfNotNull("stroke-linejoin", node.StrokeLineJoin);
        
        element.SetAttributeIfNotNull("fill", node.Fill);
        element.SetAttributeIfNotNull("fill-rule", node.FillRule);
        
        element.SetAttributeIfNotNull("transform", node.Transform);
    }
    
    private void SaveChildren(SvgNode parent, XmlElement element)
    {
        foreach (var child in parent.Children)
        {
            var node = SaveNode(child);

            if (node == null)
            {
                // TODO: handle this?
                continue;
            }
            
            element.AppendChild(node);
        }
    }
}