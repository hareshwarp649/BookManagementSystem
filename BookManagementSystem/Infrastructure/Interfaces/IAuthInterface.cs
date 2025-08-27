using BookManagementSystem.Models;
using BookManagementSystem.ViewModel;
using BookManagementSystem.ViewModel.AuthViewModel;

namespace BookManagementSystem.Infrastructure.Interfaces
{
    public interface IAuthInterface
    {
        Task<(bool Success,string Message, User User)> ValidateUserAsync(LoginViewModel data) ;
        string GenerateJwtToken(User user) ;

        Task<bool> RegisterUserAsync(RegisterViewModel data) ;
        Task<UserViewModel> GetUserProfileAsync(int userId) ;

        User GetUserById(int id) ;
        Task<User> ValidateUserViaEmailAsync(string email) ;

        Task<bool> UpdateUserDetailAsync(ProfileViewModel model) ;

        void UpdateUserDetailAsync(User user);

        Task<bool> UpdatePasswordAsync(string email, string newPassword) ;

    }
}
