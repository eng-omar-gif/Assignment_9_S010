using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_6_S07
{
    public abstract partial class Shipment
    {
        public static int TotalShipmentsCreated;

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        {
            get
            {
                return _trackingCode;
            }

             private set 
            { 
                if(!string.IsNullOrWhiteSpace(value)) 
                   _trackingCode = value;        
            }      
        }

        public string Description
        {
            get
            {
                return _description;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }

        public decimal Weight
        {
            get
            {
                return _weight;
            }

            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }
        public decimal DeliveryFee
        {
            get
            {
                return _deliveryFee;
            }

            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }
        public DeliveryAddress Destination { get; private set; }

        public string ShipmentType
        {
            get
            {
                if (this is ExpressShipment) return "Express";
                if (this is InternationalShipment) return "International";
                return "Standard";
            }
        }

        public abstract decimal EstimatedCost { get; }

        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1m, 50m, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            TotalShipmentsCreated++;
            _trackingCode = string.IsNullOrWhiteSpace(trackingCode)? "UNKNOWN": trackingCode;

            _description = string.IsNullOrWhiteSpace(description)  ? "Unknown": description;

            _weight = weight > 0 ? weight : 1m;

            _deliveryFee = deliveryFee > 0 ? deliveryFee : 50m;

            Destination = destination;
        }

        // Creates a new shipment of the same concrete type with an independent address.
        public Shipment CopyShipment()
        {
            DeliveryAddress addressCopy = CopyAddress(Destination);
            Shipment copy;

            if (this is ExpressShipment express)
            {

                copy = new ExpressShipment(TrackingCode, Description, Weight, DeliveryFee, addressCopy, express.ExtraFee);
            }
            else if (this is InternationalShipment international)
            {

                copy = new InternationalShipment(TrackingCode, Description, Weight, DeliveryFee, addressCopy,
                    international.DestinationCountry, international.CustomsFee);
            }
            else
            {

                copy = new StandardShipment(TrackingCode, Description, Weight, DeliveryFee, addressCopy);
            }

            copy.SetTrackingStatus(TrackingStatus);
            return copy;
        }

        // MemberwiseClone does not call a constructor, so it does not change the counter.
        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        // Deep copy retains the concrete shipment data and independently copies the address.
        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.Destination = CopyAddress(Destination);
            return copy;
        }

        private static DeliveryAddress CopyAddress(DeliveryAddress address)
        {
            return new DeliveryAddress(address.City, address.Street, address.BuildingNumber);
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public void UpdateWeight(double newWeight)
        {
            if (newWeight > 0)
            {
                Weight = (decimal)newWeight;
            }
        }

        public void UpdateWeight(double newWeight, double extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
            {
                Weight = (decimal)(newWeight + extraPackingWeight);
            }
        }

        public abstract void PrintShipment();
    }
}
