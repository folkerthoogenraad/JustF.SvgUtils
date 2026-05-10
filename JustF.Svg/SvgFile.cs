using System.Text;
using System.Text.Json.Serialization;
using System.Xml;
using JustF.Svg.Nodes;

namespace JustF.Svg;

public class SvgFile
{
    public SvgRootNode Root { get; set; }
    
    public SvgFile(SvgRootNode node)
    {
        Root = node;
    }
    
    // ============================================================================ //
    // Serializing & saving
    // ============================================================================ //
    public void ToFile(string filename)
    {
        ToStream(File.Open(filename, FileMode.Create));
    }
    
    public void ToStream(Stream stream)
    {
        using var writer = new XmlTextWriter(stream, Encoding.UTF8);
        
        var doc = new XmlDocument();

        ToDocument(doc);
        
        doc.WriteTo(writer);
    }
    
    public void ToDocument(XmlDocument document)
    {
        var writer = new SvgWriter(document);
        
        document.AppendChild(writer.SaveNode(Root)!);
    }
    
    // ============================================================================ //
    // Parsing & loading
    // ============================================================================ //
    public static SvgFile FromXml(XmlDocument document)
    {
        var loader = new SvgLoader();
        
        var root = loader.LoadRoot(document.DocumentElement);
        
        return new SvgFile(root);
    }
    
    public static SvgFile FromStream(Stream stream)
    {
        using (stream)
        {
            var doc = new XmlDocument();
            doc.Load(stream);
            
            return FromXml(doc);
        }
    }

    public static SvgFile FromFile(string file)
    {
        return FromStream(File.OpenRead(file));
    }
}