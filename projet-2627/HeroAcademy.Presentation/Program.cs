using HeroAcademy.BusinessLogic;
using projet_2627;

namespace HeroAcademy.Presentation
{
    /// <summary>Le point d'entrée de l'application.</summary>
    internal static class Program
    {
        /// <summary>
        /// Crée UNE seule Academy (dossier Data à côté de l'exécutable) et la donne à la fenêtre principale,
        /// qui la transmet aux autres fenêtres. Aucune variable statique ne sert à partager les données.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Réglages de WinForms (haute résolution, police par défaut...)
            ApplicationConfiguration.Initialize();
            var academy = new Academy(Path.Combine(AppContext.BaseDirectory, "Data"));
            Application.Run(new MainForm(academy));
        }
    }
}
