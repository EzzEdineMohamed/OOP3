using AssignmentOfSession6.Smart_Delivery_Management_System;
using AssignmentOfSession7.Smart_Delivery_Management_System;
using AssignmentOfSession8.Smart_Delivery_Management_System;

namespace AssignmentOfSession8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions

            #region Q1
            // A) method over loading is being able to create mulitble methods with the same name in the one class but with different parameters and that happen in parent class and child class.
            // method overriding is override on the method logic using 'override' key word and make the original method virtual using 'virtual' key word
            // difference between method overloading and method overriding is that method overloading is compile time polymorphism and method overriding is run time polymorphism

            // B) static binding happen in  compile time and dynamic binding happen in runtime
            // static binding happen with method overloading and hiding and static methods
            // dynamic binding happen with method overriding and virtual and override methods
            #endregion

            #region Q2
            // A) when we make a class seald it is stops inheritance chain of this class
            // B) seald class it is mean stop inheritance chain of class and can not other class inherit from it
            // seald method it is mean making this method can not override in child class and can not be virtual method
            // C) no , because we can not inherit this method from parent class to override on it
            #endregion

            #endregion

            Driver driver = new Driver()
            {
                DriverId = 1,
                FullName = "Ezz",
                PhoneNumber = "01014146171"
            };

            DeliveryCenter deliveryCenter = new DeliveryCenter();

            deliveryCenter.Driver = driver;


            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("          Standard Shipment");
            Console.WriteLine("========================================");

            DeliveryAddress deliveryAddress1 =
                new DeliveryAddress("Cairo", "Tahrir Street", 15);

            StandardShipment standardShipment =
                new StandardShipment(
                    "SH-101",
                    "Laptop",
                    3,
                    100,
                    deliveryAddress1
                );


            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("           Express Shipment");
            Console.WriteLine("========================================");

            DeliveryAddress deliveryAddress2 =
                new DeliveryAddress("Cairo", "Nasr City", 20);

            ExpressShipment expressShipment =
                new ExpressShipment(
                    "EX-202",
                    "Mobile Phone",
                    2,
                    80,
                    deliveryAddress2,
                    30
                );


            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("        International Shipment");
            Console.WriteLine("========================================");

            DeliveryAddress deliveryAddress3 =
                new DeliveryAddress("Cairo", "Heliopolis", 25);

            InternationalShipment internationalShipment =
                new InternationalShipment(
                    "IN-303",
                    "Television",
                    8,
                    120,
                    deliveryAddress3,
                    "Germany",
                    100
                );


            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(internationalShipment);


            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("            All Shipments");
            Console.WriteLine("========================================");

            deliveryCenter.PrintAllShipments();


            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("        Shipment Details");
            Console.WriteLine("========================================");

            Console.WriteLine();
            Console.WriteLine("----------- Standard Shipment -----------");
            DeliveryHelper.PrintShipmentDetails(standardShipment);

            Console.WriteLine();
            Console.WriteLine("------------ Express Shipment ------------");
            DeliveryHelper.PrintShipmentDetails(expressShipment);

            Console.WriteLine();
            Console.WriteLine("--------- International Shipment ---------");
            DeliveryHelper.PrintShipmentDetails(internationalShipment);


            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("          Update Weight Test");
            Console.WriteLine("========================================");

            standardShipment.UpdateWeight(5);

            Console.WriteLine("After first UpdateWeight:");
            standardShipment.PrintShipment();

            Console.WriteLine();
            Console.WriteLine("----------------------------------------");
            Console.WriteLine();

            standardShipment.UpdateWeight(5, 2);

            Console.WriteLine("After second UpdateWeight:");
            standardShipment.PrintShipment();


            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("        Mixed Shipment Array");
            Console.WriteLine("========================================");

            Shipment[] shipments = {standardShipment , expressShipment , internationalShipment};

            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();

                Console.WriteLine();
                Console.WriteLine("----------------------------------------");
                Console.WriteLine();
            }



        }
    }
}
