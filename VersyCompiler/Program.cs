using System.Globalization;

using Spectre.Console.Cli;
using Versy.LSP;

namespace Versy;

class Program {

    public static string VersyVersion = "Version: 0.0.1\nMade by M4nd3l";

    public static async Task Main (string[] args) {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        if (args.Length > 0 && args[0].Equals("lsp", StringComparison.OrdinalIgnoreCase)) {
            VersyLSP versyLsp = new();
            await versyLsp.run();
            return;
        }
        
        CultureInfo culture = new CultureInfo("en-US");
        CultureInfo.DefaultThreadCurrentCulture   = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        
        var app = new CommandApp<VVCommand>();
        app.Configure(config => {
            config.SetApplicationName("versy");
            config.AddExample("script.vv", "output.exe");
            config.ValidateExamples();
            config.CaseSensitivity(CaseSensitivity.None);
            config.SetApplicationVersion(VersyVersion);
        });
        app.Run(args);
    }
}