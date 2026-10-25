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
            if (File.Exists(_web.WebRootPath + OldFileName))
            {
                File.Delete(_web.WebRootPath + OldFileName);
            }
        }

        public IFormFile DownLoad(string path)
        {
            path = _web.WebRootPath + path;
            string fileName = Path.GetFileName(path);
            using Stream stream = new FileStream(path, FileMode.Open);
            IFormFile file = new FormFile(stream, 0, stream.Length, null, fileName);
            return file;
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

            string Folder = _web.WebRootPath + "\\" + BaseFolderName + "\\" + Foldername;
            if (!File.Exists(Folder))
            {
                Directory.CreateDirectory(Folder);
            }
            string filename = Guid.NewGuid().ToString() + Path.GetFileNameWithoutExtension(fm.FileName) + Path.GetExtension(fm.FileName);
            string pathAll = Folder + "/" + filename;

            // الصور القابلة لإعادة الترميز تُضغط أثناء الرفع؛ البقية (GIF متحرك، SVG، ملفات أخرى) تُحفظ كما هي
            if (IsCompressibleImage(fm))
            {
                filename = await UploadCompressedImageAsync(fm, pathAll, filename);
            }
            else
            {
                FileStream fs = new(pathAll, FileMode.Create);
                await fm.CopyToAsync(fs);
                await fs.FlushAsync();
                fs.Close();
            }

            return $"/{BaseFolderName}/{Foldername}/{filename}";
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
                using Image image = await Image.LoadAsync(fm.OpenReadStream());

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
                    pathAll = Path.ChangeExtension(pathAll, ".jpg");
                    originalFilename = Path.ChangeExtension(originalFilename, ".jpg");
                }

                await image.SaveAsync(pathAll, encoder);
                return originalFilename;
            }
            catch (Exception)
            {
                // صورة تالفة أو غير مدعومة: نحفظها كما هي بدل رفض الرفع كليًا
                Stream src = fm.OpenReadStream();
                if (src.CanSeek)
                {
                    src.Position = 0;
                }

                FileStream fs = new(pathAll, FileMode.Create);
                await fm.CopyToAsync(fs);
                await fs.FlushAsync();
                fs.Close();
                return originalFilename;
            }
        }


    }


}
