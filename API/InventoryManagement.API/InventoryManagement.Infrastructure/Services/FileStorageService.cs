using InventoryManagement.Application.Exceptions;
using InventoryManagement.Core.Interfaces.IServices;
using InventoryManagement.Core.Options;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Infrastructure.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly FileStorageOptions _options;
        private readonly string _productsPath;
        private static readonly HashSet<string> _allowedExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jpeg", ".jpg", ".png", ".webp"
        };

        public FileStorageService(IOptions<FileStorageOptions> options, IWebHostEnvironment environment)
        {
            this._options = options.Value;
            //اگر فولدر روت در پروژه وجود نداره ایجادش میکنیم
            var webRootPath = environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot");

            //پوشه عکس محصولات رو درون روت میسازیم
            _productsPath = Path.Combine(webRootPath, this._options.ProductsPath);
            Directory.CreateDirectory(_productsPath);
        }


        public async Task<string> SaveAsync(Stream fileStream, string extension, CancellationToken cancellationToken = default)
        {
            extension = extension.ToLowerInvariant();

            if (!_allowedExtensions.Contains(extension))
            {
                throw new ExtensionNotSupportedException();
            }

            //اسم فایل رو اینجوری ذخیره میکنیم
            var fileName = $"{Guid.NewGuid()}{extension}";
            //مسیر کامل فایل
            var filePath = Path.Combine(_productsPath, fileName);
            try
            {
                await using var destinationStream = new FileStream(
                    filePath,
                    FileMode.CreateNew, //ایجاد فایل جدید و در صورت وجود فایل خطا میده
                    FileAccess.Write,
                    FileShare.None, //جلوگیری از دسترسی همزمان سایر پردازش ها به فایل
                    81920, // داده های تصویر در بخش های 81920 بایتی منتقل میکنه
                    useAsync: true);

                //کپی کردن داده های تصویر ورودی در مقصد
                if (fileStream.CanSeek)
                {
                    fileStream.Position = 0;
                }
                var buffer = new byte[81920];
                long totalBytes = 0;

                while (true)
                {
                    var bytesRead = await fileStream.ReadAsync(
                        buffer.AsMemory(0, buffer.Length),
                        cancellationToken);

                    if (bytesRead == 0)
                        break;
                    //چک کردن حجم فایل
                    if (totalBytes + bytesRead > _options.MaxFileSizeInBytes)
                    {
                        throw new MaxImageSizeException();
                    }

                    await destinationStream.WriteAsync(
                        buffer.AsMemory(0, bytesRead),
                        cancellationToken);

                    totalBytes += bytesRead;
                }

                return $"{_options.ProductsRequestPath.TrimEnd('/')}/{fileName}";
                //localhost:7143/product-images/abc123.webp
            }
            catch ()
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
                throw;
            }
        }

        public Task DeleteAsync(string imageUrl, CancellationToken cancellationToken = default)
        {
            if (String.IsNullOrWhiteSpace(imageUrl))
            {
                return Task.CompletedTask;
            }

            //چک میکنیم آدرس عکسی که قراره پاک بشه با آدرس تعیین شده برابر باشه (/product-images)
            var requestPath = _options.ProductsRequestPath.TrimEnd('/');
            if (!imageUrl.StartsWith($"{requestPath}/", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("آدرس تصویر نامعتبر است!");
            }

            //جدا کردن نام فایل از آدرس ورودی
            //چک کردن نام فایل در آدرسی که وارد شده
            var fileName = imageUrl.Substring(requestPath.Length + 1);
            if (string.IsNullOrWhiteSpace(fileName) || fileName != Path.GetFileName(fileName))
            {
                throw new InvalidOperationException("آدرس تصویر نامعتبر است!");
            }

            //ساخت مسیر فیزیکی فایل و حذف
            var filePath = Path.Combine(_productsPath, fileName);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            return Task.CompletedTask;
        }

    }
}
