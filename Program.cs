using System;
using System.Collections.Generic;

public class Room
{
    public int RoomNumber { get; set; }
    public string RoomType { get; set; }
}

public class Guest
{
    public int GuestID { get; set; }
    public string Name { get; set; }
    public List<Room> BookedRooms { get; set; }

    public Guest()
    {
        BookedRooms = new List<Room>();
    }

    public void BookRoom(Room room)
    {
        BookedRooms.Add(room);
    }
}

public class Hotel
{
    public List<Guest> Guests { get; set; }
    public List<Room> Rooms { get; set; }

    public Hotel()
    {
        Guests = new List<Guest>();
        Rooms = new List<Room>();
    }

    public void AddGuest(Guest guest)
    {
        Guests.Add(guest);
    }

    public void AddRoom(Room room)
    {
        Rooms.Add(room);
    }
}

class Program
{
    static void Main()
    {
        Hotel hotel = new Hotel();

        // Create 2 guests
        Guest guest1 = new Guest { GuestID = 1, Name = "Ramdoma Nethmi" };
        Guest guest2 = new Guest { GuestID = 2, Name = "Ayesha Gunapala" };
        hotel.AddGuest(guest1);
        hotel.AddGuest(guest2);

        // Create 2 rooms
        Room room1 = new Room { RoomNumber = 101, RoomType = "Single" };
        Room room2 = new Room { RoomNumber = 102, RoomType = "Double" };
        hotel.AddRoom(room1);
        hotel.AddRoom(room2);

        // Book rooms for the guests
        guest1.BookRoom(room1);
        guest2.BookRoom(room2);

        // Print guest names and their booked room numbers and types
        foreach (var guest in hotel.Guests)
        {
            Console.WriteLine($"Guest: {guest.Name}");
            foreach (var room in guest.BookedRooms)
            {
                Console.WriteLine($"  Room Number: {room.RoomNumber}, Type: {room.RoomType}");
            }
        }
    }
}
