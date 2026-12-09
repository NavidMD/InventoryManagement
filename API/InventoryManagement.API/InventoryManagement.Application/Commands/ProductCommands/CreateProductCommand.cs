using InventoryManagement.Application.DTOs.CommandDTOs.ProductCommandDTOs;
using InventoryManagement.Application.DTOs.QueryDTOs.DefaultDTOs;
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
    public record CreateProductCommand(CreateProductRequestDTO newProduct) : IRequest<CreateProductResponseDTO>;
    public class CreateProductCommandHandler(IProductRepository productRepository, IFileStorageService fileStorageService) : IRequestHandler<CreateProductCommand, CreateProductResponseDTO>
    {
        public async Task<CreateProductResponseDTO> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = new Product()
            {
                Title = request.newProduct.Title,
                SerialNumber = request.newProduct.SerialNumber,
                UnitPrice = request.newProduct.UnitPrice,
                CategoryId = request.newProduct.CategoryId,
                Inventory = new Inventory()
                {
                    StorageBalance = request.newProduct.InitialStock
                }
            };

            var savedImageUrls = new List<string>();

            try
            {
                var displayOrder = 0;
                foreach (var image in request.newProduct.Images)
                {
                    await using var stream = image.OpenReadStream();

                    var extension = Path.GetExtension(image.FileName);

                    var imageUrl = await fileStorageService.SaveAsync(
                        stream,
                        extension,
                        cancellationToken);

                    savedImageUrls.Add(imageUrl);
                    //آدرس هر تصویر ذخیره شده در پوشه روت رو به رکورد محصول اضافه میکنیم
                    product.Images.Add(new ProductImage
                    {
                        ImageUrl = imageUrl,
                        DisplayOrder = displayOrder,
                        IsPrimary = displayOrder == 0
                    });
                    displayOrder++;
                }

                foreach (var image in product.Images)
                {
                    Console.WriteLine($"DisplayOrder: {image.DisplayOrder}");
                }

                var response = await productRepository.CreateAsync(product);

                return new CreateProductResponseDTO()
                {
                    Id = response.Id,
                    Title = response.Title,
                    SerialNumber = response.SerialNumber,
                    CategoryId = response.CategoryId,
                    InitailStock = response.Inventory!.StorageBalance,
                    UnitPrice = response.UnitPrice,
                    Images = response.Images.Select(i => new ProductImagesDTO() 
                    { 
                        Id = i.Id,
                        ImageUrl = i.ImageUrl,
                        DisplayOrder = i.DisplayOrder,
                        IsPrimary = i.IsPrimary,
                        ProductId = i.ProductId
                    }).ToList()
                };
            }
            catch
            {
                // در صورت شکست عملیات دیتابیس، تصاویر ذخیره‌شده را پاک می‌کنیم
                foreach (var imageUrl in savedImageUrls)
                {
                    await fileStorageService.DeleteAsync(
                        imageUrl,
                        CancellationToken.None);
                }

                throw;
            }
        }
    }
}
