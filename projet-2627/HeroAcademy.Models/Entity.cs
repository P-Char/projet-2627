namespace HeroAcademy.Models;

/// <summary>
/// Classe de base de tout ce qu'on enregistre : elle ne contient que l'identifiant.
/// Grâce à elle, on peut écrire du code qui marche pour n'importe quel élément
/// (par exemple « sélectionner dans une liste déroulante l'élément qui a tel identifiant »).
/// Elle est abstraite : on ne crée jamais une Entity seule.
/// </summary>
public abstract class Entity
{
    /// <summary>Identifiant unique, attribué par le dépôt (plus grand identifiant + 1).</summary>
    public int Id { get; set; }
}
