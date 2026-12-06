namespace liaqatiV10.Services.CustomValidationAttribute
{
    internal static class FileExtensionValidationHelper
    {
        public static bool IsAllowed(IFormFile? file, string[] extensions)
        {
            if (file == null || string.IsNullOrWhiteSpace(file.FileName))
            {
                return false;
            }

            var extension = Path.GetExtension(file.FileName);
            return !string.IsNullOrEmpty(extension) &&
                   extensions.Contains(extension, StringComparer.OrdinalIgnoreCase);
        }
    }

    public class AllowedExtensions : ValidationAttribute
    {
        private readonly string[] _extensions;
        public AllowedExtensions(string[] extensions)
        {
            _extensions = extensions;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var file = value as IFormFile;
            if (file == null)
            {
                return ValidationResult.Success;
            }

            if (!FileExtensionValidationHelper.IsAllowed(file, _extensions))
            {
                return new ValidationResult(GetErrorMessage());
            }

            return ValidationResult.Success;
        }

        public string GetErrorMessage() => "This photo extension is not allowed!";
    }
}
