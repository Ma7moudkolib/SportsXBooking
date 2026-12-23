
using Application.DataTransferObjects;
using Application.DataTransferObjects.User;
using Application.ServiceInterfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Exceptions;
using Infrastructure.Repositories;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        public UserService(IRepositoryManager repositoryManager, IMapper mapper)
        {
            _repositoryManager = repositoryManager;
            _mapper = mapper;
        }

        public async Task<ServiceResponse> DeleteUserAsync(string UserId, bool trackChanges)
        {
            var user = await _repositoryManager.User.GetUser(UserId, trackChanges);
            if (user is null)
                return new ServiceResponse(false, "No user found");
            _repositoryManager.User.DeleteUser(user);
            await _repositoryManager.SaveChangesAsync();
            return new ServiceResponse(true, "User deleted successfully");
        }

        public async Task<IEnumerable<GetUserDto>> GetUsersAsync(bool trackChanges)
        {
            var usersEntities = await _repositoryManager.User.GetAllUsers(trackChanges);

            if (!usersEntities.Any())
                throw new NotFoundException("No users found");
            var usersDto = _mapper.Map<IEnumerable<GetUserDto>>(usersEntities);
            
            return usersDto;
        }

        public async Task<ServiceResponse> UpdateUserAsync(string UserId, UpdateUserDto updateUser, bool trackChanges)
        {
            var userEntity = await _repositoryManager.User.GetUser(UserId, trackChanges);
            if (userEntity is null)
                return new ServiceResponse(false, "No user found");
            _mapper.Map(updateUser, userEntity);
            await _repositoryManager.SaveChangesAsync();
            return new ServiceResponse(true, "User updated successfully");
        }
    }
}
