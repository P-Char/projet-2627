namespace HeroAcademy.BusinessLogic;

/// <summary>
/// Une règle de gestion n'est pas respectée. Elle HÉRITE de Exception : les fenêtres peuvent donc
/// l'attraper à part des autres erreurs (avertissement au lieu d'erreur).
/// Chaque ligne du message commence par le numéro de la règle : "R4: ...".
/// </summary>
public class BusinessRuleException : Exception
{
    /// <summary>Une seule erreur.</summary>
    public BusinessRuleException(string message) : base(message)
    {
    }

    /// <summary>Plusieurs erreurs à la fois, une par ligne : l'utilisateur voit tous ses problèmes en une fois.</summary>
    public BusinessRuleException(List<string> errors) : base(string.Join(Environment.NewLine, errors))
    {
    }
}
