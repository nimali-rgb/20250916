//ett kontarkt som säger hur allt ska vara men säger inte hur.
using Presentation.Models;

namespace Presentation.Interface;

public interface IUserService
{
    UserServiceResponse AddUserToList(User user);

    bool UserExitsInList (User user);
}
