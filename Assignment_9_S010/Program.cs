using Assignment_6_S07;

namespace Assignment_9_S010
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Smart Delivery Management System");
            DeliveryUtilities.PrintSystemTitle();

            var cairo = new DeliveryAddress("Cairo", "Tahrir Street", 10);
            var standard = new StandardShipment("SH001", "Books", 3m, 50m, cairo);
            var express = new ExpressShipment("EX002", "Documents", 2m, 60m,
                new DeliveryAddress("Giza", "Nile Street", 5), 20m);
            var international = new InternationalShipment("IN003", "Gifts", 4m, 100m,
                new DeliveryAddress("Cairo", "Garden City", 7), "France", 30m);

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Total shipments created: " + Shipment.GetTotalShipmentsCreated());

            Shipment reference = standard;
            Console.WriteLine("Reference assignment same object: " + ReferenceEquals(standard, reference));

            Shipment shallow = standard.ShallowCopy();
            Console.WriteLine("Shallow copy is a new Shipment: " + !ReferenceEquals(standard, shallow));
            Console.WriteLine("Shallow copy shares address: " + ReferenceEquals(standard.Destination, shallow.Destination));
            shallow.Destination.City = "Giza";
            Console.WriteLine("Original address after shallow copy edit: " + standard.Destination.City);

            // Restore Cairo so the following independent-copy example starts from Cairo.
            standard.Destination.City = "Cairo";
            Shipment deep = standard.DeepCopy();
            Console.WriteLine("Deep copy is a new Shipment: " + !ReferenceEquals(standard, deep));
            Console.WriteLine("Deep copy shares address: " + ReferenceEquals(standard.Destination, deep.Destination));
            deep.Destination.City = "Giza";
            Console.WriteLine("Deep copy address: " + deep.Destination.City + "; original address: " + standard.Destination.City);

            var independent = standard.CopyShipment();
            Console.WriteLine("CopyShipment is a new object: " + !ReferenceEquals(standard, independent));
            Console.WriteLine("Total after constructor-based copy: " + Shipment.GetTotalShipmentsCreated());

            DeliveryUtilities.PrintSeparator();
            foreach (Shipment shipment in new Shipment[] { standard, express, international })
                Console.WriteLine(shipment.GetSummary());
            Console.WriteLine("Standard delivered? " + standard.IsDelivered());
            international.UpdateTrackingStatus("Delivered");
            Console.WriteLine("International delivered? " + international.IsDelivered());
            express.UpdateTrackingStatus("Out For Delivery");

            DeliveryUtilities.PrintSeparator();
            foreach (Shipment shipment in new Shipment[] { standard, express, international })
                shipment.PrintShipment();

            Console.WriteLine("Assignment Completed");
        }
    }
}
