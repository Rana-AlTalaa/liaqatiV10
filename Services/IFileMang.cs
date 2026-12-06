#nullable disable
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;

namespace liaqatiV10.Services
{
    public interface IFormFileMang
    {
        public Task<string> Upload(IFormFile fm, string BaseFolderName, string filename);
        public IFormFile DownLoad(string path);
        public void DeleteFile(string OldFileName);
    }
    public class RepoFile : IFormFileMang
    {
        private readonly IWebHostEnvironment _web;

        // حدود آمنة: ضغط الصور دون فقدان جودة ملحوظ
        private const int MaxImageDimension = 1920;   // أقصى عرض/ارتفاع بالبكسل (الشاشات 4K تحتاج أكثر من هذا نادرًا)
        private const int JpegQuality = 82;           // جودة عالية، الفرق غير محسوس بالعين

        // حدود الرفع الآمنة: امتدادات مسموحة + أقصى حجم للملف (منع رفع ملفات تنفيذية أو تخوم بالحجم)
        private static readonly string[] AllowedUploadExtensions =
        {
            ".jpg", ".jpeg", ".png", ".webp", ".gif", ".svg", ".svgz", ".jfif"
        };
        private static readonly string[] AllowedUploadMimeTypes =
        {
            "image/jpeg", "image/png", "image/webp", "image/gif", "image/svg+xml"
        };
        private const long MaxUploadBytes = 10 * 1024 * 1024; // 10 MB

        public RepoFile(IWebHostEnvironment web)
        {
            _web = web;
        }

        public void DeleteFile(string OldFileName)
        {
            if (string.IsNullOrWhiteSpace(OldFileName))
            {
                return;
            }

            // مسار نسبي داخل wwwroot، مع توحيد الفواصل ليعمل على ويندوز ولينكس
            var relative = OldFileName.TrimStart('/', '\\')
                .Replace('\\', Path.DirectorySeparatorChar)
                .Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(_web.WebRootPath, relative);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        public IFormFile DownLoad(string path)
        {
            var relative = (path ?? "").TrimStart('/', '\\')
                .Replace('\\', Path.DirectorySeparatorChar)
                .Replace('/', Path.DirectorySeparatorChar);
            var fullPath = Path.Combine(_web.WebRootPath, relative);
            string fileName = Path.GetFileName(fullPath);
            byte[] bytes = File.ReadAllBytes(fullPath);
            MemoryStream stream = new(bytes);
            return new FormFile(stream, 0, bytes.Length, "file", fileName);
        }

        public async Task<string> Upload(IFormFile fm, string BaseFolderName, string Foldername)
        {
            // فحص أمان الرفع قبل أي شيء: امتداد مسموح + نوع محتوى صحيح + حد الحجم
            string uploadExt = Path.GetExtension(fm.FileName).ToLowerInvariant();
            if (!AllowedUploadExtensions.Contains(uploadExt)
                || !AllowedUploadMimeTypes.Contains(fm.ContentType, StringComparer.OrdinalIgnoreCase)
                || fm.Length > MaxUploadBytes || fm.Length == 0)
            {
                throw new InvalidOperationException($"ملف غير مسموح برفعه: {fm.FileName}. يُقبل فقط صورًا حتى 10 MB (jpg/png/webp/gif/svg).");
            }

            // Path.Combine بدل دمج الفواصل يدوياً حتى يعمل المسار على ويندوز ولينكس
            string folder = Path.Combine(_web.WebRootPath, BaseFolderName, Foldername);
            Directory.CreateDirectory(folder);

            string safeName = SanitizeFileName(Path.GetFileNameWithoutExtension(fm.FileName));
            string filename = Guid.NewGuid().ToString("N") + "-" + safeName + Path.GetExtension(fm.FileName).ToLowerInvariant();
            string pathAll = Path.Combine(folder, filename);

            // الصور القابلة لإعادة الترميز تُضغط أثناء الرفع؛ البقية (GIF متحرك، SVG، ملفات أخرى) تُحفظ كما هي
            if (IsCompressibleImage(fm))
            {
                filename = await UploadCompressedImageAsync(fm, pathAll, filename);
            }
            else
            {
                await using FileStream fs = new(pathAll, FileMode.Create);
                await fm.CopyToAsync(fs);
                await fs.FlushAsync();
            }

            return $"/{BaseFolderName}/{Foldername}/{filename}";
        }

        /// <summary>
        /// يمنع محارف المسار الخطرة في اسم الملف القادم من المتصفح (منع path traversal).
        /// </summary>
        private static string SanitizeFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "image";
            }

            var invalid = Path.GetInvalidFileNameChars();
            var cleaned = new string(name.Where(c => !invalid.Contains(c) && c != '\\' && c != '/').ToArray());

            return string.IsNullOrWhiteSpace(cleaned) ? "image" : cleaned;
        }

        private static bool IsCompressibleImage(IFormFile fm)
        {
            if (!fm.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // SVG متجه (إعادة ترميزه تخربه) وGIF قد يكون متحركًا — نتركهما كما هما
            string ext = Path.GetExtension(fm.FileName).ToLowerInvariant();
            return ext is not (".svg" or ".svgz" or ".gif");
        }

        // ضغط صورة الرفع: تصغير الأبعاد الضخمة + إعادة ترميز بجودة عالية
        // يعيد اسم الملف الفعلي المحفوظ (قد يتغير الامتداد إذا حوّلنا الصيغة)
        private async Task<string> UploadCompressedImageAsync(IFormFile fm, string pathAll, string originalFilename)
        {
            try
            {
                await using Stream readStream = fm.OpenReadStream();
                using Image image = await Image.LoadAsync(readStream);

                // تصغير فقط إن كانت الصورة أكبر من الحد (لا نُكبّر أبدًا)
                if (image.Width > MaxImageDimension || image.Height > MaxImageDimension)
                {
                    image.Mutate(x => x.Resize(new ResizeOptions
                    {
                        Mode = ResizeMode.Max,              // الحفاظ على نسبة الأبعاد
                        Sampler = KnownResamplers.Lanczos3, // إعادة أخذ عينات عالية الجودة
                        Size = new Size(MaxImageDimension, MaxImageDimension)
                    }));
                }

                string ext = Path.GetExtension(pathAll).ToLowerInvariant();
                IImageEncoder encoder;
                string targetPath = pathAll;
                string targetFilename = originalFilename;

                if (ext is ".png")
                {
                    // PNG: نحافظ على الشفافية، والضغط بلا فقدان
                    encoder = new PngEncoder { CompressionLevel = PngCompressionLevel.BestCompression };
                }
                else if (ext is ".jpg" or ".jpeg")
                {
                    encoder = new JpegEncoder { Quality = JpegQuality };
                }
                else
                {
                    // صيغ صور أخرى قابلة للترميز (bmp, tiff, webp قديم...) نحوّلها JPEG
                    // مع تغيير الامتداد المحفوظ والمُرجَع حتى يتطابق الملف مع رابطه
                    encoder = new JpegEncoder { Quality = JpegQuality };
                    targetPath = Path.ChangeExtension(pathAll, ".jpg");
                    targetFilename = Path.ChangeExtension(originalFilename, ".jpg");
                }

                await image.SaveAsync(targetPath, encoder);
                return targetFilename;
            }
            catch (Exception)
            {
                // صورة تالفة أو غير مدعومة: نحفظها كما هي بدل رفض الرفع كليًا
                await using Stream src = fm.OpenReadStream();
                if (src.CanSeek)
                {
                    src.Position = 0;
                }

                await using FileStream fs = new(pathAll, FileMode.Create);
                await fm.CopyToAsync(fs);
                await fs.FlushAsync();
                return originalFilename;
            }
        }


    }


}
