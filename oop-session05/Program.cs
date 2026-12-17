using oop_session05.DeliverySystem.DeliveryCenterClasses;
using oop_session05.DeliverySystem.ShipmentClasses;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Net;
using System.Net.NetworkInformation;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;
using System.Threading.Channels;

namespace oop_session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question01
            /*Q1 Object Copying
             * 
             * a) What happens when you assign one object variable to another object variable? 
             * 
             * Objects are reference types, so the assignment copies only the reference not the object itself.
             * Both variables then point to the same object on the heap.
             * Any change made through one variable is visible through the other.
             * 
             * 
             * b) Does assigning one object to another create a new object? Explain.
             * 
             * no , Objects are reference types, so the assignment copies only the reference not the object itself.
             * so both point to the same object in the heap
             * 
             * c) What is the difference between copying an object and copying its reference ?
             * 
             * copying an object like shallow copy and deep copy creates a new object on the heap with the same data
             * copying the reference copies only the address so both variables point to the same object on heap.
             * 
             */
            #endregion

            #region Question02
            /*
             * 
             * Q2 Shallow Copy vs Deep Copy
             * 
             * a) What is a Shallow Copy?
             * 
             * Shallow copy is a one of object copying types that creates a new object and copies all value type fields
             * Shallow copy don't copy the nested objects so both objects point to the same nested objects
             * 
             * b) What is a Deep Copy?
             * 
             * Deep Copy is a one of object copying types that creates a new object and copies all value type fields and Nested objects
             * 
             * c) What happens to reference-type members when a Shallow Copy is created?
             * 
             * only the references of reference-type members are copied, not the objects they point to. 
             * Both the original object and the copy refer to the same objects in memory.
             * it will copy the reference and objects will point to the same 
             * 
             * d) What happens to reference-type members when a Deep Copy is created?
             * 
             * The copying is done recursively, so nested objects are copied too.
             * The original and the copy refer to separate objects in memory.
             * 
             * e) Give one situation where Deep Copy would be safer than Shallow Copy.
             * 
             * when you need to modify a copy of an object without affecting the original, 
             * and the object contains reference-type members.
             * 
            */
            #endregion

            #region Question03
            /*
            * Q3 Static Members
            * 
            * a) What is a static field, and how is it different from an instance field ?
            * 
            * Static Field
            * static field belong to the class not to any object
            * there is only one copy of static member shared by all objects
            * static member can be accessed using class name without creating an object
            * static members are created once and exist for the lifetime of the application
            * 
            * Instance Field
            * belongs to an object
            * each object has its own copy
            * Accessed using object reference
            * exists as long as object exists
            * 
            * 
            * b) What is a static method? Can a static method directly access instance members?
            * 
            * A static method is a method that belongs to the class itself
            * it is called using the class name, without creating an instance.
            * No, a static method cannot directly access instance members
            * 
            * c) What is a static constructor, and when is it executed ?
            * 
            * A static constructor is a special constructor used to initialize the static members of a class, 
            * or to perform an action that needs to happen only once. 
            * It has no access modifiers and no parameters, and it cannot be called directly.
            * 
            * 
            * it is executed automatically before any static member is used
            * 
            * d) What is a static class? Can you create an object from a static class?
            * 
            * it is a class used to group related static members and it cannot be instantiated
            * no, you cannot create object from a static class
            * 
            * */
            #endregion

            #region Question04
            /*
            * Q4 Extension Methods
            * 
            * a) What is an Extension Method?
            * 
            * it's a mehtod that let you add new methods to existing types without modifying the original type
            * 
            * b) What keyword must be used in the first parameter of an extension method?
            * 
            * this keyword
            * 
            * c) Where must an extension method be declared?
            * 
            * An extension method must be declared inside a static class
            * 
            * d) Can an extension method access private members of the class it extends?
            * 
            * No, an extension method cannot access the private members of the class it extends.
            * 
            */
            #endregion

            #region Question05
            /*
            * Q5 Partial Classes and Partial Methods
            * 
            * a) What is a Partial Class?
            * 
            * Partial Class is a class that allow you to split definition of a class into multiple files
            * All parts are compined by the compiler into a single class
            * 
            * b) Why would a developer split one class into multiple files? 
            * 
            * 1. to separate generated code from handwritten code
            * 2. to oraganize a large class
            * 3. to let several developers work on the same class
            * 
            * 
            * c) What is a Partial Method?
            * 
            * A Partial method is a method declaration without an implementation in the class
            * it can be optionally implemented in another part
            * 
            * d) What happens if a declared partial method has no implementation?
            * 
            * If a partial method has no implementation, the compiler removes the method declaration and all calls to it.
            * 
            */
            #endregion

            #region Object Copying
            // Add object-copying functionality to the Shipment class. 
            // • Create a method: Shipment CopyShipment(). 
            // • The method should create a copy of the current shipment.
            // • Demonstrate the difference between assigning one object variable to another and creating an actual copy.

            //Shipment shipment1 = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));
            //Shipment shipment2 = shipment1;                      // same reference, NOT a copy
            //Console.WriteLine(ReferenceEquals(shipment1 , shipment2));  // True

            //Shipment copy = shipment1.CopyShipment();           // new object
            //Console.WriteLine(ReferenceEquals(shipment1 , copy));   // false
            #endregion

            #region Shallow Copy
            /*
             * • Create Shipment ShallowCopy().
             * • Use MemberwiseClone() to create the copy. 
             * • The original and copied Shipment objects must be different objects. 
             * • Their DeliveryAddress objects must still reference the same object.
             * • Change the address through the copied shipment and demonstrate that the original shipment's address is also 
             * affected.
             */

            //Shipment shipment1 = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));

            //Shipment shipment2 = shipment1.ShallowCopy();
            //Console.WriteLine(ReferenceEquals(shipment1,shipment2)); // False -> different objects
            //Console.WriteLine(ReferenceEquals(shipment1.Destination , shipment2.Destination));  // true -> same Address
            //Console.WriteLine();
            //shipment2.Destination.City = "Giza";
            //Console.WriteLine(shipment2.Destination.City);  // Giza
            //Console.WriteLine(shipment1.Destination.City);  // Giza -> orignal shipment affected


            #endregion

            #region Deep Copy
            /*
             *• Create Shipment DeepCopy().
             *• The Deep Copy must create a new Shipment and a new DeliveryAddress.
             *• Change the address of the copied shipment; the original address must remain unchanged.
            */

            //Shipment shipment1 = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));
            //Shipment shipment2 = shipment1.DeepCopy();
            //Console.WriteLine(ReferenceEquals(shipment1 , shipment2)); // False -> Different objects
            //Console.WriteLine(ReferenceEquals(shipment1.Destination, shipment2.Destination));  // False -> Different Address
            //Console.WriteLine();

            //shipment2.Destination.City = "Giza";
            //Console.WriteLine(shipment2.Destination.City);   // Giza
            //Console.WriteLine(shipment1.Destination.City);   // Cairo -> original shipment not affected



            #endregion

            #region Static Field & Static CTOR & Static Method & Static Method & Static Class
            /*
             * • Add a static field to Shipment: TotalShipmentsCreated.
             * • It should keep track of the total number of Shipment objects created. 
             * • Every time a shipment is created, increment the counter.
             * • The value must be shared between all shipment objects.
             * 
             * 
             * • Add a static constructor to Shipment. 
             * • Initialize the shipment counter and display a message indicating that static initialization has happened. 
             * • The static constructor must not be called manually. 
             * 
             * • Add: static int GetTotalShipmentsCreated(). 
             * • Return the total number of shipment objects created. 
             * • Call the method without creating a Shipment object just to access the method.
             * 
             * • Create a static class named DeliveryUtilities. 
             * • Add static methods: PrintSeparator() and PrintSystemTitle(). 
             * • Use these methods throughout Main() instead of repeatedly writing the same separator/title code.

            */

            //DeliveryAddress addr = new DeliveryAddress("Cairo", "Tahrir Street", 15);

            //StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, addr);
            //ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, addr, 30);
            //InternationalShipment international = new InternationalShipment(
            //    "SH003", "Television", 8, 120, addr, "Germany", 100);

            //// Call the method without creating a Shipment object just to access the method
            //Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            ////Shipment System Initialized
            ////Total Shipments Created: 3


            //// Use these methods throughout Main() instead of repeatedly writing the same separator/title code
            //DeliveryUtilities.PrintSystemTitle("Delivery Center");

            #endregion

            #region Extension Mehtod
            /*
            * • Create a static class named ShipmentExtensions.
            * • Add string GetSummary(this Shipment shipment). 
            * • The summary must contain Tracking Code, Shipment Type, Weight, and Tracking Status.
            * SH001 | Standard | 3 KG | In Transit 
            * • Add bool IsDelivered(this Shipment shipment). 
            * • Return true only when the tracking status is Delivered.
            */

            //Shipment international = new InternationalShipment(
            //    "SH003", "Television", 8, 120, new DeliveryAddress("Cairo", "Tahrir Street", 15), "Germany", 100);

            //Console.WriteLine(international.GetSummary());
            //Console.WriteLine(international.IsDelivered());

            //StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir Street", 15));

            //Console.WriteLine(standard.GetSummary());
            //Console.WriteLine(standard.IsDelivered());

            #endregion

            #region Partial Shipment Class &  Partial Method 
            /*
             * • Convert the existing Shipment class into a partial class. 
             * • Split it into at least two files: Shipment.cs and Shipment.Tracking.cs.
             * • Shipment.cs should contain the main properties, constructor, EstimatedCost, PrintShipment(), and other existing
             * functionality.
             * • Shipment.Tracking.cs should contain tracking-related members such as tracking status, GetTrackingStatus(), and
             * UpdateTrackingStatus(). 
             * 
             * 
             * 
             * • Declare a partial method: partial void OnTrackingStatusChanged(string newStatus); 
             * • Call it from UpdateTrackingStatus(). 
             * • Implement the partial method in another part of the Shipment class. 
             * • Display a message when the tracking status changes.
            */

            #endregion

            #region Main
            DeliveryUtilities.PrintSystemTitle("Smart Delivery Management System");
            Shipment.GetTotalShipmentsCreated();
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Creating Shipments...");

            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80,
                new DeliveryAddress("Cairo", "Tahrir Street", 15));
            Console.WriteLine("Standard Shipment Created");

            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60,
                new DeliveryAddress("Cairo", "Tahrir Street", 15), 30);
            Console.WriteLine("Express Shipment Created");

            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120,
                new DeliveryAddress("Cairo", "Tahrir Street", 15), "Germany", 100);
            Console.WriteLine("International Shipment Created");

            Console.WriteLine($"\nTotal Shipments Created : {Shipment.GetTotalShipmentsCreated()}\n");

            DeliveryUtilities.PrintSystemTitle("Object Copying");

            // Demonstrate reference assignment between two shipment variables. 
            // Demonstrate that reference assignment does not create a new object.

            Shipment shipment1 = standard;
            Shipment shipment2 = shipment1;                      // reference assignment, NOT a new object
            Console.WriteLine($"Original Shipment  : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment  : {shipment2.TrackingCode}");
            Console.WriteLine($"\nSame Object : {ReferenceEquals(shipment1, shipment2)}");

            Shipment copied = shipment1.CopyShipment();          // a real copy
            Console.WriteLine($"Same Object after CopyShipment() : {ReferenceEquals(shipment1, copied)}\n");

            //  Create a Shallow Copy using MemberwiseClone(). 
            Console.WriteLine("--------------------------------------------------------------");
            Console.WriteLine("Shallow Copy");
            Console.WriteLine("--------------------------------------------------------------");
            Console.WriteLine();


            Shipment shallow = express.ShallowCopy();
            Console.WriteLine($"Different shipment objects : {!ReferenceEquals(express, shallow)}");
            Console.WriteLine($"Original Shipment Address : {express.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");

            // Demonstrate that the shallow copy shares the same DeliveryAddress. 
            Console.WriteLine("\nChanging copied shipment address...\n");
            shallow.Destination.City = "Giza";

            Console.WriteLine($"Original Shipment Address : {express.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallow.Destination.City}");
            Console.WriteLine($"\nSame DeliveryAddress Object : {ReferenceEquals(express.Destination, shallow.Destination)}\n");

            // Create a Deep Copy. 
            Console.WriteLine("--------------------------------------------------------------");
            Console.WriteLine("Deep Copy");
            Console.WriteLine("--------------------------------------------------------------");
            Console.WriteLine();

            Shipment deep = standard.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");

            //  Demonstrate that the deep copy has an independent DeliveryAddress.
            Console.WriteLine("\nChanging copied shipment address...\n");
            deep.Destination.City = "Giza";

            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deep.Destination.City}");
            Console.WriteLine($"\nSame DeliveryAddress Object : {ReferenceEquals(standard.Destination, deep.Destination)}\n");

            DeliveryUtilities.PrintSystemTitle("Extension Methods");

            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());
            Console.WriteLine();
            Console.WriteLine($"SH001 Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered : {international.IsDelivered()}\n");

            DeliveryUtilities.PrintSystemTitle("Tracking Status");
            express.UpdateTrackingStatus("Out For Delivery");     
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Static Utilities");
            Console.WriteLine("--------------------------------------------------------------");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("--------------------------------------------------------------");
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}\n");

            DeliveryUtilities.PrintSystemTitle("Partial Method");
            standard.UpdateTrackingStatus("Delivered");
            Console.WriteLine();

            DeliveryUtilities.PrintSystemTitle("Assignment 04 Check");
            DeliveryCenter center = new DeliveryCenter("Main Center");
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);
            center.PrintAllShipments();
            center.PrintTrackingStatuses();
            center.PrintInsuranceCost();

            DeliveryUtilities.PrintSystemTitle("Assignment Completed");


            #endregion

        }
    }
}
