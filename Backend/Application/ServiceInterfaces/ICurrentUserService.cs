namespace Application.ServiceInterfaces
{
    public interface ICurrentUserService
    {
        bool IsAuthenticated { get; }
        int? UserId { get; }
        int GetRequiredUserId();
    }
}
