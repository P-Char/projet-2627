using HeroAcademy.BusinessLogic;

namespace HeroAcademy.Presentation;

/// <summary>Les boîtes de message, écrites UNE seule fois pour toutes les fenêtres.</summary>
public static class Messages
{
    /// <summary>Une règle non respectée donne un avertissement, toute autre exception une erreur.</summary>
    public static void Error(Exception ex)
    {
        if (ex is BusinessRuleException)
            MessageBox.Show(ex.Message, "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        else
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    /// <summary>Pose une question Oui / Non (avant une suppression). Renvoie vrai si l'utilisateur répond Oui.</summary>
    public static bool Confirm(string question)
    {
        return MessageBox.Show(question, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}
