using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrderService.Contracts.Repositories
{
    public interface IMasterDataRepository
    {
        Task<CancellationPolicyDTO> GetActiveCancellationPolicyAsync();
        Task<ReturnPolicyDTO> GetActiveReturnPolicyAsync();
    }

    public class CancellationPolicyDTO
    {
        public int Id { get; set; }
    }

    public class ReturnPolicyDTO
    {
        public int Id { get; set; }
    }
}
