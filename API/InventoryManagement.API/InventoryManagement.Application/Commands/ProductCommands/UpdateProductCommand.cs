using InventoryManagement.Application.DTOs.CommandDTOs.ProductCommandDTOs;
using InventoryManagement.Core.Entities;
using InventoryManagement.Core.Interfaces.IRepositories;
using InventoryManagement.Core.Interfaces.IServices;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Application.Commands.ProductCommands
{
    public record UpdateProductCommand(Guid productId, UpdateProductRequestDTO updatedProduct) : IRequest<UpdateProductResponseDTO>;
    public class UpdateProductCommandHandler(IProductRepository productRepository, IFileStorageService fileStorageService) : IRequestHandler<UpdateProductCommand, UpdateProductResponseDTO>
    {
        public async Task<UpdateProductResponseDTO> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var foundProduct = await productRepository.GetByIdAsync(request.productId);

            if (foundProduct == null)
                throw new KeyNotFoundException("محصولی با این شناسه جهت ویرایش یافت نشد!");

            // محصول جدید جهت ویرایش
            var newProduct = new Product()
            {
                Id = request.productId,
                Title = request.updatedProduct.Title,
                CategoryId = request.updatedProduct.CategoryId,
                SerialNumber = request.updatedProduct.SerialNumber,
                Inventory = new Inventory()
                {
                    StorageBalance = request.updatedProduct.StorageBalance,
                },
                UnitPrice = request.updatedProduct.UnitPrice,
                Images = foundProduct.Images,
            };

            // تصاویر انتخاب‌شده جهت حذف
            var deletedImages = foundProduct.Images
                .Where(x => request.updatedProduct.DeletedImageIds.Contains(x.Id))
                .ToList();

            var savedImageUrls = new List<string>();

            Product? response;

            try
            {
                // حذف تصاویر انتخاب‌شده از مجموعه
                foreach (var image in deletedImages)
                    newProduct.Images.Remove(image);

                // افزودن تصاویر جدید
                var displayOrder = newProduct.Images.Any()
                    ? newProduct.Images.Max(x => x.DisplayOrder) + 1
                    : 0;

                foreach (var image in request.updatedProduct.NewImages)
                {
                    await using var stream = image.OpenReadStream();

                    var imageUrl = await fileStorageService.SaveAsync(
                        stream,
                        Path.GetExtension(image.FileName),
                        cancellationToken);

                    savedImageUrls.Add(imageUrl);

                    newProduct.Images.Add(new ProductImage
                    {
                        ImageUrl = imageUrl,
                        DisplayOrder = displayOrder++,
                        IsPrimary = !newProduct.Images.Any(x => x.IsPrimary)
                    });
                }

                // اگر تصویر اصلی حذف شده و تصویر اصلی دیگری نداریم
                if (newProduct.Images.Any() &&
                    !newProduct.Images.Any(x => x.IsPrimary))
                {
                    newProduct.Images.First().IsPrimary = true;
                }

                // ذخیره تغییرات در دیتابیس
                response = await productRepository.UpdateAsync(
                    request.productId,
                    newProduct,
                    deletedImages);

                if (response == null)
                    throw new KeyNotFoundException("محصولی با این شناسه جهت ویرایش یافت نشد!");
            }
            catch
            {
                // پاک‌کردن فایل‌های جدید در صورت شکست ذخیره دیتابیس
                foreach (var imageUrl in savedImageUrls)
                {
                    await fileStorageService.DeleteAsync(
                        imageUrl,
                        CancellationToken.None);
                }

                throw;
            }

            // حذف فایل‌های قدیمی پس از موفقیت ذخیره دیتابیس
            foreach (var image in deletedImages)
            {
                await fileStorageService.DeleteAsync(
                    image.ImageUrl,
                    cancellationToken);
            }

            return new UpdateProductResponseDTO
            {
                Id = response.Id,
                Title = response.Title,
                CategoryId = response.CategoryId,
                SerialNumber = response.SerialNumber,
                StorageBalance = response.Inventory!.StorageBalance,
                UnitPrice = response.UnitPrice,
                Images = response.Images.Select(i =>
                    new DTOs.QueryDTOs.DefaultDTOs.ProductImagesDTO()
                    {
                        Id = i.Id,
                        ImageUrl = i.ImageUrl,
                        DisplayOrder = i.DisplayOrder,
                        IsPrimary = i.IsPrimary,
                        ProductId = i.ProductId
                    }).ToList()
            };
        }
    }
}
