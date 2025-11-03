using CommandLine;

namespace Mma.Client.App;

public class Options
{
    [Option('p', "path", Required = false, HelpText = "Un argument contenant dossier des resources")]
    public string Path { get; set; } = string.Empty;

    [Option('r', "room", Required = true, HelpText = "le nom de la salle (par exemple : LC1).")]
    public string Room { get; set; } = string.Empty;

    [Option('c',"connectionString", Required = false, HelpText = "Connection string to the database.")]
    public string ConnectionString { get; set; } = string.Empty;

    [Option('n', "providerName", Required = false, HelpText = "Provider name for the database connection.")]
    public string ProviderName { get; set; } = string.Empty;
}
