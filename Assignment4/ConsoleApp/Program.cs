namespace ConsoleApp
{
    internal class Program
    {

        public static StandardShipment ReadStandardShipmentData()
        {
            
            string trackingCode;
            string description;
            decimal weight;
            decimal deliveryFee;
            string city;
            string street;
            int buildingNumber;
            Console.Write("Please enter tracking code: ");
            trackingCode = Console.ReadLine();
            Console.Write("Please enter description: ");
            description = Console.ReadLine();
            Console.Write("Please enter weight: ");
            weight = decimal.Parse(Console.ReadLine());
            Console.Write("Please enter delivery Fee: ");
            deliveryFee = decimal.Parse(Console.ReadLine());
            Console.WriteLine($"Please enter Destination Data");
            Console.Write("Please enter city: ");
            city = Console.ReadLine();
            Console.Write("Please enter street: ");
            street = Console.ReadLine();
            Console.Write("Please enter building number: ");
            buildingNumber = int.Parse(Console.ReadLine());

            DeliveryAddress deliveryAddress = new DeliveryAddress(city, street, buildingNumber);
            
            StandardShipment standardshipment = new StandardShipment(trackingCode, description, weight, deliveryFee, deliveryAddress);
            standardshipment.Status = "Ready";
            return standardshipment;
        }
        public static ExpressShipment ReadExpressShipmentData()
        {

            string trackingCode;
            string description;
            decimal weight;
            decimal deliveryFee;
            decimal extraFee;
            string city;
            string street;
            int buildingNumber;
            Console.Write("Please enter tracking code: ");
            trackingCode = Console.ReadLine();
            Console.Write("Please enter description: ");
            description = Console.ReadLine();
            Console.Write("Please enter weight: ");
            weight = decimal.Parse(Console.ReadLine());
            Console.Write("Please enter delivery Fee: ");
            deliveryFee = decimal.Parse(Console.ReadLine());
            Console.Write("Please enter Extra Fee: ");
            extraFee = decimal.Parse(Console.ReadLine());
            Console.WriteLine($"Please enter Destination Data");
            Console.Write("Please enter city: ");
            city = Console.ReadLine();
            Console.Write("Please enter street: ");
            street = Console.ReadLine();
            Console.Write("Please enter building number: ");
            buildingNumber = int.Parse(Console.ReadLine());

            DeliveryAddress deliveryAddress = new DeliveryAddress(city, street, buildingNumber);
            ExpressShipment expressShipment = new ExpressShipment(extraFee, trackingCode, description, weight, deliveryFee, deliveryAddress);
            expressShipment.Status = " Out for Delivery";
            return expressShipment;
        }
        public static InternationalShipment ReadInternationalShipmentData()
        {

            string trackingCode;
            string description;
            decimal weight;
            decimal deliveryFee;
            decimal extraFee;
            decimal customsFee;
            string destinationCountry;
            string city;
            string street;
            int buildingNumber;
            Console.Write("Please enter tracking code: ");
            trackingCode = Console.ReadLine();
            Console.Write("Please enter description: ");
            description = Console.ReadLine();
            Console.Write("Please enter weight: ");
            weight = decimal.Parse(Console.ReadLine());
            Console.Write("Please enter delivery Fee: ");
            deliveryFee = decimal.Parse(Console.ReadLine());
            Console.Write("Please enter Extra Fee: ");
            extraFee = decimal.Parse(Console.ReadLine());
            Console.Write("Please enter Customs Fee: ");
            customsFee = decimal.Parse(Console.ReadLine());
            Console.WriteLine($"Please enter Destination Data");
            Console.Write("Please enter Country: ");
            destinationCountry = Console.ReadLine();
            Console.Write("Please enter city: ");
            city = Console.ReadLine();
            Console.Write("Please enter street: ");
            street = Console.ReadLine();
            Console.Write("Please enter building number: ");
            buildingNumber = int.Parse(Console.ReadLine());

            DeliveryAddress deliveryAddress = new DeliveryAddress(city, street, buildingNumber);
            InternationalShipment internationalShipment = new InternationalShipment(destinationCountry, customsFee, trackingCode, description, weight, deliveryFee, deliveryAddress);
            internationalShipment.Status = "  been Delivered";

            return internationalShipment;
        }


        static void Main(string[] args)
        {
            #region Part 01

            #region Q1
            //a) Abstraction ---> is hiding implementation details and showing only essential features.
            //b) It helps us manage complexity by hiding unnecessary implementation details.
            #endregion

            #region Q2
            //a) Interface defines a contract that classes must implement.
            //   Abstract class can contain fields, constructors, properties,
            //   and implemented or abstract methods.

            //b) When different or unrelated classes need to follow the same contract.

            //c) A class cannot inherit from multiple classes,
            //   but it can implement multiple interfaces.
            #endregion

            #endregion

            #region Part 02
            Driver driver = new Driver(1, "Ahmed", "01559159174");
            Console.Write($"Please enter Center Name: ");
            string centerName = Console.ReadLine();
            DeliveryCenter deliveryCenter = new DeliveryCenter(centerName);
            deliveryCenter.Driver = driver;

            Shipment[] shipments = new Shipment[3];



            for (int i = 0; i < shipments.Length; i++)
            {
                if (i == 0)
                {
                    Console.WriteLine($"Please enter Data Of Standard Shipment");
                    Console.WriteLine("======================================");
                    StandardShipment standardShipment = ReadStandardShipmentData();
                    shipments[0] = standardShipment;
                    if (deliveryCenter.AddShipment(shipments[0]))
                    {
                        Console.WriteLine("Shipment added succefully");
                    }
                    Console.WriteLine("======================================");
                }


                if (i == 1)
                {
                    Console.WriteLine($"Please enter Data Of Express Shipment");
                    Console.WriteLine("======================================");
                    ExpressShipment expressShipment = ReadExpressShipmentData();
                    shipments[1] = expressShipment;
                    if (deliveryCenter.AddShipment(shipments[1]))
                    {
                        Console.WriteLine("Shipment added succefully");
                    }
                    Console.WriteLine("======================================");
                }


                if (i == 2)
                {
                    Console.WriteLine($"Please enter Data Of international Shipment");
                    Console.WriteLine("======================================");
                    InternationalShipment internationalShipment = ReadInternationalShipmentData();
                    shipments[2] = internationalShipment;
                    if (deliveryCenter.AddShipment(shipments[2]))
                    {
                        Console.WriteLine("Shipment added succefully");
                    }
                    Console.WriteLine("======================================");

                }


            }
            Console.WriteLine("print all shipments");
            Console.WriteLine("======================================");
            deliveryCenter.PrintAllShipments();
            Console.WriteLine("======================================");

            Console.WriteLine("Print the tracking status of every shipment. ");
            Console.WriteLine("======================================");
            deliveryCenter.PrintTrackingStatuses();
            Console.WriteLine("======================================");

            Console.WriteLine(" Print the insurance cost of every shipment. ");
            Console.WriteLine("======================================");
            deliveryCenter.CalculateInsurance();
            Console.WriteLine("======================================");


            Console.WriteLine("h. Store the shipment objects in an ITrackable[] array and print their tracking statuses.");
            Console.WriteLine("i. Store the shipment objects in an IInsurable[] array and print their insurance values. ");

            ITrackable[] trackable = new ITrackable[10];
           
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i]!=null)
                {
                    trackable[i] = (ITrackable)shipments[i];
                }
              
            }
            IInsurable[] insurables = new IInsurable[10];
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    insurables[i] = (IInsurable)shipments[i];
                }
               
            }
            for (int i = 0; i < shipments.Length; i++)
            {
                if (insurables[i]!=null)
                {
                    Console.WriteLine(insurables[i].CalculateInsurance());
                }
            }
            for (int i = 0; i < shipments.Length; i++)
            {
                if (trackable[i] != null)
                {
                    Console.WriteLine(trackable[i].GetTrackingStatus());
                }
            }
            #endregion
        }
    }
}
