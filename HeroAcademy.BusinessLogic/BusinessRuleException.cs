using System;
using System.Collections.Generic;
using System.Text;

namespace HeroAcademy.BusinessLogic;

public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message)
    {
    }

    /// <summary>Several errors at once: one per line.</summary>
    public BusinessRuleException(List<string> errors) : base(string.Join(Environment.NewLine, errors))
    {
    }
}
