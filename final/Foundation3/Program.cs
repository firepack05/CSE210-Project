
using System;

class Program
{
    static void Main()
    {
        Address address = new Address(
            "100 College Street", "Wylie", "Texas", "USA");

        Lecture lecture = new Lecture(
            "Programming Lecture", "Learn about C#",
            "12/20/2026", "10:00 AM", address,
            "Mr. Smith", 100);

        Reception reception = new Reception(
            "Holiday Reception", "Meet and greet",
            "12/21/2026", "6:00 PM", address,
            "rsvp@example.com");

        OutdoorGathering outdoor = new OutdoorGathering(
            "Park Picnic", "Outdoor community gathering",
            "12/22/2026", "12:00 PM", address,
            "Sunny");

        Console.WriteLine("LECTURE");
        Console.WriteLine(lecture.GetFullDetails());

        Console.WriteLine("\nRECEPTION");
        Console.WriteLine(reception.GetFullDetails());

        Console.WriteLine("\nOUTDOOR EVENT");
        Console.WriteLine(outdoor.GetFullDetails());
    }
}
