namespace UserInfoApp;

public class User
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public int Age { get; set; }

    public User(string name, string email, string phone, int age)
    {
        Name = name;
        Email = email;
        Phone = phone;
        Age = age;
    }

    public override string ToString()
    {
        return $"Name: {Name}\nEmail: {Email}\nPhone: {Phone}\nAge: {Age}";
    }
}
