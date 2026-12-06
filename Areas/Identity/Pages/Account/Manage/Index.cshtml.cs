#nullable disable

using liaqatiV10.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace liaqatiV10.Areas.Identity.Pages.Account.Manage
{
    public class IndexModel : PageModel
    {
        // حدود آمنة لصورة البروفايل
        private static readonly string[] AllowedPhotoExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
        private const long MaxPhotoBytes = 4 * 1024 * 1024; // 4 MB

        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IFormFileMang _formFileMang;

        public IndexModel(UserManager<User> userManager, SignInManager<User> signInManager, IFormFileMang formFileMang)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _formFileMang = formFileMang;
        }

        public string Email { get; set; }

        /// <summary>معرّف المستخدم — يُستخدم لفتح بروفايل الخبير العام (إن كان الحساب خبيراً).</summary>
        public string UserId { get; set; }

        public bool IsExpert { get; set; }

        public string CurrentPhoto { get; set; }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "الاسم الأول مطلوب")]
            [StringLength(50, MinimumLength = 2, ErrorMessage = "الاسم الأول يجب أن يكون بين حرفين و50 حرفاً")]
            [Display(Name = "الاسم الأول")]
            public string Fname { get; set; }

            [Required(ErrorMessage = "اسم العائلة مطلوب")]
            [StringLength(50, MinimumLength = 2, ErrorMessage = "اسم العائلة يجب أن يكون بين حرفين و50 حرفاً")]
            [Display(Name = "اسم العائلة")]
            public string Lname { get; set; }

            [Phone(ErrorMessage = "أدخل رقم هاتف صحيحاً")]
            [RegularExpression(@"^(\+?\d{10,15})?$", ErrorMessage = "رقم الهاتف يجب أن يكون من 10 إلى 15 رقماً")]
            [Display(Name = "رقم الهاتف")]
            public string PhoneNumber { get; set; }

            [Range(80, 250, ErrorMessage = "أدخل طولاً بين 80 و250 سم")]
            [Display(Name = "الطول (سم)")]
            public int? Height { get; set; }

            [Range(20, 400, ErrorMessage = "أدخل وزناً بين 20 و400 كغم")]
            [Display(Name = "الوزن (كغم)")]
            public int? Wieght { get; set; }

            [DataType(DataType.Date)]
            [Display(Name = "تاريخ الميلاد")]
            public DateTime? DateOfBirth { get; set; }

            [StringLength(200, ErrorMessage = "العنوان لا يزيد عن 200 حرف")]
            [Display(Name = "العنوان")]
            public string Address { get; set; }

            // ── بيانات الخبير (تظهر في البروفايل العام) ──

            [StringLength(60, MinimumLength = 2, ErrorMessage = "التخصص يجب أن يكون بين حرفين و60 حرفاً")]
            [Display(Name = "التخصص")]
            public string Specialization { get; set; }

            [Range(0, 60, ErrorMessage = "أدخل سنوات خبرة بين 0 و60")]
            [Display(Name = "سنوات الخبرة")]
            public int? ExpYears { get; set; }

            [Display(Name = "صورة البروفايل")]
            public IFormFile PhotoFile { get; set; }

            /// <summary>بصمة النسخة (ConcurrencyStamp) لمنع الكتابة فوق تعديلات جلسة أخرى.</summary>
            public string OriginalStamp { get; set; }

            [Display(Name = "إزالة الصورة الحالية")]
            public bool RemovePhoto { get; set; }

            [StringLength(200, ErrorMessage = "الرابط لا يزيد عن 200 حرف")]
            [Display(Name = "رابط واتساب")]
            public string WhatsApp { get; set; }

            [StringLength(200, ErrorMessage = "الرابط لا يزيد عن 200 حرف")]
            [Display(Name = "رابط إنستغرام")]
            public string Instagram { get; set; }

            [StringLength(200, ErrorMessage = "الرابط لا يزيد عن 200 حرف")]
            [Display(Name = "رابط تويتر (X)")]
            public string Twitter { get; set; }
        }

        private void Load(User user)
        {
            Email = user.Email;
            UserId = user.Id;
            IsExpert = false; // تُحدَّد من قاعدة البيانات عبر HasExpertClaimAsync
            CurrentPhoto = user.Photo;
            Input = new InputModel
            {
                Fname = user.Fname,
                Lname = user.Lname,
                PhoneNumber = user.PhoneNumber,
                Height = user.Height,
                Wieght = user.Wieght,
                DateOfBirth = user.DateOfBirth,
                Address = user.Address,
                Specialization = user.Specialization,
                ExpYears = user.Exp_Years,
                WhatsApp = user.WhatsApp,
                Instagram = user.Instagram,
                Twitter = user.Twitter,
                OriginalStamp = user.ConcurrencyStamp
            };
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            Load(user);
            IsExpert = await HasExpertClaimAsync(user);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Challenge();
            }

            IsExpert = false; // تُحدَّد من قاعدة البيانات عبر HasExpertClaimAsync
            Email = user.Email;
            UserId = user.Id;
            CurrentPhoto = user.Photo;

            IsExpert = await HasExpertClaimAsync(user);

            if (Input is null)
            {
                Input = new InputModel();
            }

            // منع الكتابة فوق تعديلات نافذة/جهاز آخر بصمت، مع تحديث البصمة للمحاولة التالية
            if (!string.IsNullOrEmpty(Input.OriginalStamp) &&
                !string.Equals(Input.OriginalStamp, user.ConcurrencyStamp, StringComparison.Ordinal))
            {
                ModelState.AddModelError(string.Empty, "تم تعديل بياناتك من نافذة أو جهاز آخر. راجع الحقول ثم احفظ مجدداً.");
                ModelState.Remove("Input.OriginalStamp");
                Input.OriginalStamp = user.ConcurrencyStamp;
                return Page();
            }

            if (Input.DateOfBirth is DateTime dob && (dob.Date > DateTime.Today || dob.Year < 1900))
            {
                ModelState.AddModelError(nameof(Input.DateOfBirth), "تاريخ الميلاد غير صحيح.");
            }

            if (IsExpert && string.IsNullOrWhiteSpace(Input.Specialization))
            {
                ModelState.AddModelError(nameof(Input.Specialization), "التخصص مطلوب لحساب الخبير.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            user.Fname = Input.Fname?.Trim();
            user.Lname = Input.Lname?.Trim();
            user.PhoneNumber = string.IsNullOrWhiteSpace(Input.PhoneNumber) ? null : Input.PhoneNumber.Trim();
            user.Height = Input.Height;
            user.Wieght = Input.Wieght;
            user.DateOfBirth = Input.DateOfBirth;
            user.Address = Input.Address?.Trim();

            var oldPhoto = user.Photo;
            string uploadedPhotoPath = null;

            if (IsExpert)
            {
                var whatsApp = NormalizeSocialUrl(Input.WhatsApp, "واتساب", nameof(Input.WhatsApp));
                var instagram = NormalizeSocialUrl(Input.Instagram, "إنستغرام", nameof(Input.Instagram));
                var twitter = NormalizeSocialUrl(Input.Twitter, "تويتر", nameof(Input.Twitter));

                // نرفع الصورة قبل التحقق حتى تظهر أخطاء الروابط بجانب حقولها
                if (Input.PhotoFile is not null)
                {
                    uploadedPhotoPath = await TryUploadPhotoAsync(Input.PhotoFile);
                }

                if (!ModelState.IsValid)
                {
                    TryDeleteUploadedFile(uploadedPhotoPath);
                    return Page();
                }

                user.Specialization = Input.Specialization?.Trim();
                user.Exp_Years = Input.ExpYears;
                user.WhatsApp = whatsApp;
                user.Instagram = instagram;
                user.Twitter = twitter;

                if (!string.IsNullOrEmpty(uploadedPhotoPath))
                {
                    user.Photo = uploadedPhotoPath;
                }
                else if (Input.RemovePhoto)
                {
                    user.Photo = null;
                }
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                // فشل التحديث: نحذف الصورة الجديدة ونرجع للقديمة حتى لا يبقى ملف يتيم
                TryDeleteUploadedFile(uploadedPhotoPath);
                user.Photo = oldPhoto;

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }

                return Page();
            }

            // بعد نجاح الحفظ: نحذف الصورة القديمة إن استُبدلت أو أُزيلت
            if (!string.IsNullOrEmpty(oldPhoto) && !string.Equals(oldPhoto, user.Photo, StringComparison.Ordinal))
            {
                TryDeleteUploadedFile(oldPhoto);
            }

            await SyncProfileClaimsAsync(user);
            await _signInManager.RefreshSignInAsync(user);
            TempData["StatusMessage"] = "تم تحديث بياناتك بنجاح.";
            return RedirectToPage();
        }

        /// <summary>
        /// يرفع صورة البروفايل بعد التحقق من الامتداد والحجم. يعيد المسار أو null مع إضافة خطأ للنموذج.
        /// </summary>
        private async Task<string> TryUploadPhotoAsync(IFormFile file)
        {
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!AllowedPhotoExtensions.Contains(extension))
            {
                ModelState.AddModelError(nameof(Input.PhotoFile), "صيغة الصورة غير مدعومة. المسموح: jpg، jpeg، png، webp، gif.");
                return null;
            }

            if (file.Length == 0 || file.Length > MaxPhotoBytes)
            {
                ModelState.AddModelError(nameof(Input.PhotoFile), "حجم الصورة يجب أن يكون بين 1 بايت و4 ميغابايت.");
                return null;
            }

            if (!await IsRealImageAsync(file))
            {
                ModelState.AddModelError(nameof(Input.PhotoFile), "الملف المرفوع ليس صورة صالحة.");
                return null;
            }

            try
            {
                return await _formFileMang.Upload(file, "Images", "Experts");
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(Input.PhotoFile), ex.Message);
                return null;
            }
            catch (IOException)
            {
                ModelState.AddModelError(nameof(Input.PhotoFile), "تعذّر حفظ الصورة على الخادم، حاول مرة أخرى.");
                return null;
            }
            catch (UnauthorizedAccessException)
            {
                ModelState.AddModelError(nameof(Input.PhotoFile), "تعذّر حفظ الصورة على الخادم، تواصل مع الدعم.");
                return null;
            }
        }

        /// <summary>
        /// يوحّد رابط التواصل إلى رابط http/https صحيح، أو يضيف خطأ إن كان غير صالح.
        /// </summary>
        private string NormalizeSocialUrl(string raw, string label, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(raw))
            {
                return null;
            }

            raw = raw.Trim();

            if (raw.StartsWith("@", StringComparison.Ordinal))
            {
                ModelState.AddModelError(fieldName, $"أدخل رابط {label} كاملاً بدل اسم المستخدم.");
                return null;
            }

            if (!raw.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !raw.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                raw = "https://" + raw;
            }

            if (!Uri.TryCreate(raw, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps) ||
                string.IsNullOrWhiteSpace(uri.Host) || !uri.Host.Contains('.'))
            {
                ModelState.AddModelError(fieldName, $"رابط {label} غير صحيح.");
                return null;
            }

            return uri.ToString();
        }

        /// <summary>
        /// يتأكد أن الملف صورة فعلية عبر بصمة أول بايتات (الامتداد وحده قابل للتزييف).
        /// </summary>
        private static async Task<bool> IsRealImageAsync(IFormFile file)
        {
            var header = new byte[12];
            await using var stream = file.OpenReadStream();
            var read = await stream.ReadAtLeastAsync(header, header.Length, throwOnEndOfStream: false);
            if (read < 12)
            {
                return false;
            }

            // JPEG
            if (header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF) return true;
            // PNG
            if (header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47) return true;
            // GIF
            if (header[0] == 0x47 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x38) return true;
            // WEBP (RIFF....WEBP)
            if (header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46 &&
                header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50) return true;

            return false;
        }

        /// <summary>
        /// يحذف صورة رفعها هذا التطبيق فقط، ويتجاهل أي فشل حتى لا يعطّل الحفظ.
        /// </summary>
        private void TryDeleteUploadedFile(string relativePath)
        {
            if (string.IsNullOrWhiteSpace(relativePath) ||
                !relativePath.StartsWith("/Images/Experts/", StringComparison.OrdinalIgnoreCase) ||
                !IsUploadedPhoto(relativePath))
            {
                return;
            }

            try
            {
                _formFileMang.DeleteFile(relativePath);
            }
            catch (IOException)
            {
            }
            catch (UnauthorizedAccessException)
            {
            }
        }

        /// <summary>
        /// يميّز الصور التي رفعها التطبيق (اسمها يبدأ بمعرّف GUID) عن صور seed المشتركة
        /// مثل m2.jpg أو ManDefault.jfif، حتى لا نحذف صورة يستخدمها خبراء آخرون.
        /// </summary>
        private static bool IsUploadedPhoto(string relativePath)
        {
            var stem = Path.GetFileNameWithoutExtension(relativePath);

            if (string.IsNullOrEmpty(stem))
            {
                return false;
            }

            // الصيغة الحالية: 32 خانة hex + '-' + اسم الملف الأصلي
            if (stem.Length > 33 && stem[32] == '-' && stem.Take(32).All(Uri.IsHexDigit))
            {
                return true;
            }

            // الصيغة القديمة: Guid بصيغة D في بداية الاسم
            return stem.Length >= 36 && Guid.TryParse(stem[..36], out _);
        }

        /// <summary>هل صاحب الحساب خبير؟ يُقرأ من قاعدة البيانات لا من الكوكي (قد تكون قديمة).</summary>
        private async Task<bool> HasExpertClaimAsync(User user)
        {
            var claims = await _userManager.GetClaimsAsync(user);
            return claims.Any(c => c.Type == Database.Expert && c.Value == "true");
        }

        /// <summary>
        /// يزامن claims الملف الشخصي حتى يظهر الاسم والصورة والتخصص المحدَّث في القوائم ولوحة التحكم.
        /// </summary>
        private async Task SyncProfileClaimsAsync(User user)
        {
            var claims = await _userManager.GetClaimsAsync(user);

            await SetClaimAsync(user, claims, "FirstName", user.Fname ?? string.Empty);
            await SetClaimAsync(user, claims, "LastName", user.Lname ?? string.Empty);
            await SetClaimAsync(user, claims, "Image", user.Photo ?? string.Empty);
            await SetClaimAsync(user, claims, "Specialization", user.Specialization ?? string.Empty);
        }

        private async Task SetClaimAsync(User user, IList<Claim> claims, string type, string value)
        {
            var existing = claims.FirstOrDefault(c => c.Type == type);

            if (existing is null)
            {
                if (!string.IsNullOrEmpty(value))
                {
                    await _userManager.AddClaimAsync(user, new Claim(type, value));
                }
            }
            else if (!string.Equals(existing.Value, value, StringComparison.Ordinal))
            {
                await _userManager.ReplaceClaimAsync(user, existing, new Claim(type, value));
            }
        }
    }
}
