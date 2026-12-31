using System.Globalization;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

/// <summary>
/// Le thème sombre et doré partagé par toutes les fenêtres, version « grimoire de sorcier » :
/// la palette de l'énoncé, plus un ciel étoilé en fond, des reflets violets et des halos magiques.
/// Contient les couleurs, les polices,
/// et Apply(control), qui habille un contrôle selon son type puis recommence avec chacun de ses enfants.
/// Chaque fenêtre appelle Theme.Apply(this); une fois, à la fin de son constructeur.
/// </summary>
public static class Theme
{
    // ---------- La palette de l'énoncé ----------
    public static readonly Color Background = Color.FromArgb(24, 22, 33);    // fond
    public static readonly Color Panel = Color.FromArgb(38, 35, 52);         // panneau
    public static readonly Color Field = Color.FromArgb(52, 48, 70);         // champ de saisie
    public static readonly Color Border = Color.FromArgb(82, 74, 108);       // bordure
    public static readonly Color Text = Color.FromArgb(236, 229, 211);       // texte
    public static readonly Color Muted = Color.FromArgb(152, 145, 168);      // texte discret
    public static readonly Color Gold = Color.FromArgb(214, 176, 82);        // or (titres, bordures)
    public static readonly Color LightGold = Color.FromArgb(246, 218, 150);  // or clair (boutons)
    public static readonly Color Warrior = Color.FromArgb(178, 58, 50);
    public static readonly Color Mage = Color.FromArgb(112, 78, 190);
    public static readonly Color Ranger = Color.FromArgb(46, 140, 88);
    public static readonly Color Cleric = Color.FromArgb(44, 128, 186);

    // ---------- Quelques nuances en plus (absentes du tableau) ----------
    public static readonly Color AlternateRow = Color.FromArgb(31, 29, 43);  // lignes alternées des grilles
    public static readonly Color Selection = Color.FromArgb(84, 60, 138);    // ligne sélectionnée (violet arcanique)
    public static readonly Color GoldDark = Color.FromArgb(100, 78, 34);     // dégradé des hauts faits obtenus
    public static readonly Color Green = Color.FromArgb(92, 178, 112);       // jauges d'endurance
    public static readonly Color Orange = Color.FromArgb(226, 146, 66);
    public static readonly Color Red = Color.FromArgb(200, 72, 60);

    // ---------- Les nuances magiques ----------
    public static readonly Color NightSky = Color.FromArgb(36, 24, 62);      // le haut du ciel étoilé
    public static readonly Color Arcane = Color.FromArgb(150, 108, 236);     // la lueur violette (halos, nébuleuse)
    public static readonly Color Mana = Color.FromArgb(86, 146, 236);        // le bleu de la mana (jauges de progression)
    public static readonly Color Starlight = Color.FromArgb(214, 222, 255);  // les étoiles
    public static readonly Color ButtonHover = Color.FromArgb(64, 48, 102);  // bouton sous la souris
    public static readonly Color ButtonPressed = Color.FromArgb(92, 68, 146);// bouton enfoncé

    // ---------- Les polices ----------
    public static readonly Font TitleFont = new Font("Palatino Linotype", 22F, FontStyle.Bold);
    public static readonly Font SectionFont = new Font("Palatino Linotype", 13F, FontStyle.Bold);
    public static readonly Font TextFont = new Font("Segoe UI", 9F);
    public static readonly Font BoldFont = new Font("Segoe UI", 9F, FontStyle.Bold);
    public static readonly Font SymbolFont = new Font("Segoe UI Symbol", 20F);

    /// <summary>La couleur d'une classe de héros (cartes du calendrier, emblème).</summary>
    public static Color ClassColor(HeroClass heroClass)
    {
        switch (heroClass)
        {
            case HeroClass.Warrior: return Warrior;
            case HeroClass.Mage: return Mage;
            case HeroClass.Ranger: return Ranger;
            default: return Cleric;
        }
    }

    /// <summary>Une version plus claire de la couleur de la classe, lisible comme texte sur fond sombre (grilles).</summary>
    public static Color ClassTextColor(HeroClass heroClass)
    {
        return ControlPaint.Light(ClassColor(heroClass), 0.6f);
    }

    /// <summary>Le symbole d'une classe de héros.</summary>
    public static string ClassSymbol(HeroClass heroClass)
    {
        switch (heroClass)
        {
            case HeroClass.Warrior: return "⚔";
            case HeroClass.Mage: return "✦";
            case HeroClass.Ranger: return "➶";
            default: return "✚";
        }
    }

    /// <summary>9.5 plutôt que 9,5 ou 9.50 : toujours un point, au plus une décimale.</summary>
    public static string Hours(decimal value)
    {
        return value.ToString("0.#", CultureInfo.InvariantCulture);
    }

    /// <summary>Habille le contrôle selon son type, puis fait de même pour chaque contrôle qu'il contient (récursion).</summary>
    public static void Apply(Control control)
    {
        // "as" donne null si le contrôle n'est pas de ce type
        var form = control as Form;
        var label = control as Label;
        var button = control as Button;
        var textBox = control as TextBox;
        var comboBox = control as ComboBox;
        var numeric = control as NumericUpDown;
        var checkBox = control as CheckBox;
        var groupBox = control as GroupBox;
        var panel = control as Panel;   // FlowLayoutPanel hérite de Panel
        var grid = control as DataGridView;
        var tile = control as HeroAcademy.Presentation.Controls.Tile;

        if (form != null)
        {
            form.BackColor = Background;
            form.ForeColor = Text;
            form.Font = TextFont;

            // Le ciel étoilé : une image à la taille de la fenêtre, refaite quand elle change de taille
            form.BackgroundImageLayout = ImageLayout.None;
            form.BackgroundImage = Painter.NightSky(form.ClientSize);
            form.Resize += Form_Resize;
        }
        else if (label != null)
        {
            ApplyLabel(label);
        }
        else if (button != null)
        {
            // Boutons : FlatStyle.Flat, fond Panneau, texte Or clair, bordure Or
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = Panel;
            button.ForeColor = LightGold;
            button.FlatAppearance.BorderColor = Gold;
            button.FlatAppearance.MouseOverBackColor = ButtonHover;   // reflet violet sous la souris
            button.FlatAppearance.MouseDownBackColor = ButtonPressed;
            button.Font = BoldFont;
            button.Cursor = Cursors.Hand;
            button.MouseDown += PlayClick;   // chaque bouton fait un clic
        }
        else if (tile != null)
        {
            tile.MouseDown += PlayClick;     // chaque tuile du menu aussi
        }
        else if (textBox != null)
        {
            textBox.BackColor = Field;
            textBox.ForeColor = Text;
            textBox.BorderStyle = BorderStyle.FixedSingle;
        }
        else if (comboBox != null)
        {
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.BackColor = Field;
            comboBox.ForeColor = Text;
        }
        else if (numeric != null)
        {
            numeric.BackColor = Field;
            numeric.ForeColor = Text;
            numeric.BorderStyle = BorderStyle.FixedSingle;
        }
        else if (checkBox != null)
        {
            checkBox.ForeColor = Text;
            checkBox.BackColor = Color.Transparent;   // on voit le ciel derrière
        }
        else if (groupBox != null)
        {
            groupBox.ForeColor = Gold;   // le titre du cadre
            groupBox.BackColor = Color.Transparent;
        }
        else if (panel != null)
        {
            panel.BackColor = Color.Transparent;   // les panneaux du tableau de la guilde laissent voir le ciel
        }
        else if (grid != null)
        {
            ApplyGrid(grid);
        }

        // Récursion : le même traitement pour chaque enfant (un GroupBox contient des labels, des champs...)
        foreach (Control child in control.Controls)
            Apply(child);
    }

    /// <summary>
    /// La fenêtre change de taille : on dessine un nouveau ciel à la bonne taille
    /// et on libère l'ancienne image (une Bitmap occupe de la mémoire).
    /// </summary>
    private static void Form_Resize(object sender, EventArgs e)
    {
        var form = (Form)sender;
        if (form.ClientSize.Width == 0 || form.ClientSize.Height == 0)
            return;   // fenêtre réduite dans la barre des tâches : rien à dessiner

        var old = form.BackgroundImage;
        form.BackgroundImage = Painter.NightSky(form.ClientSize);
        if (old != null)
            old.Dispose();
    }

    /// <summary>Branché sur le MouseDown de chaque bouton et de chaque tuile (une fois par fenêtre, par Apply).</summary>
    private static void PlayClick(object sender, MouseEventArgs e)
    {
        Sounds.Play("click");
    }

    /// <summary>Le nom du label indique son rôle : lblTitre..., lblSection..., lblSous...</summary>
    private static void ApplyLabel(Label label)
    {
        label.BackColor = Color.Transparent;

        if (label.Name.StartsWith("lblTitre"))
        {
            label.Font = TitleFont;      // Palatino 22, en or
            label.ForeColor = Gold;
        }
        else if (label.Name.StartsWith("lblSection"))
        {
            label.Font = SectionFont;    // Palatino 13, en or
            label.ForeColor = Gold;
        }
        else if (label.Name.StartsWith("lblSous"))
        {
            label.ForeColor = Muted;     // texte discret
        }
        else
        {
            label.ForeColor = Text;
        }
    }

    /// <summary>Les couleurs des grilles : en-têtes colorés, lignes alternées, sélection dorée.</summary>
    private static void ApplyGrid(DataGridView grid)
    {
        grid.BackgroundColor = Background;
        grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Border;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

        // Sans cette ligne, Windows dessine lui-même les en-têtes et ignore nos couleurs
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Panel;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Gold;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Panel;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Gold;
        grid.ColumnHeadersDefaultCellStyle.Font = BoldFont;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 30;

        grid.DefaultCellStyle.BackColor = Panel;
        grid.DefaultCellStyle.ForeColor = Text;
        grid.DefaultCellStyle.SelectionBackColor = Selection;
        grid.DefaultCellStyle.SelectionForeColor = Text;
        grid.DefaultCellStyle.Font = TextFont;
        grid.AlternatingRowsDefaultCellStyle.BackColor = AlternateRow;   // lignes alternées
        grid.RowTemplate.Height = 26;
    }
}
