using InventoryManagement.Application.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Application.Exceptions
{
    public sealed class MaxImageSizeException : ApplicationException
    {
        public MaxImageSizeException() : base("حجم تصویر بیش از حد مجاز است!", "IMAGE_SIZE_LIMIT")
        {
        }
    }
}
