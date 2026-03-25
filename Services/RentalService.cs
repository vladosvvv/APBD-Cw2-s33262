using APBD_Cw2_s33262.Enums;
using APBD_Cw2_s33262.Models;

namespace APBD_Cw2_s33262.Services;

public class RentalService
{
    private const int StudentRentalLimit = 2;
    private const int EmployeeRentalLimit = 5;
    private const decimal PenaltyPerDay = 10m;

    private readonly List<User> _users = new();
    private readonly List<Equipment> _equipment = new();
    private readonly List<Rental> _rentals = new();

    public void AddUser(User user)
    {
        _users.Add(user);
    }

    public void AddEquipment(Equipment equipment)
    {
        _equipment.Add(equipment);
    }

    public List<User> GetAllUsers()
    {
        return _users;
    }

    public List<Equipment> GetAllEquipment()
    {
        return _equipment;
    }

    public List<Equipment> GetAvailableEquipment()
    {
        return _equipment
            .Where(e => e.Status == EquipmentStatus.Available)
            .ToList();
    }

    public bool BorrowEquipment(int userId, int equipmentId, int days, out string message)
    {
        User? user = _users.FirstOrDefault(u => u.Id == userId);
        if (user == null)
        {
            message = "User not found.";
            return false;
        }

        Equipment? equipment = _equipment.FirstOrDefault(e => e.Id == equipmentId);
        if (equipment == null)
        {
            message = "Equipment not found.";
            return false;
        }

        if (equipment.Status != EquipmentStatus.Available)
        {
            message = "Equipment is not available.";
            return false;
        }

        int activeRentalsCount = _rentals.Count(r => r.User.Id == userId && !r.IsReturned);
        int limit = GetUserRentalLimit(user);

        if (activeRentalsCount >= limit)
        {
            message = $"User has reached the limit of active rentals ({limit}).";
            return false;
        }

        DateTime borrowDate = DateTime.Now.Date;
        DateTime dueDate = borrowDate.AddDays(days);

        Rental rental = new Rental(user, equipment, borrowDate, dueDate);
        _rentals.Add(rental);

        equipment.Status = EquipmentStatus.Borrowed;

        message = $"Equipment '{equipment.Name}' borrowed successfully by {user.FirstName} {user.LastName}.";
        return true;
    }

    public bool ReturnEquipment(int equipmentId, DateTime returnDate, out string message)
    {
        Rental? rental = _rentals.FirstOrDefault(r => r.Equipment.Id == equipmentId && !r.IsReturned);
        if (rental == null)
        {
            message = "Active rental for this equipment was not found.";
            return false;
        }

        decimal penalty = CalculatePenalty(rental.DueDate, returnDate.Date);

        rental.Return(returnDate.Date, penalty);
        rental.Equipment.Status = EquipmentStatus.Available;

        if (penalty > 0)
        {
            message = $"Equipment returned with delay. Penalty: {penalty} PLN.";
        }
        else
        {
            message = "Equipment returned on time.";
        }

        return true;
    }

    public bool MarkEquipmentUnavailable(int equipmentId, out string message)
    {
        Equipment? equipment = _equipment.FirstOrDefault(e => e.Id == equipmentId);
        if (equipment == null)
        {
            message = "Equipment not found.";
            return false;
        }

        if (equipment.Status == EquipmentStatus.Borrowed)
        {
            message = "Borrowed equipment cannot be marked as unavailable.";
            return false;
        }

        equipment.Status = EquipmentStatus.Unavailable;
        message = $"Equipment '{equipment.Name}' marked as unavailable.";
        return true;
    }

    public List<Rental> GetActiveRentalsForUser(int userId)
    {
        return _rentals
            .Where(r => r.User.Id == userId && !r.IsReturned)
            .ToList();
    }

    public List<Rental> GetOverdueRentals()
    {
        DateTime today = DateTime.Now.Date;

        return _rentals
            .Where(r => !r.IsReturned && r.DueDate < today)
            .ToList();
    }

    public string GenerateReport()
    {
        int totalEquipment = _equipment.Count;
        int availableEquipment = _equipment.Count(e => e.Status == EquipmentStatus.Available);
        int borrowedEquipment = _equipment.Count(e => e.Status == EquipmentStatus.Borrowed);
        int unavailableEquipment = _equipment.Count(e => e.Status == EquipmentStatus.Unavailable);
        int activeRentals = _rentals.Count(r => !r.IsReturned);
        int overdueRentals = GetOverdueRentals().Count;

        return
            "=== RENTAL REPORT ===\n" +
            $"Total equipment: {totalEquipment}\n" +
            $"Available equipment: {availableEquipment}\n" +
            $"Borrowed equipment: {borrowedEquipment}\n" +
            $"Unavailable equipment: {unavailableEquipment}\n" +
            $"Active rentals: {activeRentals}\n" +
            $"Overdue rentals: {overdueRentals}\n";
    }

    private int GetUserRentalLimit(User user)
    {
        return user.UserType switch
        {
            UserType.Student => StudentRentalLimit,
            UserType.Employee => EmployeeRentalLimit,
            _ => 0
        };
    }

    private decimal CalculatePenalty(DateTime dueDate, DateTime returnDate)
    {
        if (returnDate <= dueDate)
        {
            return 0;
        }

        int daysLate = (returnDate - dueDate).Days;
        return daysLate * PenaltyPerDay;
    }
}