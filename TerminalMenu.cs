using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Mod;
using SPTarkov.Server.Core.Models.Spt.Tables;
using Range = SemanticVersioning.Range;
using Version = SemanticVersioning.Version;

namespace TerminalMenu;

public sealed class Metadata : IModMetadata
{
    public string ModGuid { get; init; } = "local.spt.terminalmenu";
    public string Name { get; init; } = "Terminal Menu";
    public string Author { get; init; } = "Codex";
    public List<string>? Contributors { get; init; }
    public Version Version { get; init; } = new("1.0.0");
    public Range SptVersion { get; init; } = new("~5.0.0");
    public bool HasPrepatcher { get; init; }
    public List<string>? Incompatibilities { get; init; }
    public Dictionary<string, Range>? ModDependencies { get; init; }
    public string? Url { get; init; }
    public string License { get; init; } = "MIT";
}

[Injectable(InjectionType.Transient, OnLoadOrder.PostLoad + 1)]
public sealed class TerminalMenuMod : IOnLoad
{
    private readonly LocationTable locations;

    public TerminalMenuMod(LocationTable locations)
    {
        this.locations = locations;
    }

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        // The two records use the same coordinates. Keep the actual raid ID
        // and its own spawn points, loot and progression rules.
        if (locations.Terminal?.Base is { } terminal)
        {
            terminal.Enabled = true;
            terminal.Locked = false;
            terminal.LockedByQuest = false;
            terminal.HiddenWhenLockedByQuest = false;

            if (locations.TerminalUi?.Base is { } placeholder)
                placeholder.Enabled = false;
        }

        return Task.CompletedTask;
    }
}
