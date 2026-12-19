using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HeroAcademy.DataAccess;

public abstract class JsonRepository
{
    protected static readonly JsonSerializerOptions Options = new JsonSerializerOptions
    {
        WriteIndented = true,                                   // readble file
        IgnoreReadOnlyProperties = true,                        // computed properties are not saved
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,  // accented characters stay readable
        Converters = { new JsonStringEnumConverter() }          // "Tuesday" rather than 1
    };

    private readonly string _path;

    protected JsonRepository(string path)
    {
        _path = path;
    }

    protected string ReadFile()
    {
        if (!File.Exists(_path))
            WriteFile("[]");
        return File.ReadAllText(_path);
    }

    protected void WriteFile(string json)
    {
        var temp = _path + ".temp";
        File.WriteAllText(temp, json);
        File.Move(temp, _path, true);
    }

    protected InvalidDataException InvalidFile(Exception cause)
    {
        return new InvalidDataException("The file " + _path + " is corrupted. It has not been modified.", cause);
    }
}