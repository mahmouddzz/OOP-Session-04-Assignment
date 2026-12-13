namespace Assignment_Session_04_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions

            #region Question 01


            //A)) one of the four main pillars of OOP It is the process of hiding implementation details and showing only the essential features to the user
            //B)) because it helps reduce complexity by hiding unnecessary implementation details and exposing only the essential features of an object

            #endregion

            #region Question 02

            //A))

            // Abstrct class => Can contain abstract and non-abstract methods  ,  Can contain fields (variables)  , Supports single class inheritance.

            // Interface => Can only contain abstract methods  ,  Cannot contain fields (variables)  , Supports multiple interface inheritance.

            //---------------------------------------------------------------------------------------------------------------------------------------

            //B))We choose an **Interface** when different classes need to follow the same contract without necessarily sharing an inheritance relationship, or when a class needs to implement multiple contracts.

            //----------------------------------------------------------------------------------------------------------------------------------------

            //C)) No  ,  Yes 
            #endregion


            #region Practical
            //  Create StandardShipment
            StandardShipment standard = new StandardShipment("SH001")
            {
                Description = "Standard Package",
                Weight = 5,
                Destination = new DeliveryAddress("Cairo", "Nasr City", 10)
            };

            standard.UpdateDeliveryFee(50);

            //  Create ExpressShipment
            ExpressShipment express = new ExpressShipment("SH002")
            {
                Description = "Express Package",
                Weight = 3,
                ExtraFee = 30,
                Destination = new DeliveryAddress("Alexandria", "Miami", 15)
            };

            express.UpdateDeliveryFee(70);

            // Create InternationalShipment
            InternationalShipment international =
                new InternationalShipment("SH003")
                {
                    Description = "International Package",
                    Weight = 8,
                    DestinationCountry = "USA",
                    CustomsFee = 100,
                    Destination = new DeliveryAddress("Cairo", "Maadi", 20)
                };

            international.UpdateDeliveryFee(120);

            // Create DeliveryCenter
            DeliveryCenter center = new DeliveryCenter("Cairo Center");

            //  Add all shipments
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // Print all shipment details
            Console.WriteLine("===== All Shipments =====");
            center.PrintAllShipments();

            // Create DeliveryReport
            DeliveryReport report = new DeliveryReport();

        

            //  Print tracking status
            Console.WriteLine("\n===== Tracking Statuses =====");

            for (int i = 0; i < 3; i++)
            {
                report.PrintShipment((ITrackable)center[i]);
            }

            // Print insurance cost
            Console.WriteLine("\n===== Insurance Costs =====");

            for (int i = 0; i < 3; i++)
            {
                report.PrintInsurance((IInsurable)center[i]);
            }

            ITrackable[] trackableShipments =
            {
                standard,
                express,
                international
            };

            Console.WriteLine("\n===== ITrackable Array =====");

            foreach (ITrackable shipment in trackableShipments)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }

            IInsurable[] insurableShipments =
            {
                standard,
                express,
                international
            };

            Console.WriteLine("\n===== IInsurable Array =====");

            foreach (IInsurable shipment in insurableShipments)
            {
                Console.WriteLine($"Insurance Cost: {shipment.CalculateInsurance()}");
            }

            #endregion

            #endregion


        }
    }
}
