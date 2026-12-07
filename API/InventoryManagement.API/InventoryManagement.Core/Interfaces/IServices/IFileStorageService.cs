using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagement.Core.Interfaces.IServices
{
    public interface IFileStorageService
    {
        Task<string> SaveAsync(Stream fileStream, string extension, CancellationToken cancellationToken = default);
        Task DeleteAsync(string imageUrl, CancellationToken cancellationToken = default);
    }
}
