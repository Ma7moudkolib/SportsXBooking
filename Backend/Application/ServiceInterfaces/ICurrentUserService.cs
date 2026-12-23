namespace Application.ServiceInterfaces
{
    public interface ICurrentUserService
    {
        bool IsAuthenticated { get; }
        string? UserId { get; }
        string GetRequiredUserId();
    }
}
