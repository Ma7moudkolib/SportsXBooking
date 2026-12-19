using Application.DataTransferObjects;
using Application.DataTransferObjects.User;

namespace Application.ServiceInterfaces
{
    public interface IUserService
    {
        Task<IEnumerable<GetUserDto>> GetUsersAsync(bool trackChanges);
        Task<ServiceResponse> UpdateUserAsync(string UserId, UpdateUserDto updateUser, bool trackChanges);
        Task<ServiceResponse> DeleteUserAsync(string UserId, bool trackChanges);

    }
}
