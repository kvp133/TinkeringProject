namespace Tinkering.Application.Services
{
    public interface ICurrentUserService
    {
        string? GetUserId();
        string? GetUserName();
        string? GetEmail();
    }
}


