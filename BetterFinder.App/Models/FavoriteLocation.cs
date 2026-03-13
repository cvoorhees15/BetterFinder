using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using MauiIcons.FontAwesome.Solid;

namespace BetterFinder.App.Models;

public sealed class FavoriteLocation : INotifyPropertyChanged
{
    private bool _isDropTarget;
    private bool _isHovered;
    private bool _isPressed;

    public event PropertyChangedEventHandler? PropertyChanged;

    public required string Name { get; init; }
    public required string FullPath { get; init; }
    public required string Glyph { get; init; }

    [JsonIgnore]
    public FontAwesomeSolidIcons Icon => AppIconMapper.GetFavoriteIcon(Glyph);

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
