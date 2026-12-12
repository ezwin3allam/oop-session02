using System;

namespace OOP_Session02_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region 1

            // a) class is reference type, so when u copy it both variables point to the same object and changing one changes the other,
            // struct is value type, so when u copy it u get a new copy, also class supports inheritance but struct doesnt


            // b) because large apps need inheritance to reuse code, and struct cant do that,
            // also copying big structs every time is slow, but with class only the reference is copied

            #endregion


            #region 2

            /* a) Shipment is the parent class
             *
             * b) ExpressShipment is the child class
             *
             * c) it inherits TrackingCode from Shipment (constructors are not inherited)
             *
             * d) because u write the code one time in the parent and all the child classes use it,
             * so if something needs to change u change it in one place only instead of every class
            */

            #endregion


            #region Part 2

            DeliveryCenter center = new DeliveryCenter();

            Console.WriteLine("Enter Delivery Center Name:");
            center.CenterName = Console.ReadLine();
            Console.WriteLine();

            for (int i = 1; i <= 3; i++)
            {
                if (i == 1)
                    Console.WriteLine("Enter Standard Shipment Data");
                else if (i == 2)
                    Console.WriteLine("Enter Express Shipment Data");
                else
                    Console.WriteLine("Enter International Shipment Data");

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine();
                Console.Write("Description: ");
                string description = Console.ReadLine();
                Console.Write("Weight: ");
                decimal weight = decimal.Parse(Console.ReadLine());
                Console.Write("Delivery Fee: ");
                decimal fee = decimal.Parse(Console.ReadLine());
                Console.Write("City: ");
                string city = Console.ReadLine();
                Console.Write("Street: ");
                string street = Console.ReadLine();
                Console.Write("Building Number: ");
                int building = int.Parse(Console.ReadLine());

                DeliveryAddress address = new DeliveryAddress(city, street, building);
                Shipment shipment;

                if (i == 1)
                {
                    shipment = new StandardShipment(code, description, weight, fee, address);
                }
                else if (i == 2)
                {
                    Console.Write("Extra Fee: ");
                    decimal extraFee = decimal.Parse(Console.ReadLine());

                    shipment = new ExpressShipment(code, description, weight, fee, address, extraFee);
                }
                else
                {
                    Console.Write("Destination Country: ");
                    string country = Console.ReadLine();
                    Console.Write("Customs Fee: ");
                    decimal customsFee = decimal.Parse(Console.ReadLine());

                    shipment = new InternationalShipment(code, description, weight, fee, address, country, customsFee);
                }

                if (center.AddShipment(shipment))
                    Console.WriteLine("\nShipment Added Successfully.\n");
                else
                    Console.WriteLine("\nDelivery center is full.\n");
            }

            Console.WriteLine("========================================");
            Console.WriteLine($"Delivery Center : {center.CenterName}");
            Console.WriteLine("========================================");
            center.PrintAllShipments();

            Console.Write("\nEnter a tracking code to search: ");
            Shipment found = center[Console.ReadLine()];

            if (found != null)
                Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
            else
                Console.WriteLine("Shipment not found");

            Console.WriteLine("\nEnter Tracking Code to Remove:");
            string codeToRemove = Console.ReadLine();

            if (center.RemoveShipment(codeToRemove))
                Console.WriteLine("\nShipment Removed Successfully.\n");
            else
                Console.WriteLine("\nShipment not found.\n");

            Console.WriteLine("========================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("========================================");
            center.PrintAllShipments();

            #endregion

        }

        #region delivery address struct
        public struct DeliveryAddress
        {
            public string City;
            public string Street;

            public int BuildingNumber;

            public DeliveryAddress(string city, string street, int buildingNumber)
            {
                City = city;
                Street = street;
                BuildingNumber = buildingNumber;
            }

            public string GetFullAddress()
            {

                return $"{BuildingNumber} {Street}, {City}";

            }

        }

        #endregion



        #region shipment class
        public class Shipment
        {
            private string trackingCode;
            private string description;
            private decimal weight;
            private decimal deliveryFee;

            public Shipment(string trackingCode) : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
            {
            }

            public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;
            }

            public string TrackingCode
            {
                get { return trackingCode; }
                private set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        trackingCode = value;
                }
            }

            public string Description
            {
                get { return description; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        description = value;
                }
            }

            public decimal Weight
            {
                get { return weight; }
                set
                {
                    if (value > 0)
                        weight = value;
                }
            }

            public decimal DeliveryFee
            {
                get { return deliveryFee; }
                private set
                {
                    if (value > 0)
                        deliveryFee = value;
                }
            }

            public DeliveryAddress Destination { get; set; }

            public virtual decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5); }
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                    DeliveryFee = newFee;
            }

            public virtual void PrintShipment()
            {
                Console.WriteLine($"Tracking Code : {TrackingCode}");
                Console.WriteLine($"Description   : {Description}");
                Console.WriteLine($"Weight        : {Weight} KG");
                Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
                Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            }
        }

        #endregion



        #region standard shipment class
        public class StandardShipment : Shipment
        {
            public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Standard Shipment\n");
                base.PrintShipment();
            }
        }

        #endregion



        #region express shipment class
        public class ExpressShipment : Shipment
        {
            private decimal extraFee;

            public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                ExtraFee = extraFee;
            }

            public decimal ExtraFee
            {
                get { return extraFee; }
                set
                {
                    if (value >= 0)
                        extraFee = value;
                }
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + ExtraFee; }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Express Shipment\n");
                Console.WriteLine($"Tracking Code : {TrackingCode}");
                Console.WriteLine($"Description   : {Description}");
                Console.WriteLine($"Weight        : {Weight} KG");
                Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
                Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
                Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            }
        }

        #endregion



        #region international shipment class
        public class InternationalShipment : Shipment
        {
            private string destinationCountry;
            private decimal customsFee;

            public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                DestinationCountry = destinationCountry;
                CustomsFee = customsFee;
            }

            public string DestinationCountry
            {
                get { return destinationCountry; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        destinationCountry = value;
                }
            }

            public decimal CustomsFee
            {
                get { return customsFee; }
                set
                {
                    if (value >= 0)
                        customsFee = value;
                }
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + CustomsFee; }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("International Shipment\n");
                Console.WriteLine($"Tracking Code       : {TrackingCode}");
                Console.WriteLine($"Description         : {Description}");
                Console.WriteLine($"Weight              : {Weight} KG");
                Console.WriteLine($"Delivery Fee        : {DeliveryFee} EGP");
                Console.WriteLine($"Destination Country : {DestinationCountry}");
                Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
                Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
            }
        }

        #endregion



        #region deliverycenter class
        public class DeliveryCenter
        {
            private Shipment[] shipments;
            private int count;

            public DeliveryCenter()
            {
                shipments = new Shipment[20];
                count = 0;
            }

            public string CenterName { get; set; }

            public Shipment this[int index]
            {
                get
                {
                    if (index < 0 || index >= count)
                        return null;

                    return shipments[index];
                }
                set
                {
                    if (index < 0 || index >= count)
                        return;

                    shipments[index] = value;
                }
            }

            public Shipment this[string trackingCode]
            {
                get
                {
                    for (int i = 0; i < count; i++)
                    {
                        if (shipments[i].TrackingCode == trackingCode)
                            return shipments[i];
                    }

                    return null;
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                if (count >= shipments.Length)
                    return false;

                shipments[count] = shipment;
                count++;
                return true;
            }

            public bool RemoveShipment(string trackingCode)
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        for (int j = i; j < count - 1; j++)
                        {
                            shipments[j] = shipments[j + 1];
                        }

                        shipments[count - 1] = null;
                        count--;
                        return true;
                    }
                }

                return false;
            }

            public void PrintAllShipments()
            {
                for (int i = 0; i < count; i++)
                {
                    shipments[i].PrintShipment();

                    if (i < count - 1)
                        Console.WriteLine("\n----------------------------------------\n");
                }
            }
        }
        #endregion



    }
}
