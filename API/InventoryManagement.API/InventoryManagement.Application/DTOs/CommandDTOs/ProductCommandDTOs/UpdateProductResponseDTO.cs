using InventoryManagement.Application.DTOs.QueryDTOs.DefaultDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Application.DTOs.CommandDTOs.ProductCommandDTOs
{
    public class UpdateProductResponseDTO
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
        public int StorageBalance { get; set; }
        public decimal UnitPrice { get; set; }
        public List<ProductImagesDTO> Images { get; set; } = new List<ProductImagesDTO>();
    }
}
