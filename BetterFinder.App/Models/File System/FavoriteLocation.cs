using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using MauiIcons.FontAwesome.Solid;

namespace BetterFinder.App.Models;

/// <summary>
/// Represents a pinned directory in the sidebar Favorites list.
/// Implements <see cref="INotifyPropertyChanged"/> so that interaction states
/// (hover, press, drop-target) update the UI without a full rebind.
/// Transient UI state properties are excluded from JSON serialization.
/// </summary>
public sealed class FavoriteLocation : INotifyPropertyChanged
{
    private bool _isDropTarget;
    private bool _isHovered;
    private bool _isPressed;

    /// <inheritdoc/>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <summary>Gets the display label shown in the sidebar (e.g. "Home").</summary>
    public required string Name { get; init; }

    /// <summary>Gets the absolute file-system path this favorite points to.</summary>
    public required string FullPath { get; init; }

    /// <summary>
    /// Gets the icon identifier string or emoji used to select a FontAwesome icon
    /// via <see cref="AppIconMapper.GetFavoriteIcon"/>.
    /// </summary>
    public required string Glyph { get; init; }

    /// <summary>
    /// Gets the FontAwesome icon resolved from <see cref="Glyph"/>.
    /// Not persisted to JSON.
    /// </summary>
    [JsonIgnore]
    public FontAwesomeSolidIcons Icon => AppIconMapper.GetFavoriteIcon(Glyph);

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
