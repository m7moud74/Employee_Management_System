using Employee_Management_System.Models;
using System.ComponentModel.DataAnnotations;

namespace Employee_Management_System.validtion
{
    public class UniqueAttribute : ValidationAttribute
    {
        private readonly string _type;

        public UniqueAttribute(string type)
        {
            _type = type;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            var con = (AppDbContext)validationContext.GetService(typeof(AppDbContext));
            if (con == null)
                throw new InvalidOperationException("AppDbContext is not available from ValidationContext.");

           
            int currentId = 0;
            var instance = validationContext.ObjectInstance;
            var prop = instance.GetType().GetProperty("Id");
            if (prop != null)
            {
                var idValue = prop.GetValue(instance);
                if (idValue != null)
                    int.TryParse(idValue.ToString(), out currentId);
            }

            string newValue = value.ToString();

            if (_type.Equals("Phone", StringComparison.OrdinalIgnoreCase))
            {
                var exists = con.employees
                                .Any(e => e.PhoneNumber == newValue && e.Id != currentId);
                if (exists)
                    return new ValidationResult("Phone number must be unique");
            }
            else if (_type.Equals("Email", StringComparison.OrdinalIgnoreCase))
            {
                var exists = con.employees
                                .Any(e => e.Email == newValue && e.Id != currentId);
                if (exists)
                    return new ValidationResult("Email must be unique");
            }
            else if (_type.Equals("Department", StringComparison.OrdinalIgnoreCase))
            {
                var exists = con.departments
                                .Any(d => d.Name == newValue && d.Id != currentId);
                if (exists)
                    return new ValidationResult("Department name must be unique");
            }

            return ValidationResult.Success;
        }
    }
}
