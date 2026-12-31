using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HeroAcademy.DataAccess;

/// <summary>
/// Classe de base des dépôts : tout ce qui concerne LE FICHIER (options JSON, lecture, écriture sûre, erreur).
/// Elle est abstraite (on ne crée jamais un JsonRepository seul) et ses membres sont protected :
/// seules les classes qui en héritent peuvent les utiliser.
/// </summary>
public abstract class JsonRepository
{
    /// <summary>Les options de sérialisation, communes à tous les fichiers.</summary>
    protected static readonly JsonSerializerOptions Options = new JsonSerializerOptions
    {
        WriteIndented = true,                                   // fichier lisible
        IgnoreReadOnlyProperties = true,                        // les propriétés calculées ne sont pas enregistrées
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,  // les caractères accentués restent lisibles
        Converters = { new JsonStringEnumConverter() }          // "Tuesday" plutôt que 1
    };

    // Chemin complet du fichier JSON de ce dépôt
    private readonly string _path;

    /// <summary>Mémorise le chemin du fichier. C'est DataStore qui le donne.</summary>
    protected JsonRepository(string path)
    {
        _path = path;
    }

    /// <summary>Le texte du fichier. S'il n'existe pas, il est d'abord créé avec une liste vide ("[]").</summary>
    protected string ReadFile()
    {
        if (!File.Exists(_path))
            WriteFile("[]");
        return File.ReadAllText(_path);
    }

    /// <summary>
    /// Écriture sûre : on écrit d'abord dans fichier.json.tmp, puis on remplace l'original.
    /// Un plantage pendant l'écriture ne détruit donc jamais les données.
    /// </summary>
    protected void WriteFile(string json)
    {
        var temp = _path + ".tmp";
        File.WriteAllText(temp, json);
        File.Move(temp, _path, true);   // true : remplace le fichier s'il existe
    }

    /// <summary>
    /// L'erreur à lever quand le fichier est illisible (vide, JSON invalide...).
    /// Le message donne le chemin du fichier, et le fichier n'est PAS écrasé.
    /// </summary>
    protected InvalidDataException InvalidFile(Exception cause)
    {
        return new InvalidDataException("The file " + _path + " is corrupted. It has not been modified.", cause);
    }
}
