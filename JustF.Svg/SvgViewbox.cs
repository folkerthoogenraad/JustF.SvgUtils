using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace JustF.Svg;

public record SvgViewBox(float X, float Y, float Width, float Height) : IParsable<SvgViewBox>
{
    public static SvgViewBox Parse(string s, IFormatProvider? provider)
    {
        if (TryParse(s, provider, out var result))
            return result;

        throw new FormatException($"Invalid SVG viewBox: '{s}'");
    }

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, [MaybeNullWhen(false)] out SvgViewBox result)
    {
        result = null;

        if (string.IsNullOrWhiteSpace(s))
            return false;

        // SVG allows both spaces and commas as separators
        var parts = s.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length != 4)
            return false;

        provider ??= CultureInfo.InvariantCulture;

        if (!float.TryParse(parts[0], NumberStyles.Float, provider, out var x)) return false;
        if (!float.TryParse(parts[1], NumberStyles.Float, provider, out var y)) return false;
        if (!float.TryParse(parts[2], NumberStyles.Float, provider, out var width)) return false;
        if (!float.TryParse(parts[3], NumberStyles.Float, provider, out var height)) return false;

        result = new SvgViewBox(x, y, width, height);
        return true;
    }

    public override string ToString()
    {
        return $"{X} {Y} {Width} {Height}";
    }
}