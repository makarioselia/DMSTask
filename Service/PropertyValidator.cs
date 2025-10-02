using Model;

namespace Service
{
    public class PropertyValidator
    {
        public static bool Validate(DeviceProperty property, string value, out string errorMessage)
        {
            errorMessage = null;

            if (property == null)
            {
                errorMessage = "Property is null.";
                return false;
            }

            // Required check
            if (property.IsRequired && string.IsNullOrWhiteSpace(value))
            {
                errorMessage = $"Property '{property.Name}' is required.";
                return false;
            }

            // لو مش Required ومش مدخل قيمة خلاص مفيش مشكلة
            if (string.IsNullOrWhiteSpace(value))
                return true;

            try
            {
                switch (property.Type)
                {
                    case DevicePropertyType.String:
                        return true; // أي نص يمشي

                    case DevicePropertyType.Int:
                        if (!int.TryParse(value, out _))
                        {
                            errorMessage = $"Property '{property.Name}' must be an integer.";
                            return false;
                        }
                        return true;

                    case DevicePropertyType.Bool:
                        if (!bool.TryParse(value, out _))
                        {
                            errorMessage = $"Property '{property.Name}' must be true/false.";
                            return false;
                        }
                        return true;

                    case DevicePropertyType.Date:
                        if (!DateTime.TryParse(value, out _))
                        {
                            errorMessage = $"Property '{property.Name}' must be a valid date.";
                            return false;
                        }
                        return true;

                    default:
                        errorMessage = $"Unknown property type for '{property.Name}'.";
                        return false;
                }
            }
            catch (Exception ex)
            {
                errorMessage = $"Validation failed for '{property.Name}': {ex.Message}";
                return false;
            }
        }
    }
}
