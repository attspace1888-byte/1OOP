using System;

namespace SmartDelivery
{
    // 1) DeliveryAddress struct
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        // constructor: sets all the fields
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        // returns the whole address as one string
        public string GetFullAddress()
        {
            return BuildingNumber + " " + Street + ", " + City;
        }
    }

    // ---------- 2) Shipment struct ----------
    public struct Shipment
    {
        // private fields (nobody outside can touch them directly)
        private string _trackingCode;
        private string _description;
        private double _weight;
        private decimal _deliveryFee;

        // normal public property
        public DeliveryAddress Destination { get; set; }

        // read-only from outside (no set at all)
        public string TrackingCode
        {
            get { return _trackingCode; }
        }

        // read/write with validation
        public string Description
        {
            get { return _description; }
            set
            {
                // only accept the value if it is not empty
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
                // otherwise do nothing, so the old value stays
            }
        }

        public double Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }

        // public getter, private setter
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }

        // calculated when you ask for it, not stored anywhere
        public decimal EstimatedCost
        {
            get { return DeliveryFee + (decimal)Weight * 5; }
        }

        // ---------- 3) Constructors ----------

        // first constructor: only the tracking code, the rest are defaults
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        // second constructor: all the values
        public Shipment(string trackingCode, string description, double weight,
                        decimal deliveryFee, DeliveryAddress destination)
        {
            // In a struct, we first give every field a safe starting value.
            // This way we are allowed to use the properties below.
            Destination = destination;
            _trackingCode = "UNKNOWN";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;

            // tracking code has no setter, so we check it here
            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                _trackingCode = trackingCode;
            }

            // these use the validation inside the properties
            // (if a value is wrong, the safe starting value stays)
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        // ---------- 4) Methods ----------

        // changes the fee only if the new fee is bigger than 0
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public void PrintShipment()
        {
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Description   : " + Description);
            Console.WriteLine("Weight        : " + Weight + " kg");
            Console.WriteLine("Delivery Fee  : " + DeliveryFee);
            Console.WriteLine("Destination   : " + Destination.GetFullAddress());
            Console.WriteLine("Estimated Cost: " + EstimatedCost);
            Console.WriteLine("-----------------------------");
        }
    }

    // ---------- 5) DeliveryCenter struct ----------
    public struct DeliveryCenter
    {
        // holds up to 10 shipments
        private Shipment[] _shipments;

        // we need this constructor to create the array
        // (a parameterless struct constructor needs C# 10 / .NET 6 or newer)
        public DeliveryCenter()
        {
            _shipments = new Shipment[10];
        }

        // integer indexer: center[0], center[1], ...
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= _shipments.Length)
                {
                    return default; // bad index: return an empty shipment
                }
                return _shipments[index];
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                {
                    _shipments[index] = value;
                }
                // bad index: do nothing
            }
        }

        // string indexer: center["TRK-1"] searches by tracking code
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    // empty slots have TrackingCode = null, so skip them
                    if (_shipments[i].TrackingCode != null &&
                        _shipments[i].TrackingCode == trackingCode)
                    {
                        return _shipments[i];
                    }
                }
                return default; // not found
            }
        }

        // puts the shipment in the first empty slot
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i].TrackingCode == null) // empty slot
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false; // the center is full
        }
    }

    // ---------- 6) Main ----------
    internal class Program
    {
        static void Main(string[] args)
        {
            // a) create the center
            DeliveryCenter center = new DeliveryCenter();

            // b) + c) read 3 shipments and add them
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine("=== Shipment " + i + " ===");

                Console.Write("Tracking code: ");
                string code = Console.ReadLine();

                Console.Write("Description: ");
                string description = Console.ReadLine();

                double weight = ReadDouble("Weight (kg): ");
                decimal fee = ReadDecimal("Delivery fee: ");

                Console.Write("City: ");
                string city = Console.ReadLine();

                Console.Write("Street: ");
                string street = Console.ReadLine();

                int building = ReadInt("Building number: ");

                DeliveryAddress address = new DeliveryAddress(city, street, building);
                Shipment shipment = new Shipment(code, description, weight, fee, address);

                if (!center.AddShipment(shipment))
                {
                    Console.WriteLine("Delivery center is full!");
                }
                Console.WriteLine();
            }

            // d) print the 3 shipments with the integer indexer
            Console.WriteLine("===== All Shipments =====");
            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
            }

            // e) ask for a tracking code
            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine();

            // f) + g) search with the string indexer
            Shipment found = center[searchCode];
            if (found.TrackingCode != null)
            {
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // h) show that structs are copied (value type)
            Console.WriteLine();
            Console.WriteLine("===== Struct copy demo =====");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir St", 10);
            DeliveryAddress copy = original;   // this makes a separate copy
            copy.City = "Alexandria";          // we change only the copy
            copy.BuildingNumber = 99;

            Console.WriteLine("Original: " + original.GetFullAddress());
            Console.WriteLine("Copy    : " + copy.GetFullAddress());
            // the original did not change
        }

        // small helpers: keep asking until the user types a valid number
        static int ReadInt(string message)
        {
            int number;
            Console.Write(message);
            while (!int.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Not a number, try again: ");
            }
            return number;
        }

        static double ReadDouble(string message)
        {
            double number;
            Console.Write(message);
            while (!double.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Not a number, try again: ");
            }
            return number;
        }

        static decimal ReadDecimal(string message)
        {
            decimal number;
            Console.Write(message);
            while (!decimal.TryParse(Console.ReadLine(), out number))
            {
                Console.Write("Not a number, try again: ");
            }
            return number;
        }
    }
}