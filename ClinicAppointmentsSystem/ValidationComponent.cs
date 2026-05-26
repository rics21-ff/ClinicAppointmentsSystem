
using System;

namespace ClinicAppointmentsSystem
{
    public class ValidationComponent
    {
        public bool ValidateInput(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }
    }
}
