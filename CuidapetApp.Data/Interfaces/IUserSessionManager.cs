using CuidapetApp.Data.Entities;

namespace CuidapetApp.Data.Interfaces
{
    public interface IUserSessionManager
    {
        Task SignInAsync(User user);
        Task SignOutAsync();
    }
}
