namespace RoomService
{
    public class Hotel
    {
        public static List<Room> ListRoom { get; set; } = new List<Room>();

        public static void CreateRoom(int number, int capacity)
        {
            if (number < 1)
            {
                Console.WriteLine("\nEnter a number greater than 0");
                return;
            }

            if (capacity < 1)
            {
                Console.WriteLine("\nEnter a number greater than 0");
                return;
            }

            var DuplicateRoom = ListRoom.Where(r => r.GetNumber() == number);
            if (DuplicateRoom.Any())
            {
                Console.WriteLine("The room already exists");
                return;
            }
            var room = new Room(number, capacity);
            ListRoom.Add(room);
            Console.WriteLine("\nCreate Room Succesfully!");
        }

        public static void VacateRom(int NumberRoom)
        {
            var rooms = ListRoom.Where(p => p.GetNumber() == NumberRoom);

            if (!rooms.Any())
            {
                Console.WriteLine("Room not found");
                return;
            }

            foreach (var room in rooms)
            {
                room.Vacate();
            }
        }

        public static void BookRoom(int NumberRoom)
        {
            var rooms = ListRoom.Where(p => p.GetNumber() == NumberRoom);

            if (!rooms.Any())
            {
                Console.WriteLine("Room not found");
                return;
            }

            foreach (var room in rooms)
            {
                room.Reserve();
            }
        }

        public static void ShowRooms(int? search)
        {
            if (search is null)
            {
                foreach (var room in ListRoom)
                {
                    room.ShowInformation();
                }
                return;
            }

            var rooms = ListRoom.Where(r => r.GetNumber() == search);

            if (rooms.Any())
            {
                Console.WriteLine("Room not found");
                return;
            }

            foreach (var room in rooms)
            {
                room.ShowInformation();
            }
        }
    }
}
