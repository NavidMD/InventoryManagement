using InventoryManagement.Application.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Application.Exceptions
{
    public sealed class InvalidRefreshTokenException : ApplicationException
    {
        public InvalidRefreshTokenException() : base("نشست شما منقضی شده است، لطفا دوباره وارد شوید", "INVALID_REFRESH_TOKEN")
        {
        }
    }
}
