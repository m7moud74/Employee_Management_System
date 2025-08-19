using System;
using System.ComponentModel.DataAnnotations;

public class NotInFutureAndNoPastAttribute : ValidationAttribute
{
    public override bool IsValid(object value)
    {
        if (value is DateTime dateValue)
        {
            return dateValue <= DateTime.Today &&dateValue.Year>2000;
        }
        return true; 
    }

    public override string FormatErrorMessage(string name)
    {
        return $"{name} cannot be a future date. and Must be greater than 2000";
    }
}
