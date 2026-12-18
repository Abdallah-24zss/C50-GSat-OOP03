namespace Session03_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part01 - Q1

            // Q1 (a): Method Overloading vs Method Overriding

            // Method Overloading:
            // Defining multiple methods with the same name but different parameter lists.
            // It is resolved at compile time.

            // Method Overriding:
            // Redefining an inherited virtual or abstract methodin a derived class using the override keyword,
            // while keeping the same method signature.
            // It is resolved at runtime.


            // Q1 (b): Static Binding vs Dynamic Binding

            // Static Binding (Early Binding):
            // The method to be called is determined at compile time based on the declared types and method signatures.

            // Dynamic Binding (Late Binding):
            // The overridden method to be executed is determined at runtime based on the actual type of the object.

            #endregion

            #region Part01 - Q2

            // (a): What is the purpose of the sealed keyword when applied to a class?

            // It prevents other classes from inheriting from that class.


            // (b): What is the difference between a sealed class and a sealed method?

            // sealed class prevents inheritance from the class.
            // sealed method prevents further overriding of an overridden method in derived classes.


            // (c): Can a sealed method be overridden? Why?

            // No, because the sealed keyword prevents further overriding of the method in derived classes.

            #endregion

            #region Part02 - Q10 - Main Checklist

            {
                // a. Create a Driver
                Driver driver = new Driver( 1, "Ahmed Mohamed", "01000000000");


                // b. Create a DeliveryCenter
                DeliveryCenter center = new DeliveryCenter();
                center.CenterName = "Delivery Center";


                // c. Assign the Driver
                center.Driver = driver;

                DeliveryAddress address1 = new DeliveryAddress("Cairo", "Main Street", 10);

                DeliveryAddress address2 = new DeliveryAddress("Giza", "Main Street", 20);

                DeliveryAddress address3 = new DeliveryAddress("Berlin", "Main Street", 30);


                // d. Create StandardShipment
                StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, address1);


                // e. Create ExpressShipment
                ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, address2, 30);


                // f. Create InternationalShipment
                InternationalShipment international =new InternationalShipment("SH003", "Television", 8, 120,address3, "Germany", 100);


                // g. Add all shipments
                center.AddShipment(standard);
                center.AddShipment(express);
                center.AddShipment(international);

                // h. Print all shipments
                Console.WriteLine("================================");
                Console.WriteLine(center.CenterName);
                Console.WriteLine("================================");

                Console.WriteLine($"\nDriver : {driver.FullName}");

                Console.WriteLine("\n--------------------------------");

                center.PrintAllShipments();


                // i. Using DeliveryHelper
                Console.WriteLine("================================");
                Console.WriteLine("\nPrinting Using DeliveryHelper...");

                DeliveryHelper.PrintShipmentDetails(standard);
                Console.WriteLine("Standard Shipment Printed Successfully.");

                DeliveryHelper.PrintShipmentDetails(express);
                Console.WriteLine("Express Shipment Printed Successfully.");

                DeliveryHelper.PrintShipmentDetails(international);
                Console.WriteLine("International Shipment Printed Successfully.");


                // j. Demonstrate Method Overloading
                Console.WriteLine("\n================================");
                Console.WriteLine("\nUpdating Weight...");

                Console.WriteLine($"\nOriginal Weight : {standard.Weight} KG");

                standard.UpdateWeight(5);

                Console.WriteLine($"\nUpdated Weight : {standard.Weight} KG");

                standard.UpdateWeight(5, 0.5m);

                Console.WriteLine($"\nUpdated Weight After Packing : {standard.Weight} KG");


                // k. Demonstrate Polymorphism
                Console.WriteLine("\n================================");
                Console.WriteLine("\nPrinting Using Shipment[]...");

                Shipment[] allShipments = {standard,express,international};

                foreach (Shipment shipment in allShipments)
                {
                    shipment.PrintShipment();
                }


                // l. Demonstrate Sealed Class and Sealed Method

                // CompletedShipment is a sealed class.
                // No class can inherit from CompletedShipment.

                // GenerateCustomsReport() is a sealed override sin PriorityInternationalShipment.
                // Derived classes cannot override it again.

                Console.WriteLine("================================");
            }

            #endregion
        }
    }
}
