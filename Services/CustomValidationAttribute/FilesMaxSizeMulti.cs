namespace liaqatiV10.Services.CustomValidation
{
    public class FilesMaxSizeMulti : ValidationAttribute
    {
        private readonly int _maxFileSize;
        private readonly string? _errormessage;
        public FilesMaxSizeMulti(int maxFileSize, string? errormessage = null)
        {
            _maxFileSize = maxFileSize;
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
                var result = FileSizeValidationHelper.ValidateSingle(item, _maxFileSize, _errormessage, validationContext.DisplayName, this);
                if (result != ValidationResult.Success)
                {
                    return result;
                }
            }

            return ValidationResult.Success;
        }

        public override string FormatErrorMessage(string name)
        {
            return string.Format("{0} Maximum allowed File size is {1} bytes.", name, _maxFileSize);
        }

        public string? GetErrorMessage() => _errormessage;
    }
}
