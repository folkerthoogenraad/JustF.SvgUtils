namespace JustF.Svg;

public class CssRules
{
    public static IEnumerable<(string Property, string Value)> FromInline(string? line)
    {
        if (line == null)
        {
            yield break;
        }
        
        string[] kv = line.Split(";");

        foreach (var item in kv)
        {
            var index = item.IndexOf(':');
            
            if(index < 0) throw new FormatException($"Invalid css format '{item}'");
            
            yield return (
                    item.Substring(0, index),
                    item.Substring(index + 1)
                );
        }
    }
}