using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_6_S07
{
    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string destinationCountry;
        private decimal customsFee;


         public string DestinationCountry
         {

            get{ return destinationCountry ;}

             set
            {
                if(string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Destination country cannot be empty.");
                destinationCountry = value;
            }




         }


        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException(
                        "Customs fee cannot be negative.");

                customsFee = value;
            }
        }

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)

            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        public string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs report generated for " + TrackingCode);
        }

        public override void PrintShipment()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("International Shipment");
            Console.WriteLine("Tracking Code        : " + TrackingCode);
            Console.WriteLine("Description          : " + Description);
            Console.WriteLine("Weight               : " + Weight + " KG");
            Console.WriteLine("Delivery Fee         : " + DeliveryFee + " EGP");
            Console.WriteLine("Destination Country : " + DestinationCountry);
            Console.WriteLine("Customs Fee          : " + CustomsFee + " EGP");
            Console.WriteLine("Estimated Cost       : " + EstimatedCost + " EGP");
        }



    }
}
