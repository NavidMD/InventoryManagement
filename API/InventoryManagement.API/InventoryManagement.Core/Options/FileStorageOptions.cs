using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Core.Options
{
    public class FileStorageOptions
    {
        public const string SectionName = "FileStorage";
        public string ProductsPath { get; set; } = null!;
        public string ProductsRequestPath { get; set; } = "/product-images";
        public long MaxFileSizeInBytes { get; set; }
    }
}
