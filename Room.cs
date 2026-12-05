using System;

namespace RoomService
{
    public class Room
    {
        private int Number { get; set; }
        private int Capacity { get; set; }
        private bool ItsOccupied { get; set; }

        public void Reserve()
        {
            if (ItsOccupied != false)
            {
                Console.WriteLine("It's occupied!");
                return;
            }
            ItsOccupied = true;
            Console.WriteLine("Reservation Successful!");
        }

        public void Vacate()
        {
            if (ItsOccupied != true)
            {
                Console.WriteLine("It's not occupied");
                return;
            }
            ItsOccupied = false;
        }

        public void ShowInformation()
        {
            Console.WriteLine("Number: " + Number);
            Console.WriteLine("Capacity: " + Capacity);
            Console.WriteLine("ItsOccupied: " + ItsOccupied);
        }
    }
}
