using InventoryManagement.Application.DTOs.QueryDTOs.DefaultDTOs;
using InventoryManagement.Core.Entities;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Application.DTOs.CommandDTOs.ProductCommandDTOs
{
    public class UpdateProductRequestDTO
    {
        public string Title { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
        public int StorageBalance { get; set; }
        public decimal UnitPrice { get; set; }
        public List<IFormFile> NewImages { get; set; } = new List<IFormFile>();
        public List<Guid> DeletedImageIds { get; set; } = new List<Guid>();

    }
}
