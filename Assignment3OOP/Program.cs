using Assignment1OOP;
using Assignment2OOP;

namespace Assignment3OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Part 1
            //Q1 - A 
            //Method overloading allows you to have multiple methods in the same class with the same name but different parameters.
            //Method overriding allows a derived class to provide a specific implementation of a method that is already defined in its base class.

            //Q1 - B 
            // static binding (Early binding) is compile-time poly.it is faster and less flexible.
            // dynamic binding (Late binding) is run-time poly.it is slightly slower and more flexible.

            //Q2 - A ==> stop inheritance chain 

            //Q2 - B 
            //sealed class used to prevent inheritance of a class.
            //sealed method used to prevent overriding of a method.

            //Q2 - C ==> sealed method cannot be overridden becuase it is marked by sealed keyword which prevent any overriding.


            //Part 2

            Driver driver1 = new Driver("D001", "John Doe", "123-456-7890");
            DeliveryCenter deliveryCenter = new DeliveryCenter();

            deliveryCenter.CenterName = "Main Delivery Center";
            deliveryCenter.Driver = driver1;

            StandardShipment standard1 = new StandardShipment("S001", "Standard Shipment 1", 2.5, 10.0m, "Sohag", "123 Main St", 99);
            ExpressShipment express1 = new ExpressShipment("E001", "Express Shipment 1", 1.5, 25.0m, 5.0m, "Sohag", "123 Main St", 101);
            InternationalShipment international1 = new InternationalShipment("I001", "International Shipment 1", 3.0, 50.0m, "Canada", 15.0m, "Sohag", "123 Main St", 105);


            deliveryCenter.AddShipment(standard1);
            deliveryCenter.AddShipment(express1);
            deliveryCenter.AddShipment(international1);

            deliveryCenter.PrintAllShipments();

            Console.WriteLine("-------------------------------");
            Console.WriteLine("-------------------------------");


            DeliveryHelper.PrintShipmentDetails(standard1);
            Console.WriteLine("-------------------------------");
            DeliveryHelper.PrintShipmentDetails(express1);
            Console.WriteLine("-------------------------------");
            DeliveryHelper.PrintShipmentDetails(international1);

            Console.WriteLine("-------------------------------");
            Console.WriteLine("-------------------------------");
            Console.WriteLine("-------------------------------");
            Console.WriteLine("-------------------------------");

            Console.WriteLine("-------After update weight----------");
            standard1.UpdateWeight(5);
            DeliveryHelper.PrintShipmentDetails(standard1);

            Console.WriteLine("-------After update weight and additional weight------------");
            standard1.UpdateWeight(5, 11);
            DeliveryHelper.PrintShipmentDetails(standard1);

            Console.WriteLine("------------------------------");
            Console.WriteLine("------------------------------");
            Console.WriteLine("------------------------------");
            Console.WriteLine("---------Loops-------------");



            Shipment[] shipments = new Shipment[3] { standard1, express1, international1 };

            foreach (Shipment shipment in shipments)
            {
                DeliveryHelper.PrintShipmentDetails(shipment);
                Console.WriteLine("-----");
            }


            CompletedShipment completedShipment = new CompletedShipment("C001", "Completed Shipment 1", 2.5, 10.0m, "Sohag", "123 Main St", 99); // can be used but no be inherited becuase using sealed keyword.

            PriorityInternationalShipment priorityInternationalShipment = new PriorityInternationalShipment("PI001", "Priority International Shipment 1", 3.0, 50.0m, "Canada", 15.0m, "Sohag", "123 Main St", 105);

            priorityInternationalShipment.GenerateCustomsReport(); // can be used but no be overridden becuase using sealed keyword.








        }
    }
}
