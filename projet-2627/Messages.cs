using HeroAcademy.BusinessLogic;
using System;
using System.Collections.Generic;
using System.Text;

namespace HeroAcademy.Presentation;

public static class Messages
{
    public static void Error(Exception ex)
    {
        if (ex is BusinessRuleException)
            MessageBox.Show(ex.Message, "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        else
            MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static bool Confirm(string question)
    {
        return MessageBox.Show(question, "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}