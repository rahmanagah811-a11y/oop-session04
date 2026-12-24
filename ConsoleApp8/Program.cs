namespace ConsoleApp8
{
    using System;
    using System.Text.RegularExpressions;

    namespace SmartDeliverySystem
    {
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

        // Q1
        public abstract class Shipment
        {
            private string _trackingCode = "Unknown";
            private string _description = "Unknown";
            private decimal _weight = 1;
            private decimal _deliveryFee = 50;

            public string TrackingCode
            {
                get { return _trackingCode; }
                private set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        _trackingCode = value;
                }
            }

            public string Description
            {
                get { return _description; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        _description = value;
                }
            }

            public decimal Weight
            {
                get { return _weight; }
                set
                {
                    if (value > 0)
                        _weight = value;
                }
            }

            public decimal DeliveryFee
            {
                get { return _deliveryFee; }
                private set
                {
                    if (value > 0)
                        _deliveryFee = value;
                }
            }

            public DeliveryAddress Destination { get; set; }

            protected Shipment(string trackingCode)
                : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
            {
            }

            protected Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            {
                TrackingCode = trackingCode;
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;
            }

            public void UpdateDeliveryFee(decimal newFee)
            {
                if (newFee > 0)
                    DeliveryFee = newFee;
            }

            // OOP03 - Q1
            public void UpdateWeight(decimal newWeight)
            {
                if (newWeight > 0)
                    Weight = newWeight;
            }

            public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
            {
                if (newWeight > 0 && extraPackingWeight >= 0)
                    Weight = newWeight + extraPackingWeight;
            }

            protected void PrintCommonDetails(int width = 14)
            {
                PrintLine("Tracking Code", TrackingCode, width);
                PrintLine("Description", Description, width);
                PrintLine("Weight", $"{Weight} KG", width);
                PrintLine("Delivery Fee", $"{DeliveryFee} EGP", width);
            }

            protected static void PrintLine(string label, object value, int width = 14)
            {
                Console.WriteLine($"{label.PadRight(width)}: {value}");
            }

            // Theoretical Q1
            // a) What is Abstraction in Object-Oriented Programming?
            // Abstraction means hiding the implementation details and exposing only the essential features
            // of an object. We define what an object can do (its members and contract) without
            // specifying how it does it. In C# it is achieved using abstract classes and interfaces.
            // For example, Shipment declares that every shipment has an EstimatedCost and can print itself,
            // but each shipment type decides how it does that.
            //
            // b) Why is abstraction considered one of the four pillars of OOP?
            // It reduces complexity because the code that uses an object only needs to know what it does,
            // not how it works internally. It allows writing code against general types (abstract classes
            // or interfaces), so new types can be added without changing the code that uses them.
            // It also enforces a common contract on all the related classes and makes the code
            // loosely coupled, easier to maintain and easier to extend.

            // Q2
            public abstract decimal EstimatedCost { get; }

            public abstract void PrintShipment();

            // Theoretical Q2
            // a) What is the difference between an Abstract Class and an Interface?
            // An abstract class can't be instantiated, but it can contain fields, constructors, properties,
            // access modifiers, and both abstract members (no body) and normal members (with a body).
            // It is used to share common code and state between closely related classes ("is-a" relationship).
            // An interface only defines a contract (members without implementation) and has no fields or constructors.
            // It describes a capability that any class can implement ("can-do" relationship).
            // A class can inherit from only one class, but it can implement many interfaces.
            //
            // b) When would you choose an Interface instead of an Abstract Class?
            // When unrelated classes need to share the same capability (like ITrackable or IInsurable),
            // when a class needs to follow more than one contract, when there is no common code or state
            // to share, or when we want loosely coupled code that depends only on a contract.
            //
            // c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            // No, C# doesn't support multiple inheritance of classes, so a class can inherit from only
            // one class (abstract or not). Yes, a class can implement multiple interfaces,
            // for example: StandardShipment : Shipment, ITrackable, IInsurable.
        }

        // Q3
        public class StandardShipment : Shipment, ITrackable, IInsurable
        {
            public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5); }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Standard Shipment");
                Console.WriteLine();
                PrintCommonDetails();
                PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
            }

            public string GetTrackingStatus()
            {
                return $"Shipment {TrackingCode} is Ready.";
            }

            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.05m;
            }
        }

        public class ExpressShipment : Shipment, ITrackable, IInsurable
        {
            private decimal _extraFee;

            public decimal ExtraFee
            {
                get { return _extraFee; }
                set
                {
                    if (value >= 0)
                        _extraFee = value;
                }
            }

            public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                ExtraFee = extraFee;
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + ExtraFee; }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Express Shipment");
                Console.WriteLine();
                PrintCommonDetails();
                PrintLine("Extra Fee", $"{ExtraFee} EGP");
                PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
            }

            public string GetTrackingStatus()
            {
                return $"Shipment {TrackingCode} is Out for Delivery.";
            }

            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.08m;
            }
        }

        public class InternationalShipment : Shipment, ITrackable, IInsurable
        {
            private string _destinationCountry = "Unknown";
            private decimal _customsFee;

            public string DestinationCountry
            {
                get { return _destinationCountry; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        _destinationCountry = value;
                }
            }

            public decimal CustomsFee
            {
                get { return _customsFee; }
                set
                {
                    if (value >= 0)
                        _customsFee = value;
                }
            }

            public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
                DestinationCountry = destinationCountry;
                CustomsFee = customsFee;
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + CustomsFee; }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("International Shipment");
                Console.WriteLine();
                PrintCommonDetails(21);
                PrintLine("Destination Country", DestinationCountry, 21);
                PrintLine("Customs Fee", $"{CustomsFee} EGP", 21);
                PrintLine("Estimated Cost", $"{EstimatedCost} EGP", 21);
            }

            public string GetTrackingStatus()
            {
                return $"Shipment {TrackingCode} has been Delivered.";
            }

            public decimal CalculateInsurance()
            {
                return EstimatedCost * 0.12m;
            }

            // OOP03 - Q9
            public virtual void GenerateCustomsReport()
            {
                Console.WriteLine($"Customs Report - Shipment {TrackingCode}");
                Console.WriteLine($"Destination Country: {DestinationCountry}");
                Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
            }
        }

        // OOP03 - Q8
        public sealed class CompletedShipment : Shipment, ITrackable
        {
            public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
            {
            }

            public override decimal EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5); }
            }

            public override void PrintShipment()
            {
                Console.WriteLine("Completed Shipment");
                Console.WriteLine();
                PrintCommonDetails();
                PrintLine("Estimated Cost", $"{EstimatedCost} EGP");
            }

            public string GetTrackingStatus()
            {
                return $"Shipment {TrackingCode} has been Delivered.";
            }
        }

        // OOP03 - Q9
        public class PriorityInternationalShipment : InternationalShipment
        {
            public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
                : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
            {
            }

            public sealed override void GenerateCustomsReport()
            {
                Console.WriteLine($"Priority Customs Report - Shipment {TrackingCode}");
                Console.WriteLine($"Destination Country: {DestinationCountry}");
                Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
            }
        }

        // Q4
        public interface ITrackable
        {
            string GetTrackingStatus();
        }

        // Q5
        public interface IInsurable
        {
            decimal CalculateInsurance();
        }

        // Q6
        public class DeliveryReport
        {
            public void PrintShipment(ITrackable shipment)
            {
                if (shipment == null)
                    return;

                Console.WriteLine(shipment.GetTrackingStatus());
            }

            public void PrintInsurance(IInsurable shipment)
            {
                if (shipment == null)
                    return;

                string name = Regex.Replace(shipment.GetType().Name, "(?<!^)([A-Z])", " $1");
                Console.WriteLine($"{name} Insurance : {shipment.CalculateInsurance():F2} EGP");
            }
        }

        // OOP03 - Q5
        public class Driver
        {
            public int DriverId { get; set; }
            public string FullName { get; set; }
            public string PhoneNumber { get; set; }

            public Driver(int driverId, string fullName, string phoneNumber)
            {
                DriverId = driverId;
                FullName = fullName;
                PhoneNumber = phoneNumber;
            }
        }

        // OOP03 - Q7
        public static class DeliveryHelper
        {
            public static void PrintShipmentDetails(Shipment shipment)
            {
                if (shipment == null)
                    return;

                shipment.PrintShipment();
            }
        }

        // Q7
        public class DeliveryCenter
        {
            private Shipment[] _shipments = new Shipment[20];

            public string CenterName { get; set; } = "Unknown";

            // OOP03 - Q5
            public Driver Driver { get; set; }

            public Shipment this[int index]
            {
                get
                {
                    if (index < 0 || index >= _shipments.Length)
                        return null;

                    return _shipments[index];
                }
                set
                {
                    if (index >= 0 && index < _shipments.Length)
                        _shipments[index] = value;
                }
            }

            public Shipment this[string trackingCode]
            {
                get
                {
                    for (int i = 0; i < _shipments.Length; i++)
                    {
                        if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                            return _shipments[i];
                    }

                    return null;
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                if (shipment == null)
                    return false;

                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] == null)
                    {
                        _shipments[i] = shipment;
                        return true;
                    }
                }

                return false;
            }

            public bool RemoveShipment(string trackingCode)
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] != null && _shipments[i].TrackingCode == trackingCode)
                    {
                        _shipments[i] = null;
                        return true;
                    }
                }

                return false;
            }

            public void PrintAllShipments()
            {
                bool isFirst = true;

                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] == null)
                        continue;

                    if (!isFirst)
                    {
                        Console.WriteLine(new string('-', 42));
                        Console.WriteLine();
                    }

                    isFirst = false;
                    _shipments[i].PrintShipment();
                    Console.WriteLine();
                }

                if (isFirst)
                    Console.WriteLine("No shipments to display.");
            }

            public void PrintTrackingStatuses()
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    ITrackable trackable = _shipments[i] as ITrackable;

                    if (trackable != null)
                        Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }

        internal class Program
        {
            // Q8
            static void Main(string[] args)
            {
                StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));
                ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Giza", "Pyramids Street", 8), 30);
                InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, new DeliveryAddress("Alexandria", "Corniche Street", 20), "Germany", 100);

                DeliveryCenter center = new DeliveryCenter();
                center.AddShipment(standard);
                center.AddShipment(express);
                center.AddShipment(international);

                PrintHeader("Delivery Center");
                Console.WriteLine();
                center.PrintAllShipments();

                PrintSection("Tracking Status");
                center.PrintTrackingStatuses();

                DeliveryReport report = new DeliveryReport();

                PrintSection("Insurance");
                report.PrintInsurance(standard);
                report.PrintInsurance(express);
                report.PrintInsurance(international);

                ITrackable[] trackables = { standard, express, international };
                PrintSection("ITrackable[] Tracking Statuses");
                foreach (ITrackable trackable in trackables)
                {
                    report.PrintShipment(trackable);
                }

                IInsurable[] insurables = { standard, express, international };
                PrintSection("IInsurable[] Insurance Values");
                foreach (IInsurable insurable in insurables)
                {
                    report.PrintInsurance(insurable);
                }

                PrintSection("Interface Polymorphism Demonstrated Successfully.");
            }

            static void PrintHeader(string title)
            {
                Console.WriteLine(new string('=', 42));
                Console.WriteLine(title);
                Console.WriteLine(new string('=', 42));
            }

            static void PrintSection(string title)
            {
                Console.WriteLine(new string('=', 42));
                Console.WriteLine(title);
            }
        }
    }
}
