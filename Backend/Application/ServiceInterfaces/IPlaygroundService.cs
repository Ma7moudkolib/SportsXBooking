using Application.DataTransferObjects;
using Application.DataTransferObjects.Playground;
using Domain.Entities;

namespace Application.ServiceInterfaces
{
    public interface IPlaygroundService
    {
        Task<IEnumerable<GetPlaygroundDto>> GetAllPlaygroundAsync(bool trackChanges);
        Task<GetPlaygroundDto> GetPlaygroundByIdAsync(int id, bool trackChanges);
        Task<IEnumerable<GetPlaygroundDto>> GetPlaygroundsByOwnerAsync(string ownerId, bool trackChanges);
        Task<ServiceResponse> CreatePlaygroundAsync(CreatePlaygroundDto createPlayground);
        Task<ServiceResponse> UpdatePlaygroundAsync(UpdatePlaygroundDto updatePlayground,bool trackChanges);
        Task<ServiceResponse> DeletePlaygroundAsync(int id,bool trackChanges);
    }
}
