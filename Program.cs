using BarRaider.SdTools;
using System.Threading;
using System.Diagnostics;

namespace OD_YoutubeMusic_plugin;

class Program
{
    static void Main(string[] args)
    {
        int timeout = 30;
        while (!Debugger.IsAttached && timeout-- > 0)
            Thread.Sleep(1000);

        SDWrapper.Run(args);
    }
}
