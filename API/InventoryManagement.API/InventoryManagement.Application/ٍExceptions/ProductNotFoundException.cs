using InventoryManagement.Application.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Application.Exceptions
{
    public sealed class ProductNotFoundException : ApplicationException
    {
        public ProductNotFoundException() : base("محصول مورد نظر یافت نشد!", "PRODUCT_NOT_FOUND")
        {
        }
    }
}
