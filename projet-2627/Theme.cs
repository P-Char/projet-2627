using System.Globalization;
using HeroAcademy.Models;

namespace HeroAcademy.Presentation;

/// <summary>
/// The dark and gold theme shared by all the windows: the colors, the fonts,
/// and Apply(control), which dresses a control according to its type, then starts again with each of its children.
/// Each window calls Theme.Apply(this); once, at the end of its constructor.
/// </summary>
public static class Theme
{
    // ---------- The palette of the assignment ----------
    public static readonly Color Background = Color.FromArgb(24, 22, 33);
    public static readonly Color Panel = Color.FromArgb(38, 35, 52);
    public static readonly Color Field = Color.FromArgb(52, 48, 70);
    public static readonly Color Border = Color.FromArgb(82, 74, 108);
    public static readonly Color Text = Color.FromArgb(236, 229, 211);
    public static readonly Color Muted = Color.FromArgb(152, 145, 168);
    public static readonly Color Gold = Color.FromArgb(214, 176, 82);
    public static readonly Color LightGold = Color.FromArgb(246, 218, 150);
    public static readonly Color Warrior = Color.FromArgb(178, 58, 50);
    public static readonly Color Mage = Color.FromArgb(112, 78, 190);
    public static readonly Color Ranger = Color.FromArgb(46, 140, 88);
    public static readonly Color Cleric = Color.FromArgb(44, 128, 186);

    // ---------- A few extra shades (not in the table) ----------
    public static readonly Color AlternateRow = Color.FromArgb(31, 29, 43);
    public static readonly Color Selection = Color.FromArgb(122, 92, 38);
    public static readonly Color GoldDark = Color.FromArgb(100, 78, 34);
    public static readonly Color Green = Color.FromArgb(92, 178, 112);
    public static readonly Color Orange = Color.FromArgb(226, 146, 66);
    public static readonly Color Red = Color.FromArgb(200, 72, 60);

    // ---------- The fonts ----------
    public static readonly Font TitleFont = new Font("Palatino Linotype", 22F, FontStyle.Bold);
    public static readonly Font SectionFont = new Font("Palatino Linotype", 13F, FontStyle.Bold);
    public static readonly Font TextFont = new Font("Segoe UI", 9F);
    public static readonly Font BoldFont = new Font("Segoe UI", 9F, FontStyle.Bold);
    public static readonly Font SymbolFont = new Font("Segoe UI Symbol", 20F);

    /// <summary>The color of a hero class (calendar cards, emblem).</summary>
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

    /// <summary>A lighter version of the class color, readable as text on a dark background (grids).</summary>
    public static Color ClassTextColor(HeroClass heroClass)
    {
        return ControlPaint.Light(ClassColor(heroClass), 0.6f);
    }

    /// <summary>The symbol of a hero class.</summary>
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

    /// <summary>9.5 rather than 9,5 or 9.50: always a dot, at most one decimal.</summary>
    public static string Hours(decimal value)
    {
        return value.ToString("0.#", CultureInfo.InvariantCulture);
    }

    /// <summary>Dresses the control according to its type, then does the same for each control it contains.</summary>
    public static void Apply(Control control)
    {
        var form = control as Form;
        var label = control as Label;
        var button = control as Button;
        var textBox = control as TextBox;
        var comboBox = control as ComboBox;
        var numeric = control as NumericUpDown;
        var checkBox = control as CheckBox;
        var groupBox = control as GroupBox;
        var grid = control as DataGridView;

        if (form != null)
        {
            form.BackColor = Background;
            form.ForeColor = Text;
            form.Font = TextFont;
        }
        else if (label != null)
        {
            ApplyLabel(label);
        }
        else if (button != null)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.BackColor = Panel;
            button.ForeColor = LightGold;
            button.FlatAppearance.BorderColor = Gold;
            button.Font = BoldFont;
            button.Cursor = Cursors.Hand;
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
        }
        else if (groupBox != null)
        {
            groupBox.ForeColor = Gold;   // the title of the frame
        }
        else if (grid != null)
        {
            ApplyGrid(grid);
        }

        // Recursion: the same treatment for every child (a GroupBox contains labels, text boxes...)
        foreach (Control child in control.Controls)
            Apply(child);
    }

    // The name of the label tells its role: lblTitre..., lblSection..., lblSous...
    private static void ApplyLabel(Label label)
    {
        label.BackColor = Color.Transparent;

        if (label.Name.StartsWith("lblTitre"))
        {
            label.Font = TitleFont;
            label.ForeColor = Gold;
        }
        else if (label.Name.StartsWith("lblSection"))
        {
            label.Font = SectionFont;
            label.ForeColor = Gold;
        }
        else if (label.Name.StartsWith("lblSous"))
        {
            label.ForeColor = Muted;
        }
        else
        {
            label.ForeColor = Text;
        }
    }

    private static void ApplyGrid(DataGridView grid)
    {
        grid.BackgroundColor = Background;
        grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Border;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

        // Without this line, Windows draws the headers itself and ignores our colors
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
        grid.AlternatingRowsDefaultCellStyle.BackColor = AlternateRow;   // alternating rows
        grid.RowTemplate.Height = 26;
    }
}
