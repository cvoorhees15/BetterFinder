using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace BetterFinder.App.Models;

/// <summary>
/// Represents a named search query that has been saved by the user for quick re-use.
/// Implements <see cref="INotifyPropertyChanged"/> so that interaction states
/// (hover, press, drop-target) update the UI without a full rebind.
/// Transient UI state properties are excluded from JSON serialization.
/// </summary>
public sealed class SavedSearch : INotifyPropertyChanged
{
    private bool _isDropTarget;
    private bool _isHovered;
    private bool _isPressed;

    /// <inheritdoc/>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Gets the display label shown in the sidebar (truncated to 30 characters if needed).</summary>
    public required string Name { get; init; }

    /// <summary>Gets the raw search query string to execute when this saved search is run.</summary>
    public required string Query { get; init; }

    /// <summary>Gets the <see cref="SearchMode"/> that was active when the search was saved.</summary>
    public required SearchMode Mode { get; init; }

    /// <summary>
    /// Gets or sets a value indicating whether a drag operation is currently hovering
    /// over this item and it is the active drop target.
    /// Not persisted to JSON.
    /// </summary>
    [JsonIgnore]
    public bool IsDropTarget
    {
        get => _isDropTarget;
        set
        {
            if (_isDropTarget == value)
            {
                return;
            }

            _isDropTarget = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsDropTarget)));
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether the pointer is currently over this item.
    /// Not persisted to JSON.
    /// </summary>
    [JsonIgnore]
    public bool IsHovered
    {
        get => _isHovered;
        set
        {
            if (_isHovered == value)
            {
                return;
            }

            _isHovered = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsHovered)));
        }
    }

    /// <summary>
    /// Gets or sets a value indicating whether this item is currently being pressed/tapped.
    /// Not persisted to JSON.
    /// </summary>
    [JsonIgnore]
    public bool IsPressed
    {
        get => _isPressed;
        set
        {
            if (_isPressed == value)
            {
                return;
            }

            _isPressed = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsPressed)));
        }
    }
}
