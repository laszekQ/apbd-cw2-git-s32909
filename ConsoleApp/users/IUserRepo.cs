using ConsoleApp.users.enums;

namespace ConsoleApp.users;

public interface IUserRepo
{
    public void AddUser(User user);
    public void AddUser(string firstName, string lastName, EUserTypes userType);
    public void RemoveUser(User user);
    
    public LinkedList<User> GetUsers();

    public User? GetUser(int id);
    public User? GetUser(String firstName, String lastName);
    public void ChangeUserType(int id, EUserTypes userType);
    public void ChangeUserType(User user, EUserTypes userType);
}