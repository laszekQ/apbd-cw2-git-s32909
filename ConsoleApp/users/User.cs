using ConsoleApp.users.enums;

namespace ConsoleApp.users;

public class User
{
    private static int count = 0;
    private int Id { get; }
    
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    
    public EUserTypes  UserType { get; private set; }

    public User()
    {
        Id = count++;
        FirstName = "";
        LastName = "";
        UserType = EUserTypes.Default;
    }

    public User(string firstName, string lastName, EUserTypes userType)
    {
        Id = count++;
        FirstName = firstName;
        LastName = lastName;
        UserType = userType;
    }

    public int GetId()
    {
        return Id;
    }

    public void ChangeUserType(EUserTypes userType)
    {
        UserType = userType;
    }
}