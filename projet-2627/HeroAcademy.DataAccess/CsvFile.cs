using System;
using System.Collections.Generic;
using System.Reflection.PortableExecutable;
using System.Text;

namespace HeroAcademy.DataAccess;

public static class CsvFile
{
    public static void Write(string path, string[] header, List<string[]> lines)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var text = new StringBuilder();
        text.AppendLine(Line(header));
        foreach (var line in lines)
        {
            text.AppendLine(Line(line));
        }
        File.WriteAllText(path, text.ToString(), new UTF8Encoding(true)); // true = with BOM
    }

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

    // A name containing ";" would break the columns: it is put between quotes.
    private static string Field(string text)
    {
        if (text.Contains(";") || text.Contains("\""))
            return "\"" + text.Replace("\"", "\"\"") + "\"";
        return text;
    }
}