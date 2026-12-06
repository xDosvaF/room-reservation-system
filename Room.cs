namespace RoomService
{
    public class Room
    {
        private int Number { get; set; }
        private int Capacity { get; set; }
        private bool ItsOccupied { get; set; }

        public Room(int _Number, int _Capacity)
        {
            Number = _Number;
            Capacity = _Capacity;
            ItsOccupied = false;
        }

        public int GetNumber() => Number;

        public void Reserve()
        {
            if (ItsOccupied != false)
            {
                Console.WriteLine("\nIt's occupied!\n");
                return;
            }
            ItsOccupied = true;
            Console.WriteLine("\nReservation Successfull!\n");
        }

        public void Vacate()
        {
            if (ItsOccupied != true)
            {
                Console.WriteLine("\nIt's not occupied\n");
                return;
            }
            Console.WriteLine("\nVacation Successfull!\n");
            ItsOccupied = false;
        }

        public void ShowInformation()
        {
            Console.WriteLine("\nNumber: " + Number);
            Console.WriteLine("Capacity: " + Capacity);
            Console.WriteLine("ItsOccupied: " + ItsOccupied + "\n");
        }
    }
}
