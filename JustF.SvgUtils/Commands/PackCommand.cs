using JustF.Svg;
using JustF.Svg.Nodes;
using Spectre.Console;
using Spectre.Console.Cli;

namespace JustF.SvgUtils.Commands;

public class PackCommand : Command<PackSettings>
{
    protected override int Execute(CommandContext context, PackSettings settings, CancellationToken cancellationToken)
    {
        var symbols = GetSvgFiles().Select(file =>
        {
            var svg = SvgFile.FromFile(file);

            if (!settings.UseSvgIds)
            {
                svg.Root.Id = Path.GetFileNameWithoutExtension(file);
            }
            
            return svg.Root.ToSymbol();
        }).ToList();
        
        var root = new SvgRootNode();

        foreach (var symbol in symbols)
        {
            root.AddChild(symbol);
        }

        if (settings.Fill != null)
        {
            foreach (var n in root.EnumerateAll())
            {
                if (n.Fill != null && n.Fill != "none")
                {
                    n.Fill = settings.Fill;
                }
            }
        }
        
        if (settings.Stroke != null)
        {
            foreach (var n in root.EnumerateAll())
            {
                if (n.Stroke != null && n.Stroke != "none")
                {
                    n.Stroke = settings.Stroke;
                }
            }
        }
        
        var file = new SvgFile(root);
        
        file.ToFile(settings.Output);
        
        OutputHtml(settings, symbols);
        
        return 0;
    }

    public void OutputHtml(PackSettings settings, IEnumerable<SvgSymbolNode> symbols)
    {
        if(settings.OutputTestHtml == null) return;
        
        var assembly = typeof(PackCommand).Assembly;
        var resourceStream = assembly.GetManifestResourceStream("JustF.SvgUtils.index-template.html");
        
        if(resourceStream == null) throw new Exception("This shouldn't happen, the index template is missing.");
        
        using var reader = new StreamReader(resourceStream);
        
        var text = reader.ReadToEnd();
        
        var relativeFileName = Path.GetRelativePath(Path.GetDirectoryName(Path.GetFullPath(settings.OutputTestHtml))!, Path.GetFullPath(settings.Output));
        
        text = text.Replace("{{icon-file-path}}", relativeFileName);
        text = text.Replace("{{icon-options}}", string.Join(",", symbols.Select(x => x.Id)));
        
        File.WriteAllText(settings.OutputTestHtml, text);
    }

    public IEnumerable<string> GetSvgFiles()
    {
        foreach (var file in Directory.EnumerateFiles(".", "*.svg"))
        {
            yield return file;
        }
    }
}