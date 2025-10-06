

using System;
using System.Collections.Generic;
using System.IO;
using Avalonia;
using ProjetES.Models;

namespace ProjetES;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}

/*public class Program
{
    public static void Main(string[] args)
    {

        StrategySaveDiff save = new("C:\\Users\\atwal\\Desktop\\Reference");

        save.executeSave("C:\\Users\\atwal\\Desktop\\Source", "C:\\Users\\atwal\\Desktop\\TESTDIFF", "C:\\Users\\atwal\\Desktop\\Reference");
    }
}*/