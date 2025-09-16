
namespace Test.Service;

public class UserService_Test
{
    [Fact]
    public void AddUserToList_ShouldAddUserToList_ReturnTrue( )
    {
        User user = new User
        {
            id = Guid.NewGuid(),
            FirstName = "Nima",
            LastName = "",
            Email = "",
            Password= "",


        };
        bool result = userService.AddUserToList(user);
        Assert.True( result );
    }

    [Fact]
    public void AddUserToList_ShouldReturnFalse_WhenUserEmailIsNullOrEmpty() 
    {
        User user = new User
        {
            id = Guid.NewGuid(),
            FirstName = "Nima",
            LastName = "",
            Email = "",
            Password = "",


        };
        bool result = userService.AddUserToList(user);
        Assert.True(result);
    }
}
    [Theory]
    [InlineData(null)]
    [InlineData(null)]
    [InlineData(null)]
    [InlineData(null)]


    [Fact]
    public void AddUserToList_ShouldReturnFalse_WhenUserIsInvalid()
    {
        User user = new User
        {
            id = Guid.NewGuid(),
            FirstName = "Nima",
            LastName = "",
            Email = "",
            Password = "",


        };
        bool result = userService.AddUserToList(user);
        Assert.True(result);
    }
}