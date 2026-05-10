using Spectre.Console.Cli;
using JustF.SvgUtils.Commands;

var app = new CommandApp();

app.Configure(config =>
{
    config.AddCommand<PackCommand>("pack")
        .WithDescription("Pack assets into a file");
});

return app.Run(args);