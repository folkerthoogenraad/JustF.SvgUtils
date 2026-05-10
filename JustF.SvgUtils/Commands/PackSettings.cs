using System.ComponentModel;
using Spectre.Console.Cli;

namespace JustF.SvgUtils.Commands;

public class PackSettings : CommandSettings
{
    [CommandOption("-o|--output")]
    [Description("Output file path")]
    public string Output { get; set; } = "pack.svg";

    [CommandOption("-i|--input")]
    [Description("The input folder path")]
    public string InputDirectory { get; set; } = ".";
    
    [CommandOption("--stroke")]
    public string? Stroke { get; set; } = null;

    [CommandOption("--fill")]
    public string? Fill { get; set; } = null;
    
    [CommandOption("-v|--verbose")]
    public bool Verbose { get; set; } = false;
    
    [CommandOption("--use-svg-ids")]
    [Description("Use the ids in the svg instead of the filename as id for the symbols.")]
    public bool UseSvgIds { get; set; } = false;

    [CommandOption("--html-test-output")]
    [Description("Generates an html file for displaying the icons just created. Very useful when testing.")]
    public string? OutputTestHtml { get; set; }
}