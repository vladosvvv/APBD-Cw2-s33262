using APBD_Cw2_s33262.Enums;

namespace APBD_Cw2_s33262.Models;

public class Employee : User
{
    public Employee(string firstName, string lastName)
        : base(firstName, lastName, UserType.Employee)
    {
    }
}