using APBD_Cw2_s33262.Enums;

namespace APBD_Cw2_s33262.Models;

public abstract class User
{
    private static int _nextId = 1;

    public int Id { get; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public UserType UserType { get; protected set; }

    protected User(string firstName, string lastName, UserType userType)
    {
        Id = _nextId++;
        FirstName = firstName;
        LastName = lastName;
        UserType = userType;
    }

    public override string ToString()
    {
        return $"ID: {Id}, Name: {FirstName} {LastName}, Type: {UserType}";
    }
}