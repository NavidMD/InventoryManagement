using InventoryManagement.Application.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Application.Exceptions
{
    public sealed class ExtensionNotSupportedException : ApplicationException
    {
        public ExtensionNotSupportedException() : base("فرمت تصویر پشتیبانی نمی شود!", "EXTENSION_NOT_SUPPORTED")
        {
        }
    }
}
