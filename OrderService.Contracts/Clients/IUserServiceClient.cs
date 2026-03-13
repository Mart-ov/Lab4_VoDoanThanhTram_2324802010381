using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OrderService.Contracts.DTOs;

namespace OrderService.Contracts.Clients
{
    public interface IUserServiceClient
    {
        Task<UserResponseDTO> GetUserByIdAsync(Guid userId, string token);
        Task<Guid> SaveOrUpdateAddressAsync(AddressDTO address, string token);
    }

    public class UserResponseDTO { 
        public string FullName { get; set; } 
        public string Email { get; set; } 
        public string PhoneNumber { get; set; } }
}
