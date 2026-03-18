using ConsoleApp.users.enums;

namespace ConsoleApp.users;

public class UserRepository
{
    private LinkedList<User> Users { get; set; }

    public UserRepository()
    {
        Users = new LinkedList<User>();
    }

    public void AddUser(User user)
    {
        Users.AddLast(user);
    }
    
    public void AddUser(string firstName, string lastName, EUserTypes userType)
    {
        Users.AddLast(new User(firstName, lastName, userType));
    }

    public User? GetUser(string firstName, string lastName)
    {
        var user = Users.FirstOrDefault(u => u.FirstName == firstName && u.LastName == lastName);
        if(user == null)
            Console.Error.WriteLine($"User {firstName} {lastName} not found");
        return user;
    }

    public void ChangeUserType(string firstName, string lastName, EUserTypes userType)
    {
        var user = GetUser(firstName, lastName);
        if(user != null)
            user.ChangeUserType(userType);
    }
    
    public void ChangeUserType(User user, EUserTypes userType)
    {
        user.ChangeUserType(userType);
    }
}