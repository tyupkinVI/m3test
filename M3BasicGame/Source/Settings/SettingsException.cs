using System;

namespace M3BasicGame.Settings;

public sealed class SettingsException : Exception
{
    public SettingsException(string message, Exception? innerException = null) : base(message, innerException)
    {
    }

    public static void Require(bool condition, string message)
    {
        if (!condition)
            throw new SettingsException(message);
    }
}
