using InventoryManagement.Application.Abstractions;
using InventoryManagement.Application.DTOs.CommandDTOs.ReceiptCommandDTOs;
using InventoryManagement.Application.DTOs.CommandDTOs.ReceiptItemCommandDTOs;
using InventoryManagement.Application.Exceptions;
using InventoryManagement.Core.Entities;
using InventoryManagement.Core.Interfaces.IRepositories;
using InventoryManagement.Core.Interfaces.Queries;
using MediatR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Application.Commands.ReceiptCommands
{
    public record CreateReceiptCommand(CreateReceiptRequestDTO newReceipt) : IRequest<CreateReceiptResponseDTO>;
    public class CreateReceiptCommandHandler(IReceiptRepository receiptRepository, IReceiptReadRepository receiptReadRepository, IProductRepository productRepository, IUnitOfWork unitOfWork) : IRequestHandler<CreateReceiptCommand, CreateReceiptResponseDTO>
    {
        public async Task<CreateReceiptResponseDTO> Handle(CreateReceiptCommand request, CancellationToken cancellationToken)
        {
            //شناسه محصولات داخل رسید
            var productIds = request.newReceipt.ReceiptItems
                .Select(x => x.ProductId)
                .Distinct()
                .ToList();

            //شروع تراکنش
            try
            {
                await unitOfWork.BeginTransactionAsync(IsolationLevel.ReadCommitted);

                //دریافت آخرین قیمت محصولات داخل سبد خرید
                var products = await receiptReadRepository.GetPricesByIdsAsync(
                    productIds,
                    cancellationToken);

                //چک میکنیم که ایا محصولی پاک نشده یا کم نباشه
                if (products.Count != productIds.Count)
                    throw new ProductNotFoundException();

                //شناسه محصول و قیمتشو جدا میکنیم
                var productPrices = products.ToDictionary(
                    p => p.ProductId,
                    p => p.UnitPrice);

                //ایجاد رسید
                var receipt = new Receipt()
                {
                    DateCreated = DateTime.UtcNow,
                    EmployeeId = request.newReceipt.EmployeeId,
                    ReceiptItems = request.newReceipt.ReceiptItems.Select(ri =>
                    {
                        var unitPrice = productPrices[ri.ProductId];

                        return new ReceiptItem
                        {
                            ProductId = ri.ProductId,
                            Quantity = ri.Quantity,
                            UnitPrice = unitPrice,
                            TotalValue = unitPrice * ri.Quantity
                        };
                    }).ToList()
                };

                //ارزش کلی رسید
                receipt.TotalValue = receipt.ReceiptItems.Sum(x => x.TotalValue);

                //چک کردن موجودی برای هر محصول رسید و اعمال تغییر در موجودی
                foreach (var item in receipt.ReceiptItems)
                {
                    var changedRows = await productRepository.DecreaseInventoryAsync(item.ProductId, item.Quantity, cancellationToken);
                    if (changedRows == 0)
                    {
                        throw new InsufficientInventoryException();
                    }
                }

                //ثبت رسید در دیتابیس
                var createdReceipt = await receiptRepository.CreateAsync(receipt, cancellationToken);

                var response = new CreateReceiptResponseDTO()
                {
                    Id = createdReceipt.Id,
                    ReceiptNumber = createdReceipt.ReceiptNumber,
                    DateCreated = createdReceipt.DateCreated,
                    EmployeeId = createdReceipt.EmployeeId,
                    ReceiptItems = createdReceipt.ReceiptItems.Select(ri => new CreateReceiptItemResponseDTO()
                    {
                        Id = ri.Id,
                        ProductId = ri.ProductId,
                        ReceiptId = ri.ReceiptId,
                        Quantity = ri.Quantity,
                        UnitPrice = ri.UnitPrice,
                        TotalValue = ri.TotalValue,
                    }).ToList()
                };

                await unitOfWork.CommitAsync();
                return response;
            }
            catch
            {
                await unitOfWork.RollbackAsync();
                throw;
            }
        }
    }
}
