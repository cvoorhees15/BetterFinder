using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace BetterFinder.App.Models.Shortcuts;

/// <summary>
/// Editable shortcut metadata shown in the controls drawer.
/// </summary>
public sealed class ShortcutBinding : INotifyPropertyChanged
{
    private string _shortcutText;
    private string _editorText;
    private string _errorText = string.Empty;

    public ShortcutBinding(string actionId, string title, string description, string defaultShortcut, string shortcutText)
    {
        ActionId = actionId;
        Title = title;
        Description = description;
        DefaultShortcut = defaultShortcut;
        _shortcutText = shortcutText;
        _editorText = shortcutText;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string ActionId { get; }

    public string Title { get; }

    public string Description { get; }

    public string DefaultShortcut { get; }

    public string ShortcutText
    {
        get => _shortcutText;
        set
        {
            if (SetProperty(ref _shortcutText, value))
            {
                EditorText = value;
                OnPropertyChanged(nameof(DisplayShortcutText));
            }
        }
    }

    public string EditorText
    {
        get => _editorText;
        set => SetProperty(ref _editorText, value);
    }

    public string DisplayShortcutText => Services.ShortcutGestureParser.ToDisplayText(ShortcutText);

    public string ErrorText
    {
        get => _errorText;
        set
        {
            if (SetProperty(ref _errorText, value))
            {
                OnPropertyChanged(nameof(HasError));
            }
        }
    }

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorText);

    public void ResetEditor() => EditorText = ShortcutText;

    private bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(storage, value))
        {
            return false;
        }

        storage = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
