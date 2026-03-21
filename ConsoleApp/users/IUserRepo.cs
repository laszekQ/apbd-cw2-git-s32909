using ConsoleApp.users.enums;

namespace ConsoleApp.users;

public interface IUserRepo
{
    public void AddUser(User user);
    public void AddUser(string firstName, string lastName, EUserTypes userType);
    public void RemoveUser(User user);

    public User? GetUser(int id);
    public void ChangeUserType(int id, EUserTypes userType);
    public void ChangeUserType(User user, EUserTypes userType);
}