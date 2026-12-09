using System;

#region Part 01 - Theory

#region Q1 Object Copying
/*
a) When one object variable is assigned to another, both variables hold a reference pointing to the same object instance on the heap.
b) No, assigning one object variable to another does not create a new object. It only copies the reference (address) to the existing object, so modifying the object through one variable affects the other.
c) Copying a reference only duplicates the pointer/address to the same object in memory, while copying an object creates a new separate instance in memory holding a copy of the state.
*/
#endregion

#region Q2 Shallow Copy vs Deep Copy
/*
a) A Shallow Copy creates a new object instance and copies the fields of the current object into it; value types are copied directly, while reference types have their references copied.
b) A Deep Copy creates a new object and also creates new copies of referenced objects so changes to inner reference objects in one copy do not affect the other.
c) Reference-type members still point to the same underlying objects in memory, so changes made through one copy appear in the other.
d) New independent instances of reference-type members are created instead of sharing the same reference.
e) Deep Copy is safer when a shipment has a DeliveryAddress object and you want to update the copied shipment's address without changing the original shipment's address.
*/
#endregion

#region Q3 Static Members
/*
a) A static field belongs to the class itself and is shared across all instances, whereas an instance field belongs to each individual object separately.
b) A static method belongs to the class and is called via the class name without needing an instance. It cannot directly access non-static (instance) members because there is no specific instance context.
c) A static constructor initializes static data or one-time setup for the class. It takes no parameters or access modifiers and runs automatically once before the first usage of the class.
d) A static class contains only static members and cannot be inherited or instantiated with new.
*/
#endregion

#region Q4 Extension Methods
/*
a) An Extension Method lets you add methods to an existing type without modifying its source code or creating a derived class.
b) The 'this' keyword on the first parameter.
c) Inside a non-generic, non-nested static class.
d) No, extension methods cannot access private members of the extended type.
*/
#endregion

#region Q5 Partial Classes and Partial Methods
/*
a) A Partial Class splits a single class definition across multiple files using the partial keyword, and the compiler merges them into one class.
b) It helps organize code, separate responsibilities, support team work, and keep generated code separate from custom code.
c) A Partial Method is declared in one part of a partial class/struct and optionally implemented in another part.
d) If there is no implementation, the compiler removes the method declaration and any calls to it without errors.
*/
#endregion

#endregion

namespace SmartDeliverySystem
{
    public class DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }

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

    public class Driver
    {
        public string DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(string driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }

    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    public static class DeliveryUtilities
    {
        public static void PrintSeparator(char c = '=')
        {
            Console.WriteLine(new string(c, 42));
        }

        public static void PrintSystemTitle(string title, char c = '=')
        {
            PrintSeparator(c);
            Console.WriteLine(title);
            PrintSeparator(c);
        }
    }

    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string typeName = shipment.GetType().Name.Replace("Shipment", "");
            return $"{shipment.TrackingCode} | {typeName} | {shipment.Weight} KG | {shipment.TrackingStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment.TrackingStatus == "Delivered";
        }
    }

    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode) : base(trackingCode) { }

        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination) { }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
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
            get => _extraFee;
            set
            {
                if (value >= 0)
                    _extraFee = value;
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            _extraFee = extraFee >= 0 ? extraFee : 0m;
            TrackingStatus = "Out For Delivery";
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }

    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string _destinationCountry;
        private decimal _customsFee;

        public string DestinationCountry
        {
            get => _destinationCountry;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get => _customsFee;
            set
            {
                if (value >= 0)
                    _customsFee = value;
            }
        }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            _destinationCountry = !string.IsNullOrWhiteSpace(destinationCountry) ? destinationCountry : "Unknown";
            _customsFee = customsFee >= 0 ? customsFee : 0m;
            TrackingStatus = "Delivered";
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Description         : {Description}");
            Console.WriteLine($"Weight              : {Weight} KG");
            Console.WriteLine($"Delivery Fee        : {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report generated for {TrackingCode} to {DestinationCountry} (Customs Fee: {CustomsFee} EGP).");
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }

    public sealed class CompletedShipment : Shipment
    {
        public DateTime CompletedDate { get; set; }

        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, DateTime completedDate)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            CompletedDate = completedDate;
            TrackingStatus = "Delivered";
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public override void PrintShipment()
        {
            Console.WriteLine($"Completed Shipment [{TrackingCode}] - Delivered on {CompletedDate:d}, Cost: {EstimatedCost} EGP");
        }
    }

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee) { }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[PRIORITY] Fast-Track Customs Report for {TrackingCode} to {DestinationCountry}.");
        }
    }

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment != null)
                shipment.PrintShipment();
        }
    }

    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            if (shipment != null)
                Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            if (shipment != null)
            {
                string typeName = shipment switch
                {
                    StandardShipment => "Standard Shipment Insurance",
                    ExpressShipment => "Express Shipment Insurance",
                    InternationalShipment => "International Shipment Insurance",
                    _ => "Shipment Insurance"
                };
                Console.WriteLine($"{typeName}: {shipment.CalculateInsurance():F2} EGP");
            }
        }
    }

    public class DeliveryCenter
    {
        private Shipment[] _shipments;

        public string CenterName { get; set; }
        public Driver AssignedDriver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            _shipments = new Shipment[20];
        }

        public Shipment this[int index]
        {
            get => (index < 0 || index >= _shipments.Length) ? null : _shipments[index];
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
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;
                for (int i = 0; i < _shipments.Length; i++)
                {
                    if (_shipments[i] != null && _shipments[i].TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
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
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i].TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                {
                    _shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            DeliveryUtilities.PrintSystemTitle(CenterName);
            if (AssignedDriver != null)
            {
                Console.WriteLine($"Driver : {AssignedDriver.FullName}");
                DeliveryUtilities.PrintSeparator('-');
            }
            foreach (Shipment shipment in _shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    DeliveryUtilities.PrintSeparator('-');
                }
            }
        }

        public void PrintTrackingStatuses()
        {
            foreach (Shipment shipment in _shipments)
            {
                if (shipment is ITrackable trackable)
                    Console.WriteLine(trackable.GetTrackingStatus());
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryUtilities.PrintSystemTitle("Smart Delivery Management System");
            Console.WriteLine();

            #region Static Constructor & Field
            DeliveryUtilities.PrintSystemTitle("Creating Shipments...");
            Console.WriteLine();

            Driver driver = new Driver("D01", "Ahmed Mohamed", "01000000000");
            DeliveryCenter center = new DeliveryCenter("Delivery Center");
            center.AssignedDriver = driver;

            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3m, 80m, new DeliveryAddress("Cairo", "Tahrir St", 10));
            Console.WriteLine("Standard Shipment Created");

            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, new DeliveryAddress("Alexandria", "Corniche Rd", 25), 30m);
            Console.WriteLine("Express Shipment Created");

            InternationalShipment international = new InternationalShipment("SH003", "Television", 8m, 120m, new DeliveryAddress("Berlin", "Hauptstrasse", 5), "Germany", 100m);
            Console.WriteLine("International Shipment Created");

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            Console.WriteLine($"\nTotal Shipments Created : {Shipment.GetTotalShipmentsCreated()}\n");
            #endregion

            #region Object Copying
            DeliveryUtilities.PrintSystemTitle("Object Copying");
            Console.WriteLine();

            // Copy From References
            Shipment assigned = standard;
            Console.WriteLine($"Original Shipment : {standard.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assigned.TrackingCode}");
            Console.WriteLine($"HashCode Of Original : {standard.GetHashCode()}");
            Console.WriteLine($"HashCode Of Assigned : {assigned.GetHashCode()}");
            Console.WriteLine($"\nSame Object : {standard == assigned}\n");

            Shipment copied = standard.CopyShipment();
            Console.WriteLine($"CopyShipment -> Same Object : {standard == copied}\n");
            #endregion

            #region Shallow Copy
            DeliveryUtilities.PrintSystemTitle("Shallow Copy", '-');
            Console.WriteLine();

            Shipment shallow = standard.ShallowCopy();
            Console.WriteLine($"Same Shipment Object : {standard == shallow}");
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}\n");

            Console.WriteLine("Changing copied shipment address...\n");
            shallow.Destination.City = "Giza";

            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}\n");
            Console.WriteLine($"Same DeliveryAddress Object : {standard.Destination == shallow.Destination}\n");

            standard.Destination.City = "Cairo";
            #endregion

            #region Deep Copy
            DeliveryUtilities.PrintSystemTitle("Deep Copy", '-');
            Console.WriteLine();

            Shipment deep = standard.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}\n");

            Console.WriteLine("Changing copied shipment address...\n");
            deep.Destination.City = "Giza";

            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}\n");
            Console.WriteLine($"Same DeliveryAddress Object : {standard.Destination == deep.Destination}\n");
            #endregion

            #region Extension Methods
            DeliveryUtilities.PrintSystemTitle("Extension Methods");
            Console.WriteLine();

            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());
            Console.WriteLine();
            Console.WriteLine($"SH001 Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered : {international.IsDelivered()}\n");
            #endregion

            #region Partial Class & Method
            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            Console.WriteLine();
            standard.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Static Utilities");
            Console.WriteLine();
            DeliveryUtilities.PrintSystemTitle("Delivery Center", '-');
            Console.WriteLine($"\nTotal Shipments Created : {Shipment.GetTotalShipmentsCreated()}\n");

            DeliveryUtilities.PrintSystemTitle("Partial Method");
            Console.WriteLine();
            standard.UpdateTrackingStatus("Delivered");
            Console.WriteLine();
            #endregion

            #region Assignment 04 Features
            center.PrintAllShipments();
            Console.WriteLine("\nTracking Status");
            center.PrintTrackingStatuses();

            Console.WriteLine("\nInsurance");
            DeliveryReport.PrintInsurance(standard);
            DeliveryReport.PrintInsurance(express);
            DeliveryReport.PrintInsurance(international);

            ITrackable[] trackableItems = { standard, express, international };
            foreach (ITrackable item in trackableItems)
                DeliveryReport.PrintShipment(item);

            IInsurable[] insurableItems = { standard, express, international };
            foreach (IInsurable item in insurableItems)
                DeliveryReport.PrintInsurance(item);

            Console.WriteLine();
            #endregion

            DeliveryUtilities.PrintSystemTitle("Assignment Completed");
        }
    }
}