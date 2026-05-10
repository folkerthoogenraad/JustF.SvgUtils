using System.Diagnostics.CodeAnalysis;
using System.Xml;

namespace JustF.Svg;

public static class XmlElementExtensions
{
    extension(XmlElement element)
    {
        internal string? GetAttributeOrDefault(string name)
        {
            if (!element.TryGetAttribute(name, out var s))
            {
                return null;
            }
            
            return s;
        }
        internal T? GetAttributeOrDefaultAs<T>(string name) where T: IParsable<T>
        {
            if (!element.TryGetAttributeAs<T>(name, out var t))
            {
                return default;
            }
            
            return t;
        }
        internal T? GetAttributeOrNullAs<T>(string name) where T: struct, IParsable<T>
        {
            if (!element.TryGetAttributeAs<T>(name, out var t))
            {
                return null;
            }
            
            return t;
        }
        
        internal bool TryGetAttribute(string name, [MaybeNullWhen(false)] out string attribute)
        {
            attribute = null;
            
            var node = element.GetAttributeNode(name);
            
            if(node == null) return false;
            
            attribute = node.Value;
            
            return true;
        }
        internal bool TryGetAttributeAs<T>(string name, [MaybeNullWhen(false)] out T attribute) where T: IParsable<T>
        {
            attribute = default;
            
            if (!element.TryGetAttribute(name, out var s))
            {
                return false;
            }

            if (!T.TryParse(s, null, out attribute))
            {
                return false;
            }
            
            return true;
        }
        
        internal void SetAttributeIfNotNull(string name, string? value)
        {
            if (value != null) element.SetAttribute(name, value);
        }
        
        internal void SetAttributeIfNotNull<T>(string name, T? value) where T : struct
        {
            if (value != null) element.SetAttribute(name, value.Value.ToString()!);
        }
    }
}