using APBD_Cw2_s33262.Models;
using APBD_Cw2_s33262.Services;

namespace APBD_Cw2_s33262;

public class Program
{
    public static void Main(string[] args)
    {
        RentalService rentalService = new RentalService();

        Student student1 = new Student("Jan", "Kowalski");
        Student student2 = new Student("Anna", "Nowak");
        Employee employee1 = new Employee("Piotr", "Zielinski");

        rentalService.AddUser(student1);
        rentalService.AddUser(student2);
        rentalService.AddUser(employee1);

        Laptop laptop1 = new Laptop("Dell Latitude", 16, "Intel i5");
        Laptop laptop2 = new Laptop("Lenovo ThinkPad", 32, "Intel i7");
        Projector projector1 = new Projector("Epson X1", "1920x1080", 3500);
        Camera camera1 = new Camera("Canon EOS", 24, "Zoom");
        Camera camera2 = new Camera("Nikon D3500", 20, "Prime");

        rentalService.AddEquipment(laptop1);
        rentalService.AddEquipment(laptop2);
        rentalService.AddEquipment(projector1);
        rentalService.AddEquipment(camera1);
        rentalService.AddEquipment(camera2);

        Console.WriteLine("=== USERS ===");
        foreach (User user in rentalService.GetAllUsers())
        {
            Console.WriteLine(user);
        }

        Console.WriteLine();
        Console.WriteLine("=== ALL EQUIPMENT ===");
        foreach (Equipment equipment in rentalService.GetAllEquipment())
        {
            Console.WriteLine(equipment);
        }

        Console.WriteLine();
        Console.WriteLine("=== MARK ONE EQUIPMENT AS UNAVAILABLE ===");
        rentalService.MarkEquipmentUnavailable(camera2.Id, out string unavailableMessage);
        Console.WriteLine(unavailableMessage);

        Console.WriteLine();
        Console.WriteLine("=== AVAILABLE EQUIPMENT ===");
        foreach (Equipment equipment in rentalService.GetAvailableEquipment())
        {
            Console.WriteLine(equipment);
        }

        Console.WriteLine();
        Console.WriteLine("=== CORRECT BORROWING ===");
        rentalService.BorrowEquipment(student1.Id, laptop1.Id, 3, out string borrowMessage1);
        Console.WriteLine(borrowMessage1);

        Console.WriteLine();
        Console.WriteLine("=== SECOND BORROWING FOR THE SAME STUDENT ===");
        rentalService.BorrowEquipment(student1.Id, projector1.Id, 2, out string borrowMessage2);
        Console.WriteLine(borrowMessage2);

        Console.WriteLine();
        Console.WriteLine("=== INVALID OPERATION - STUDENT LIMIT EXCEEDED ===");
        bool thirdBorrowResult = rentalService.BorrowEquipment(student1.Id, camera1.Id, 1, out string borrowMessage3);
        Console.WriteLine(borrowMessage3);

        Console.WriteLine();
        Console.WriteLine("=== INVALID OPERATION - UNAVAILABLE EQUIPMENT ===");
        bool unavailableBorrowResult = rentalService.BorrowEquipment(employee1.Id, camera2.Id, 2, out string borrowMessage4);
        Console.WriteLine(borrowMessage4);

        Console.WriteLine();
        Console.WriteLine("=== BORROW FOR EMPLOYEE ===");
        rentalService.BorrowEquipment(employee1.Id, laptop2.Id, 0, out string borrowMessage5);
        Console.WriteLine(borrowMessage5);

        Console.WriteLine();
        Console.WriteLine("=== ACTIVE RENTALS FOR STUDENT ===");
        foreach (Rental rental in rentalService.GetActiveRentalsForUser(student1.Id))
        {
            Console.WriteLine(rental);
        }

        Console.WriteLine();
        Console.WriteLine("=== RETURN ON TIME ===");
        rentalService.ReturnEquipment(laptop1.Id, DateTime.Now.Date, out string returnMessage1);
        Console.WriteLine(returnMessage1);

        Console.WriteLine();
        Console.WriteLine("=== LATE RETURN WITH PENALTY ===");
        rentalService.ReturnEquipment(laptop2.Id, DateTime.Now.Date.AddDays(1), out string returnMessage2);
        Console.WriteLine(returnMessage2);

        Console.WriteLine();
        Console.WriteLine("=== OVERDUE RENTALS ===");
        foreach (Rental rental in rentalService.GetOverdueRentals())
        {
            Console.WriteLine(rental);
        }

        Console.WriteLine();
        Console.WriteLine(rentalService.GenerateReport());
    }
}