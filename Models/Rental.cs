namespace APBD_Cw2_s33262.Models;

public class Rental
{
    public User User { get; }
    public Equipment Equipment { get; }
    public DateTime BorrowDate { get; }
    public DateTime DueDate { get; }
    public DateTime? ReturnDate { get; private set; }
    public decimal Penalty { get; private set; }

    public bool IsReturned => ReturnDate.HasValue;
    public bool WasReturnedOnTime => IsReturned && ReturnDate.Value <= DueDate;

    public Rental(User user, Equipment equipment, DateTime borrowDate, DateTime dueDate)
    {
        User = user;
        Equipment = equipment;
        BorrowDate = borrowDate;
        DueDate = dueDate;
        ReturnDate = null;
        Penalty = 0;
    }

    public void Return(DateTime returnDate, decimal penalty)
    {
        ReturnDate = returnDate;
        Penalty = penalty;
    }

    public override string ToString()
    {
        string returnInfo = IsReturned
            ? $"Returned: {ReturnDate:yyyy-MM-dd}, Penalty: {Penalty} PLN"
            : "Not returned yet";

        return $"User: {User.FirstName} {User.LastName}, Equipment: {Equipment.Name}, Borrowed: {BorrowDate:yyyy-MM-dd}, Due: {DueDate:yyyy-MM-dd}, {returnInfo}";
    }
}