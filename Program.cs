namespace RoomService
{
    public class Program
    {
        public static int? Option { get; set; }
        public static int NumberRoom { get; set; }
        public static int CapacityRoom { get; set; }
        public static int Number { get; set; }
        public static int? SearchRoom { get; set; }

        public static void Main()
        {
            while (true)
            {
                Menu();
                Console.Write("Choose an option: ");
                Option = Convert.ToInt32(Console.ReadLine());

                switch (Option)
                {
                    case 1:
                        Console.Write("Number of the room: ");
                        NumberRoom = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Capacity of the room: ");
                        CapacityRoom = Convert.ToInt32(Console.ReadLine());

                        Hotel.CreateRoom(NumberRoom, CapacityRoom);
                        break;
                    case 2:
                        Hotel.ShowRooms(SearchRoom);
                        Console.Write("Choose a room: ");
                        Number = Convert.ToInt32(Console.ReadLine());
                        Hotel.BookRoom(Number);
                        break;
                    case 3:
                        Hotel.ShowRooms(SearchRoom);
                        Console.Write("Choose a room: ");
                        Number = Convert.ToInt32(Console.ReadLine());
                        Hotel.VacateRom(Number);
                        break;
                    case 4:
                        Hotel.ShowRooms(SearchRoom);
                        break;
                    case 5:
                        return;
                }
            }
        }

        public static void Menu()
        {
            Console.WriteLine("\n1. Create a room");
            Console.WriteLine("2. Reserve a room");
            Console.WriteLine("3. Vacate a room");
            Console.WriteLine("4. Show rooms");
            Console.WriteLine("5. Exit\n");
        }
    }
}
