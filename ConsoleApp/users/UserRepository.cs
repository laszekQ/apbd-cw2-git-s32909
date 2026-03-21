using ConsoleApp.users.enums;

namespace ConsoleApp.users;

public class UserRepository : IUserRepo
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

    public void RemoveUser(User user)
    {
        Users.Remove(user);
    }

    public User? GetUser(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if(user == null)
            Console.Error.WriteLine($"User {id} not found");
        return user;
    }

    public void ChangeUserType(int id, EUserTypes userType)
    {
        var user = GetUser(id);
        if(user != null)
            user.ChangeUserType(userType);
    }
    
    public void ChangeUserType(User user, EUserTypes userType)
    {
        user.ChangeUserType(userType);
    }
}