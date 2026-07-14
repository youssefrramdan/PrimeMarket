using Cartora.Contracts.Address;

namespace Cartora.Services;

public interface IAddressService
{
    Task<Result<IReadOnlyList<AddressResponse>>> GetUserAddressesAsync(string userId);
    Task<Result<AddressResponse>> AddAddressAsync(string userId, AddAddressRequest request);
}
