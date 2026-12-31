using System.Text;

namespace HeroAcademy.DataAccess;

/// <summary>
/// Écrit un fichier CSV qu'Excel ouvre correctement : séparateur ";" et UTF-8 AVEC BOM (pour les accents).
/// Utilisé par F7 (une feuille de route par mentor). La couche métier prépare les lignes,
/// cette classe ne fait que les écrire : la présentation ne touche jamais à un fichier.
/// </summary>
public static class CsvFile
{
    /// <summary>Écrit l'en-tête puis toutes les lignes. Crée le dossier s'il n'existe pas.</summary>
    public static void Write(string path, string[] header, List<string[]> lines)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var text = new StringBuilder();
        text.AppendLine(Line(header));
        foreach (var line in lines)
        {
            text.AppendLine(Line(line));
        }
        File.WriteAllText(path, text.ToString(), new UTF8Encoding(true));   // true = avec BOM
    }

    /// <summary>Assemble les valeurs d'une ligne, séparées par ";".</summary>
    private static string Line(string[] fields)
    {
        var result = "";
        for (var i = 0; i < fields.Length; i++)
        {
            if (i > 0)
                result += ";";
            result += Field(fields[i]);
        }
        return result;
    }

    /// <summary>Une valeur contenant ";" ou des guillemets casserait les colonnes : on la met entre guillemets.</summary>
    private static string Field(string text)
    {
        if (text.Contains(";") || text.Contains("\""))
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        return text;
    }
}
