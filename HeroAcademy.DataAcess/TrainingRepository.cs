using HeroAcademy.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace HeroAcademy.DataAcess;

public class TrainingRepository : JsonRepository
{
    public TrainingRepository(string path) : base(path)
    {
    }

    public List<Training> GetAll()
    {
        try
        {
            var list = JsonSerializer.Deserialize(ReadFile(), typeof(List<Training>), Options) as List<Training>;
            if (list == null)
                throw new JsonException("The file contains “null”.");
            return list;
        }
        catch (JsonException e)
        {
            throw InvalidFile(e);
        }
    }

    public Training GetById(int id)
    {
        foreach (var element in GetAll())
        {
            if (element.Id == id)
                return element;
        }
        return null;
    }

    public void Add(Training created)
    {
        var list = GetAll();
        var largest = 0;
        foreach (var element in list)
        {
            if (element.Id > largest)
                largest = element.Id;
        }
        created.Id = largest + 1;
        list.Add(created);
        Save(list);
    }

    public void Update(Training updated)
    {
        var list = GetAll();
        for (var i = 0; i < list.Count; i++)
        {
            if (list[i].Id == updated.Id)
            {
                list[i] = updated;
                Save(list);
                return;
            }
        }
        throw new InvalidOperationException("Discipline #" + updated.Id + " does not exist.");
    }

    public void Delete(int id)
    {
        var list = GetAll();
        for (var i = 0; i < list.Count; i++)
        {
            if (list[i].Id == id)
            {
                list.RemoveAt(i);
                break;
            }
        }
        Save(list);
    }

    public void Save(List<Training> list)
    {
        WriteFile(JsonSerializer.Serialize(list, Options));
    }
}