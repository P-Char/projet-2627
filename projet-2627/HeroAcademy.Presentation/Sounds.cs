using System.Runtime.InteropServices;
using System.Text;

namespace HeroAcademy.Presentation;

/// <summary>
/// Lecteur audio basé sur MCI, le lecteur multimédia de Windows (winmm.dll).
/// Avantage sur SoundPlayer : plusieurs sons en même temps (musique + clics).
/// Chaque son est ouvert une fois sous un petit nom (alias), puis joué avec ce nom.
/// </summary>
public static class Sounds
{
    // La fonction de Windows qui reçoit les commandes MCI ("open", "play", "pause"...)
    [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
    private static extern int mciSendString(string command, StringBuilder answer, int size, IntPtr window);

    // L'état du bouton « ♪ Sound » : c'est un réglage du lecteur, pas une donnée de l'académie
    private static bool _muted;

    /// <summary>Vrai quand le son est coupé.</summary>
    public static bool IsMuted
    {
        get { return _muted; }
    }

    /// <summary>Ouvre un fichier du dossier "sounds" (à côté de l'exécutable) sous un petit nom.</summary>
    public static void Load(string name, string file)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "sounds", file);
        Send("open \"" + path + "\" type mpegvideo alias " + name);
    }

    /// <summary>Joue un effet depuis le début (clic, succès, fanfare). Rien quand le son est coupé.</summary>
    public static void Play(string name)
    {
        if (_muted)
            return;
        Send("play " + name + " from 0");
    }

    /// <summary>Lance la musique d'ambiance, en boucle.</summary>
    public static void StartMusic()
    {
        if (_muted)
            return;
        Send("play music repeat");
    }

    /// <summary>Bouton « ♪ Sound » : coupe la musique et les effets, ou les rétablit.</summary>
    public static void Toggle()
    {
        _muted = !_muted;
        if (_muted)
            Send("pause music");
        else
            Send("play music repeat");
    }

    /// <summary>Règle le volume d'un son, de 0 à 1000.</summary>
    public static void Volume(string name, int volume)
    {
        Send("set audio " + name + " volume to " + volume);
    }

    /// <summary>Ferme tous les sons (à la fermeture du menu principal).</summary>
    public static void CloseAll()
    {
        Send("close all");
    }

    /// <summary>
    /// Envoie une commande à MCI. Pas de son (pas de haut-parleur, fichier absent...) :
    /// MCI renvoie un code d'erreur et l'application continue sans planter.
    /// </summary>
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
