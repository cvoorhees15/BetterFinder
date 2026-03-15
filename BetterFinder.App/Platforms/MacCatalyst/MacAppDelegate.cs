using Foundation;

namespace BetterFinder.App;

/// <summary>
/// UIKit application delegate for the macOS/Mac Catalyst target.
/// Wires the MAUI host to the native UIKit application lifecycle.
/// </summary>
[Register("MacAppDelegate")]
public class MacAppDelegate : MauiUIApplicationDelegate
{
    /// <summary>
    /// Creates the MAUI application host by delegating to <see cref="MauiProgram.CreateMauiApp"/>.
    /// </summary>
    /// <returns>The fully configured <see cref="MauiApp"/>.</returns>
    protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
}
