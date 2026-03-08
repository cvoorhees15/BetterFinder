using ObjCRuntime;
using UIKit;

namespace BetterFinder.App;

public class MacApp
{
    static void Main(string[] args)
    {
        UIApplication.Main(args, null, typeof(MacAppDelegate));
    }
}
