using AwAUI;
using AwAUI.Desktop;
using AwAUI.Shadcn;

namespace LcdScroller;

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
            });
}
