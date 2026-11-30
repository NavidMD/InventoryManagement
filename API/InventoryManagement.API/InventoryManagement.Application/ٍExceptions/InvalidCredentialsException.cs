using InventoryManagement.Application.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Application.Exceptions
{
    public sealed class InvalidCredentialsException : ApplicationException
    {
        public InvalidCredentialsException() : base("اطلاعات وارد شده معتبر نمی باشد!", "INVALID_CREDENTIALS")
        {
        }
    }
}
