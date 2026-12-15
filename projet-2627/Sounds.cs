using HeroAcademy.Presentation;
using System.Runtime.InteropServices;
using System.Text;

namespace HeroAcademy.Presentation;

/// <summary>
/// Audio player based on MCI, the Windows media player (winmm.dll).
/// Advantage over SoundPlayer: several sounds at the same time (music + clicks).
/// Each sound is opened once under a short name (alias), then played by that name.
/// </summary>
public static class Sounds
{
    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    private static extern int mciSendString(string command, StringBuilder answer, int size, IntPtr window);

    public static void Load(string name, string file)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "sounds", file);
        Send("open \"" + path + "\" type mpegvideo alias " + name);
    }

    public static void Play(string name)
    {
        Send("play " + name + " from 0");
    }

    public static void Loop(string name)
    {
        Send("play " + name + " repeat");
    }

    public static void Pause(string name)
    {
        Send("pause " + name);
    }

    /// <summary>Volume from 0 to 1000.</summary>
    public static void Volume(string name, int volume)
    {
        Send("set audio " + name + " volume to " + volume);
    }

    public static void CloseAll()
    {
        Send("close all");
    }



    // No sound (no speaker, missing file...): carry on silently.
    private static void Send(string command)
    {
        try
        {
            mciSendString(command, null, 0, IntPtr.Zero);
        }
        catch (Exception ex)
        {
            Messages.Error(ex);
        }
    }
}
