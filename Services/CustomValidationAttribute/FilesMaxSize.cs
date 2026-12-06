namespace liaqatiV10.Services.CustomValidation
{
    internal static class FileSizeValidationHelper
    {
        public static ValidationResult? ValidateSingle(IFormFile? file, int maxFileSize, string? errorMessage, string memberDisplayName, ValidationAttribute attr)
        {
            if (file == null)
            {
                return ValidationResult.Success;
            }

            if (file.Length > maxFileSize)
            {
                return new ValidationResult(errorMessage ?? attr.FormatErrorMessage(memberDisplayName));
            }

            return ValidationResult.Success;
        }
    }

    public class FilesMaxSize : ValidationAttribute
    {
        private readonly int _maxFileSize;
        private readonly string? _errormessage;
        public FilesMaxSize(int maxFileSize, string? errormessage = null)
        {
            _maxFileSize = maxFileSize;
            _errormessage = errormessage;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            return FileSizeValidationHelper.ValidateSingle(value as IFormFile, _maxFileSize, _errormessage, validationContext.DisplayName, this);
        }

        public override string FormatErrorMessage(string name)
        {
            return string.Format("{0} Maximum allowed File size is {1} bytes.", name, _maxFileSize);
        }

        public string? GetErrorMessage() => _errormessage;
    }
}
