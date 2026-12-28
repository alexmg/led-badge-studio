using System.IO;
using System.Reflection;
using AwAUI;
using AwAUI.Desktop;
using AwAUI.Graphics;
using AwAUI.Imaging;
using AwAUI.Shadcn;

namespace LedBadgeStudio;

public static class Program
{
    public static int Main(string[] args) =>
        AwAppBuilder.Create()
#if DEBUG
            .UseDevToolsPanel()
#endif
            .UseShadcnTheme()
            .Run<MainPage>(args, window =>
            {
                window.Title = "LED Badge Studio — 7×24";
                window.Size = new Size(1100, 940);
                window.MinWidth = 960;
                window.MinHeight = 760;
                window.Icon = LoadWindowIcon();
            });

    private static Bitmap? LoadWindowIcon()
    {
        try
        {
            using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("LedBadgeStudio.Assets.app.png");
            if (stream is null)
                return null;

            using var ms = new MemoryStream();
            stream.CopyTo(ms);
            return PngCodec.Decode(ms.ToArray());
        }
        catch
        {
            return null;
        }
    }
}
