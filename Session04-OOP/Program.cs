namespace Session04_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01 Q1 

            // a) What is Abstraction in Object-Oriented Programming?

            // Answer:
            // Abstraction is the process of hiding unnecessary implementation details and
            // exposing only the essential features of an object.


            // b) Why is abstraction considered one of the four pillars of OOP?

            // Answer:
            // Because it reduces complexity by focusing on what an object does rather than how it does it.
            // It also makes the code easier to use,maintain, and extend.

            #endregion

            #region Part01 Q2 

            // a) What is the difference between an Abstract Class and an Interface?

            // Answer:
            // abstract class can contain fields, constructors, abstract members, and implemented members.
            // interface defines a contract that implementing classes must follow.
            // interface cannot contain instance field or instance constructors.


            // b) When would you choose an Interface instead of an Abstract Class?

            // Answer:
            // I would choose an interface when different classes need to share a common behavior
            // without sharing the same base class.


            // c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?

            // Answer:
            // No, a class in C# can inherit from only one base class.
            // Yes, a class can implement multiple interfaces.

            #endregion


            #region Part02 Q8 

            // A. Create one StandardShipment :

            StandardShipment standard = new StandardShipment("SH001", "Laptop", 5, 70,
                new DeliveryAddress("Cairo", "Main Street", 10));


            // B. Create one ExpressShipment :

            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 4, 50,
                new DeliveryAddress("Alexandria", "Main Street", 20),30);


            // C. Create one InternationalShipment :

            InternationalShipment international = new InternationalShipment("SH003", "Computer", 10, 150,
                new DeliveryAddress("Berlin", "Main Street", 30),"Germany", 60);


            // D. Add all shipments to the DeliveryCenter :

            DeliveryCenter center = new DeliveryCenter();

            center.CenterName = "Delivery Center";

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);


            // E. Print all shipment details :

            Console.WriteLine("========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("========================================");

            center.PrintAllShipments();


            // F. Print the tracking status of every shipment :

            Console.WriteLine("\n========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("========================================");

            center.PrintTrackingStatuses();


            // G. Print the insurance cost of every shipment :

            Console.WriteLine("\n========================================");
            Console.WriteLine("Insurance");
            Console.WriteLine("========================================");

            DeliveryReport report = new DeliveryReport();

            Console.Write("Standard Shipment ");
            report.PrintInsurance(standard);

            Console.Write("Express Shipment ");
            report.PrintInsurance(express);

            Console.Write("International Shipment ");
            report.PrintInsurance(international);


            // H. Store the shipment objects in an ITrackable[]
            // array and print their tracking statuses :

            ITrackable[] trackableShipments =
            {
                standard,
                express,
                international
            };

            Console.WriteLine("\n========================================");
            Console.WriteLine("ITrackable Array");
            Console.WriteLine("========================================");

            foreach (ITrackable shipment in trackableShipments)
            {
                report.PrintShipment(shipment);
            }


            // I. Store the shipment objects in an IInsurable[]
            // array and print their insurance values :

            IInsurable[] insurableShipments =
            {
                standard,
                express,
                international
            };

            Console.WriteLine("\n========================================");
            Console.WriteLine("IInsurable Array");
            Console.WriteLine("========================================");

            foreach (IInsurable shipment in insurableShipments)
            {
                Console.WriteLine(
                    $"Insurance Cost: {shipment.CalculateInsurance():F2} EGP");
            }


            Console.WriteLine("\n========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            Console.WriteLine("========================================");

            #endregion

        }
    }
}
