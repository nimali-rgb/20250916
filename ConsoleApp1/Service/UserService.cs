

using Presentation.Interface;
using Presentation.Models;

namespace Presentation.Service;

public class UserService : IUserService

{
    private readonly List<User> _user = new List<User>();

    public UserServiceResponse AddUserToList(User user)
        {
        if (user is null)
            return false;

        if (string.IsNullOrWhiteSpace(user.Email)) 
            return false;

        if(string.IsNullOrWhiteSpace(user.Password))
            return false;

        _user.Add(user);
        return true;
        }

}
