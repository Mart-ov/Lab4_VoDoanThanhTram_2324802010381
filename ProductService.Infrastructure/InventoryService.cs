using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductService.Application.DTOs;
using ProductService.Application.Interfaces;

namespace ProductService.Infrastructure
{
    public class InventoryService : IInventoryService
    {
        public async Task DecreaseStockBulkAsync(List<InventoryUpdateDTO> updates)
        {
            // TODO: implement logic giảm số lượng tồn kho trong database
            await Task.CompletedTask;
        }
    }
}
