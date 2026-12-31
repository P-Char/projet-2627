using System.Text.Json;
using HeroAcademy.Models;

namespace HeroAcademy.DataAccess;

/// <summary>
/// Le fichier des disciplines. Hérite de JsonRepository (lecture, écriture sûre, erreur)
/// et offre les cinq mêmes méthodes que les autres dépôts : GetAll, GetById, Add, Update, Delete.
/// </summary>
public class DisciplineRepository : JsonRepository
{
    /// <summary>Reçoit le chemin du fichier (donné par DataStore).</summary>
    public DisciplineRepository(string path) : base(path)
    {
    }

    /// <summary>Tous les éléments du fichier. Fichier vide ou JSON invalide : InvalidDataException, fichier non modifié.</summary>
    public List<Discipline> GetAll()
    {
        try
        {
            var list = JsonSerializer.Deserialize(ReadFile(), typeof(List<Discipline>), Options) as List<Discipline>;
            if (list == null)
                throw new JsonException("The file contains “null”.");
            return list;
        }
        catch (JsonException e)
        {
            throw InvalidFile(e);   // on n'écrase jamais un fichier abîmé
        }
    }

    /// <summary>L'élément qui a cet identifiant, ou null s'il n'existe pas.</summary>
    public Discipline GetById(int id)
    {
        foreach (var element in GetAll())
        {
            if (element.Id == id)
                return element;
        }
        return null;
    }

    /// <summary>Ajoute l'élément et lui donne son identifiant : plus grand identifiant + 1 (1 si la liste est vide).</summary>
    public void Add(Discipline created)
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

    /// <summary>Remplace l'élément qui a le même identifiant. InvalidOperationException s'il n'existe plus.</summary>
    public void Update(Discipline updated)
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

    /// <summary>Supprime l'élément qui a cet identifiant (rien à faire s'il n'existe pas).</summary>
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

    /// <summary>Réécrit tout le fichier avec la liste donnée (écriture sûre de JsonRepository).</summary>
    public void Save(List<Discipline> list)
    {
        WriteFile(JsonSerializer.Serialize(list, Options));
    }
}
