using System;

//////////////////////////////////////////////////////////////
// Part 01 
//////////////////////////////////////////////////////////////

/*
Q1:
An interface in C# is a contract that defines methods/properties
without implementation. Any class implementing it must provide
implementations for all members.

Why use interfaces instead of concrete classes?

1) Loose Coupling → Reduces dependency between classes.
2) Polymorphism → Allows treating different objects uniformly.
3) Extensibility → New implementations can be added easily.
4) Testability → Easier to mock in unit testing.
*/


/*
Q2:

a) Problem:
Both interfaces have a method named Greet().
The class provides only one implementation,
so both interfaces share the same behavior.

b) Fix:
Use Explicit Interface Implementation:

void IEnglishSpeaker.Greet() { Console.WriteLine("Hello"); }
void IArabicSpeaker.Greet() { Console.WriteLine("Ahlan"); }

This technique is called:
Explicit Interface Implementation.

c) After using explicit implementation,
you CANNOT call translator.Greet() directly.

You must cast:

IEnglishSpeaker eng = translator;
eng.Greet();

IArabicSpeaker ar = translator;
ar.Greet();
*/


/*
Q4:

Output:
Dev - Testing
QA - Testing

Reason:
MemberwiseClone() performs a shallow copy.

Title (string) is copied independently.
Dept (reference type) is shared between objects.

Changing Dept.Name affects both objects.
*/

//////////////////////////////////////////////////////////////
// Part 02 
//////////////////////////////////////////////////////////////

class Program
{
    static void Main()
    {
        Cinema cinema = new Cinema("IMAX Cinema");
        cinema.OpenCinema();

        StandardTicket t1 = new StandardTicket("Inception", 80, "A5");
        VIPTicket t2 = new VIPTicket("Avengers", 200, true);
        IMAXTicket t3 = new IMAXTicket("Dune", 130, true);

        t1.Book();
        t2.Book();
        t3.Book();

        cinema.AddTicket(t1);
        cinema.AddTicket(t2);
        cinema.AddTicket(t3);

        cinema.PrintAllTickets();

        Console.WriteLine("\n--- Clone Test ---");

        VIPTicket clone = (VIPTicket)t2.Clone();
        clone.MovieName = "Interstellar";

        Console.WriteLine("Original:");
        t2.Print();

        Console.WriteLine("Clone:");
        clone.Print();

        Console.WriteLine("\n--- After Cancellation ---");
        t1.Cancel();
        t1.Print();

        Console.WriteLine("\n--- BookingHelper.PrintAll ---");
        IPrintable[] arr = { t1, t2, t3 };
        BookingHelper.PrintAll(arr);

        cinema.CloseCinema();
    }
}

//////////////////////////////////////////////////////////////
// Interfaces
//////////////////////////////////////////////////////////////

public interface IPrintable
{
    void Print();
}

public interface IBookable
{
    bool Book();
    bool Cancel();
    bool IsBooked { get; }
}

//////////////////////////////////////////////////////////////
// Base Ticket Class
//////////////////////////////////////////////////////////////

public abstract class Ticket : IPrintable, IBookable, ICloneable
{
    private static int counter = 0;

    public int TicketId { get; }
    public string MovieName { get; set; }

    protected decimal price;
    public decimal Price
    {
        get => price;
        set { if (value > 0) price = value; }
    }

    public decimal PriceAfterTax => Price * 1.14m;

    public bool IsBooked { get; private set; }

    public Ticket(string movie, decimal price)
    {
        MovieName = movie;
        Price = price;
        counter++;
        TicketId = counter;
    }

    public bool Book()
    {
        if (IsBooked) return false;
        IsBooked = true;
        return true;
    }

    public bool Cancel()
    {
        if (!IsBooked) return false;
        IsBooked = false;
        return true;
    }

    public abstract void Print();
    public abstract object Clone();
}

//////////////////////////////////////////////////////////////
// Standard Ticket
//////////////////////////////////////////////////////////////

public class StandardTicket : Ticket
{
    public string SeatNumber { get; set; }

    public StandardTicket(string movie, decimal price, string seat)
        : base(movie, price)
    {
        SeatNumber = seat;
    }

    public override void Print()
    {
        Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | Standard | Seat: {SeatNumber} | Price: {Price} | After Tax: {PriceAfterTax:F2} | Booked: {(IsBooked ? "Yes" : "No")}");
    }

    public override object Clone()
    {
        return new StandardTicket(MovieName, Price, SeatNumber);
    }
}

//////////////////////////////////////////////////////////////
// VIP Ticket
//////////////////////////////////////////////////////////////

public class VIPTicket : Ticket
{
    public bool LoungeAccess { get; set; }
    public decimal ServiceFee { get; } = 50;

    public VIPTicket(string movie, decimal price, bool lounge)
        : base(movie, price)
    {
        LoungeAccess = lounge;
    }

    public override void Print()
    {
        Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | VIP | Lounge: {(LoungeAccess ? "Yes" : "No")} | Fee: {ServiceFee} | Price: {Price} | After Tax: {PriceAfterTax:F2} | Booked: {(IsBooked ? "Yes" : "No")}");
    }

    public override object Clone()
    {
        return new VIPTicket(MovieName, Price, LoungeAccess);
    }
}

//////////////////////////////////////////////////////////////
// IMAX Ticket
//////////////////////////////////////////////////////////////

public class IMAXTicket : Ticket
{
    public bool Is3D { get; set; }

    public IMAXTicket(string movie, decimal price, bool is3D)
        : base(movie, price)
    {
        Is3D = is3D;
    }

    public override void Print()
    {
        Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | IMAX | 3D: {(Is3D ? "Yes" : "No")} | Price: {Price} | After Tax: {PriceAfterTax:F2} | Booked: {(IsBooked ? "Yes" : "No")}");
    }

    public override object Clone()
    {
        return new IMAXTicket(MovieName, Price, Is3D);
    }
}

//////////////////////////////////////////////////////////////
// Cinema
//////////////////////////////////////////////////////////////

public class Cinema
{
    private Ticket[] tickets = new Ticket[20];
    private Projector projector = new Projector();
    public string Name { get; }

    public Cinema(string name)
    {
        Name = name;
    }

    public void AddTicket(Ticket t)
    {
        for (int i = 0; i < tickets.Length; i++)
        {
            if (tickets[i] == null)
            {
                tickets[i] = t;
                break;
            }
        }
    }

    public void PrintAllTickets()
    {
        Console.WriteLine("\n--- All Tickets ---");
        foreach (var t in tickets)
        {
            if (t != null)
                t.Print();
        }
    }

    public void OpenCinema()
    {
        Console.WriteLine("=== Cinema Opened ===");
        projector.Start();
    }

    public void CloseCinema()
    {
        Console.WriteLine("=== Cinema Closed ===");
        projector.Stop();
    }
}

//////////////////////////////////////////////////////////////
// Projector
//////////////////////////////////////////////////////////////

public class Projector
{
    public void Start() => Console.WriteLine("Projector started.");
    public void Stop() => Console.WriteLine("Projector stopped.");
}

//////////////////////////////////////////////////////////////
// Booking Helper
//////////////////////////////////////////////////////////////

public static class BookingHelper
{
    public static void PrintAll(IPrintable[] items)
    {
        foreach (var item in items)
            item.Print();
    }
}