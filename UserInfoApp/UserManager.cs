namespace UserInfoApp;

public class UserManager
{
    private List<User> users;

    public UserManager()
    {
        users = new List<User>();
    }

    public void AddUser(User user)
    {
        users.Add(user);
        Console.WriteLine("\n✓ User added successfully!");
    }

    public void DisplayAllUsers()
    {
        if (users.Count == 0)
        {
            Console.WriteLine("\nNo users found.");
            return;
        }

        Console.WriteLine($"\n=== Total Users: {users.Count} ===");
        for (int i = 0; i < users.Count; i++)
        {
            Console.WriteLine($"\n--- User {i + 1} ---");
            Console.WriteLine(users[i]);
        }
    }

    public void DisplayUser(int index)
    {
        if (index < 0 || index >= users.Count)
        {
            Console.WriteLine("\nInvalid user index.");
            return;
        }

        Console.WriteLine($"\n--- User {index + 1} Details ---");
        Console.WriteLine(users[index]);
    }

    public int GetUserCount()
    {
        return users.Count;
    }
}
