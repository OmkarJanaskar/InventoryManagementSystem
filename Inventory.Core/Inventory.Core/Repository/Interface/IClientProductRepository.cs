using Inventory.Core.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inventory.Core.Repository.Interface
{
    public interface IClientProductRepository
    {
        Task<List<ClientProductVM>> GetProductAsync();
    }
}
