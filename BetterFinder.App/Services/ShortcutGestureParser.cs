using BetterFinder.App.Models.Shortcuts;
using Microsoft.Maui.Controls;

namespace BetterFinder.App.Services;

/// <summary>
/// Parses and formats user-defined shortcut strings like <c>Primary+Shift+F</c>.
/// </summary>
public static class ShortcutGestureParser
{
    public static bool TryCreateKeyboardAccelerator(string? shortcutText, out KeyboardAccelerator accelerator)
    {
        accelerator = null!;

        if (!TryParse(shortcutText, out var gesture, out _))
        {
            return false;
        }

        accelerator = new KeyboardAccelerator
        {
            Key = gesture.Key,
            Modifiers = gesture.Modifiers
        };

        return true;
    }

    public static string ToDisplayText(string? shortcutText)
    {
        return TryParse(shortcutText, out var gesture, out _) ? gesture.DisplayText : "Not set";
    }

    public static bool TryNormalize(string? shortcutText, out string normalizedText, out string error)
    {
        normalizedText = string.Empty;
        error = string.Empty;

        if (!TryParse(shortcutText, out var gesture, out error))
        {
            return false;
        }

        normalizedText = gesture.StorageText;
        return true;
    }

    private static bool TryParse(string? shortcutText, out ParsedShortcut gesture, out string error)
    {
        gesture = default;
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(shortcutText))
        {
            error = "Enter a shortcut like Primary+F.";
            return false;
        }

        var parts = shortcutText
            .Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (parts.Length == 0)
        {
            error = "Enter a shortcut like Primary+F.";
            return false;
        }

        var storageModifiers = new List<string>();
        var displayModifiers = new List<string>();
        var acceleratorModifiers = KeyboardAcceleratorModifiers.None;
        var seenModifiers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string? key = null;

        foreach (var part in parts)
        {
            if (TryParseModifier(part, out var storageModifier, out var displayModifier, out var modifierFlag))
            {
                if (!seenModifiers.Add(storageModifier))
                {
                    error = $"Duplicate modifier: {displayModifier}.";
                    return false;
                }

                storageModifiers.Add(storageModifier);
                displayModifiers.Add(displayModifier);
                acceleratorModifiers |= modifierFlag;
                continue;
            }

            if (key is not null)
            {
                error = "Only one non-modifier key is allowed.";
                return false;
            }

            if (!TryNormalizeKey(part, out key))
            {
                error = $"Unsupported key: {part}.";
                return false;
            }
        }

        if (key is null)
        {
            error = "A shortcut needs a non-modifier key.";
            return false;
        }

        var orderedStorageModifiers = OrderModifiers(storageModifiers);
        var orderedDisplayModifiers = OrderDisplayModifiers(displayModifiers);
        var storageText = orderedStorageModifiers.Count == 0
            ? key
            : $"{string.Join("+", orderedStorageModifiers)}+{key}";
        var displayText = orderedDisplayModifiers.Count == 0
            ? key
            : $"{string.Join("+", orderedDisplayModifiers)}+{key}";

        gesture = new ParsedShortcut(storageText, displayText, key, acceleratorModifiers);
        return true;
    }

    private static List<string> OrderModifiers(IEnumerable<string> modifiers)
    {
        var order = new[] { "Primary", "Cmd", "Ctrl", "Shift", "Alt" };
        return modifiers
            .OrderBy(value => Array.IndexOf(order, value))
            .ToList();
    }

    private static List<string> OrderDisplayModifiers(IEnumerable<string> modifiers)
    {
        var order = new[] { PlatformPrimaryModifierName, "Cmd", "Ctrl", "Shift", "Alt" };
        return modifiers
            .OrderBy(value => Array.IndexOf(order, value))
            .ToList();
    }

    private static bool TryParseModifier(
        string token,
        out string storageModifier,
        out string displayModifier,
        out KeyboardAcceleratorModifiers modifierFlag)
    {
        storageModifier = string.Empty;
        displayModifier = string.Empty;
        modifierFlag = KeyboardAcceleratorModifiers.None;

        switch (token.Trim().ToLowerInvariant())
        {
            case "primary":
                storageModifier = "Primary";
                displayModifier = PlatformPrimaryModifierName;
                modifierFlag = PlatformPrimaryModifier;
                return true;
            case "cmd":
            case "command":
                storageModifier = "Cmd";
                displayModifier = "Cmd";
                modifierFlag = KeyboardAcceleratorModifiers.Cmd;
                return true;
            case "ctrl":
            case "control":
                storageModifier = "Ctrl";
                displayModifier = "Ctrl";
                modifierFlag = KeyboardAcceleratorModifiers.Ctrl;
                return true;
            case "alt":
            case "option":
                storageModifier = "Alt";
                displayModifier = "Alt";
                modifierFlag = KeyboardAcceleratorModifiers.Alt;
                return true;
            case "shift":
                storageModifier = "Shift";
                displayModifier = "Shift";
                modifierFlag = KeyboardAcceleratorModifiers.Shift;
                return true;
            default:
                return false;
        }
    }

    private static bool TryNormalizeKey(string token, out string normalizedKey)
    {
        normalizedKey = string.Empty;
        var trimmed = token.Trim();

        if (trimmed.Length == 1 && char.IsLetterOrDigit(trimmed[0]))
        {
            normalizedKey = trimmed.ToUpperInvariant();
            return true;
        }

        if (trimmed.Length >= 2
            && trimmed[0] is 'f' or 'F'
            && int.TryParse(trimmed[1..], out var functionKey)
            && functionKey is >= 1 and <= 12)
        {
            normalizedKey = $"F{functionKey}";
            return true;
        }

        switch (trimmed.ToLowerInvariant())
        {
            case "escape":
            case "esc":
                normalizedKey = "Escape";
                return true;
            case "enter":
            case "return":
                normalizedKey = "Enter";
                return true;
            case "space":
            case "spacebar":
                normalizedKey = "Space";
                return true;
            case "tab":
                normalizedKey = "Tab";
                return true;
            case "backspace":
                normalizedKey = "Backspace";
                return true;
            case "delete":
            case "del":
                normalizedKey = "Delete";
                return true;
            default:
                return false;
        }
    }

    private static bool IsMacLikePlatform =>
        OperatingSystem.IsMacCatalyst() || OperatingSystem.IsIOS();

    private static KeyboardAcceleratorModifiers PlatformPrimaryModifier =>
        IsMacLikePlatform ? KeyboardAcceleratorModifiers.Cmd : KeyboardAcceleratorModifiers.Ctrl;

    private static string PlatformPrimaryModifierName => IsMacLikePlatform ? "Cmd" : "Ctrl";

    private readonly record struct ParsedShortcut(
        string StorageText,
        string DisplayText,
        string Key,
        KeyboardAcceleratorModifiers Modifiers);
}
