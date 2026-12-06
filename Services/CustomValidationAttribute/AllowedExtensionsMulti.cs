namespace liaqatiV10.Services.CustomValidationAttribute
{
    public class AllowedExtensionsMulti : ValidationAttribute
    {
        private readonly string[] _extensions;
        private readonly string? _errormessage;

        public AllowedExtensionsMulti(string[] extensions, string? errormessage = null)
        {
            _extensions = extensions;
            _errormessage = errormessage;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var files = value as IFormFileCollection;
            if (files == null)
            {
                return ValidationResult.Success;
            }

            foreach (var item in files)
            {
                if (!FileExtensionValidationHelper.IsAllowed(item, _extensions))
                {
                    return new ValidationResult(GetErrorMessage());
                }
            }

            return ValidationResult.Success;
        }

        public string GetErrorMessage() => _errormessage ?? "This photo extension is not allowed!";
    }
}
