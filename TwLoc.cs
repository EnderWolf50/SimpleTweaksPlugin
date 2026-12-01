#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using Dalamud.Plugin;

namespace SimpleTweaksPlugin;

internal static class TwLoc
{
    private static IDalamudPluginInterface? pluginInterface;
    private static IReadOnlyDictionary<string, string>? catalog;
    private static volatile bool active;

    public static void Init(IDalamudPluginInterface pluginInterface)
    {
        Dispose();
        var assembly = typeof(TwLoc).Assembly;
        var resource = assembly.GetManifestResourceNames()
            .SingleOrDefault(name => name == "SimpleTweaksPlugin.TwCatalog.zh-TW.json");
        if (resource is not null)
        {
            using var stream = assembly.GetManifestResourceStream(resource)!;
            catalog = JsonSerializer.Deserialize<Dictionary<string, string>>(stream);
        }

        TwLoc.pluginInterface = pluginInterface;
        pluginInterface.LanguageChanged += OnLanguageChanged;
        OnLanguageChanged(pluginInterface.UiLanguage);
    }

    public static void Dispose()
    {
        if (pluginInterface is not null)
            pluginInterface.LanguageChanged -= OnLanguageChanged;
        pluginInterface = null;
        active = false;
        catalog = null;
    }

    public static string T(string english)
    {
        var translations = catalog;
        if (!active || Loc.CurrentLanguage != "zh-TW" || translations is null)
            return english;

        var suffix = english.IndexOf("##", StringComparison.Ordinal);
        var key = suffix < 0 ? english : english[..suffix];
        if (key.Contains('\r'))
            key = key.Replace("\r\n", "\n").Replace('\r', '\n');
        if (key.Length == 0 || !translations.TryGetValue(key, out var translated))
            return english;

        return suffix < 0 ? translated : translated + english[suffix..];
    }

    public static string F(string englishTemplate, params object?[] args) =>
        string.Format(CultureInfo.CurrentCulture, T(englishTemplate), args);

    public static bool IsActive => active && Loc.CurrentLanguage == "zh-TW" && catalog is not null;

    // For a combo item whose text comes from a function that already translates: unchanged in English,
    // and with tw an ID that does not depend on the translation.
    public static string WithId(string shown, string id) => IsActive ? shown + "###" + id : shown;

    // Follows SimpleTweaks' own language setting, so its two string sets never mix languages.
    private static void OnLanguageChanged(string language) => active = true;
}
