using JustF.Svg.Nodes;

namespace JustF.SvgUtils;

public static class SvgNodeExtensions
{
    extension(SvgNode root)
    {
        public void ReplaceFill(string fill)
        {
            foreach (var n in root.EnumerateAll())
            {
                if (n.Fill != null && n.Fill != "none")
                {
                    n.Fill = fill;
                }
            }
        }
        
        public void ReplaceStroke(string stroke)
        {
            foreach (var n in root.EnumerateAll())
            {
                if (n.Stroke != null && n.Stroke != "none")
                {
                    n.Stroke = stroke;
                }
            }
        }
    }
}