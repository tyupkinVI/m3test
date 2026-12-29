using System;
using System.Runtime.InteropServices;
using M3BasicGame;
using M3BasicGame.Settings;

try
{
    using var game = new M3Game(GameSettings.Load());
    game.Run();
    return 0;
}
catch (SettingsException exception)
{
    Console.Error.WriteLine(exception.Message);

    // У оконного приложения нет консоли, поэтому при запуске двойным щелчком нужно окно с сообщением.
    if (OperatingSystem.IsWindows())
        NativeMethods.MessageBox(0, exception.Message, "Ошибка в настройках", NativeMethods.ErrorIcon);

    return 1;
}

internal static class NativeMethods
{
    public const uint ErrorIcon = 0x10;

    [DllImport("user32.dll", EntryPoint = "MessageBoxW", CharSet = CharSet.Unicode)]
    public static extern int MessageBox(nint window, string text, string caption, uint type);
}
