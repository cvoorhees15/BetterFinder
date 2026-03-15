using ObjCRuntime;
using UIKit;

namespace BetterFinder.App;

/// <summary>
/// macOS/Mac Catalyst application entry point.
/// Bootstraps the UIKit run loop and delegates to <see cref="MacAppDelegate"/>.
/// </summary>
public class MacApp
{
    /// <summary>
    /// Application entry point for the macOS/Catalyst target.
    /// Starts the UIKit main run loop using <see cref="MacAppDelegate"/> as the app delegate.
    /// </summary>
    /// <param name="args">Command-line arguments passed by the OS.</param>
    static void Main(string[] args)
    {
        UIApplication.Main(args, null, typeof(MacAppDelegate));
    }
}
