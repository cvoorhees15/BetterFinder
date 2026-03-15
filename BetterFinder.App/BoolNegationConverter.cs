using System.Globalization;

namespace BetterFinder.App;

/// <summary>
/// XAML value converter that inverts a <see cref="bool"/> value.
/// Used to toggle visibility based on the logical negation of a binding source.
/// </summary>
public sealed class BoolNegationConverter : IValueConverter
{
    /// <summary>
    /// Converts a <see cref="bool"/> to its logical negation.
    /// </summary>
    /// <param name="value">The source boolean value.</param>
    /// <param name="targetType">The target binding type (unused).</param>
    /// <param name="parameter">An optional converter parameter (unused).</param>
    /// <param name="culture">The culture info (unused).</param>
    /// <returns><see langword="true"/> if <paramref name="value"/> is <see langword="false"/>, and vice-versa.</returns>
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && !b;

    /// <summary>
    /// Converts a <see cref="bool"/> back to its logical negation (symmetric operation).
    /// </summary>
    /// <param name="value">The target boolean value.</param>
    /// <param name="targetType">The target binding type (unused).</param>
    /// <param name="parameter">An optional converter parameter (unused).</param>
    /// <param name="culture">The culture info (unused).</param>
    /// <returns><see langword="true"/> if <paramref name="value"/> is <see langword="false"/>, and vice-versa.</returns>
    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && !b;
}
