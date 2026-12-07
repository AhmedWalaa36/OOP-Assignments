using oop01;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part1

            #region Q1
            //(a)
            // Method Overloading --> use same name of function and same implementation but different parameters 
            // Method Overriding --> chande the implementation of function in derived class
            // (b)
            //  Static Binding --> the compiler detect the ref of object while compiling
            //   Dynamic Binding --> the CLR detect the object while run time
            #endregion

            #region Q2
            //(a)
            // sealed keyword when applied to a class ---> its not allowed to other clases to inherit from this class
            //(b)
            // sealed class --->  not allowed inheritance
            // sealed method ---> cannot overide on method
            //(c)
            // no becaude sealed prevents derived classes from changing the implementation of that method
            #endregion
            #endregion

            #region Part2

            static void Main(string[] args)
            {
                Driver driver = new Driver
                {
                    DriverId = 1,
                    FullName = "Ahmed Mohamed",
                    PhoneNumber = "01012345678"
                };

                DeliveryCenter deliveryCenter = new DeliveryCenter();

                deliveryCenter.Driver = driver;


                StandardShipment standardShipment = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Street 1", 10));


                ExpressShipment expressShipment = new ExpressShipment(30m, "SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Giza", "Street 2", 15));


                InternationalShipment internationalShipment = new InternationalShipment("Germany", 100m, "SH003", "Television", 8, 120, new DeliveryAddress("Berlin", "Street 3", 20));


                deliveryCenter.AddShipment(standardShipment);
                deliveryCenter.AddShipment(expressShipment);
                deliveryCenter.AddShipment(internationalShipment);


                Console.WriteLine("========== Delivery Center ==========");
                Console.WriteLine($"Driver: {deliveryCenter.Driver.FullName}");

                deliveryCenter.PrintAllShipments();


                Console.WriteLine("\n========== Delivery Helper ==========");

                DeliveryHelper.PrintShipmentDetails(standardShipment);
                DeliveryHelper.PrintShipmentDetails(expressShipment);
                DeliveryHelper.PrintShipmentDetails(internationalShipment);


                Console.WriteLine("\n========== Updating Weight ==========");

                standardShipment.UpdateWeight(5);
                expressShipment.UpdateWeight(3, 1);

                standardShipment.PrintShipment();
                expressShipment.PrintShipment();


                Console.WriteLine("\n========== Mixed Shipments ==========");

                Shipment[] shipments ={ standardShipment, expressShipment,internationalShipment };

                foreach (Shipment shipment in shipments)
                {
                    shipment.PrintShipment();
                }


                CompletedShipment completedShipment = new CompletedShipment("SH004", "Keyboard", 1, 40, new DeliveryAddress("Cairo", "Street 4", 5));

                completedShipment.PrintShipment();


                PriorityInternationalShipment priorityShipment = new PriorityInternationalShipment("France", 150m, "SH005", "Computer", 4, 100, new DeliveryAddress("Paris", "Street 5", 12));

                priorityShipment.GenerateCustomsReport();
            }



            #endregion
        }
    }
}
