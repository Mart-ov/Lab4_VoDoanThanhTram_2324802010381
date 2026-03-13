using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductService.Application.DTOs;

namespace ProductService.Application.Interfaces
{
    public interface IInventoryService
    {
        Task DecreaseStockBulkAsync(List<InventoryUpdateDTO> updates);
    }
}
