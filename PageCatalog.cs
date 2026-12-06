using System;
using System.Collections.Generic;
using GBE_Fork_Manager.Forms;

namespace GBE_Fork_Manager;

public static class PageCatalog
{
    public static IReadOnlyDictionary<string, Func<Form>> Pages { get; } = new Dictionary<string, Func<Form>>
    {
        ["Dashboard"] = () => new DashboardForm(),
        ["Game Configuration"] = () => new GameConfigurationForm(),
        ["Generator"] = () => new GeneratorForm(),
        ["Apply Changes"] = () => new ApplyChangesForm(),
        ["History"] = () => new HistoryForm(),
        ["Settings"] = () => new SettingsForm(),
        ["About"] = () => new AboutForm(),
    };
}
