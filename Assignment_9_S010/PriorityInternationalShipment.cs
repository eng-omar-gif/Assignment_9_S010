namespace Assignment_6_S07 { 
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
        }

        // Further derived classes cannot override this method again.
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority customs report generated for " + TrackingCode);
        }
    }
}
