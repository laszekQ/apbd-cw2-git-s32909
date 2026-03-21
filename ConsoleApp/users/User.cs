using ConsoleApp.users.enums;

namespace ConsoleApp.users;

public class User
{
    private static int Count { get; set; }
    public int Id { get; private set; }
    
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    
    public EUserTypes  UserType { get; private set; }

    public User()
    {
        Id = Count++;
        FirstName = "";
        LastName = "";
        UserType = EUserTypes.Default;
    }

    public User(string firstName, string lastName, EUserTypes userType)
    {
        Id = Count++;
        FirstName = firstName;
        LastName = lastName;
        UserType = userType;
    }

    public void ChangeUserType(EUserTypes userType)
    {
        UserType = userType;
    }
}