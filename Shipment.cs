using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05
{
    public abstract partial class Shipment : ITrackable
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        private static int TotalShipmentsCreated;
        // 3mlt static variable 3shan a3rf a3ml count l kol el shipments elly et3mlt

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }
        // 3mlt static constructor 3shan a3rf aghz el static field mra wa7da , w msh byt3ml manual .
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
        //b2dr anadeha mn ghyr ma a3ml object mn el class , 3shan hya static.

        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }

            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    trackingCode = value;
                }
            }
        }

        public string Description
        {
            get
            {
                return description;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }

        public decimal Weight
        {
            get
            {
                return weight;
            }

            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }

            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }

        public DeliveryAddress Destination
        {
            get;
            set;
        }


        public abstract decimal EstimatedCost
        {
            get;
        }
        //3mlt estimated cost abstract 3shan kol class y3ml override w y7sb el cost bta3o

        public Shipment(
                string trackingCode,
                string description,
                decimal weight,
                decimal deliveryFee,
                DeliveryAddress destination)
        {

            this.trackingCode = "Unknown";
            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 1;

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
            TotalShipmentsCreated++;
            // Every time a new Shipment object is created, increase the shared shipment counter.
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }


        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                Weight = newWeight;
            }
        }


        public void UpdateWeight(
            decimal newWeight,
            decimal extraPackingWeight)
        {
            decimal totalWeight = newWeight + extraPackingWeight;

            if (totalWeight > 0)
            {
                Weight = totalWeight;
            }
        }


        public abstract void PrintShipment();

        //3mlt print shipment abstract brdo 3shan kol class y3ml override w y print hagto

        public Shipment CopyShipment()
        {
            return ShallowCopy();
        }
        //3mlt method CopyShipment 3shan a3ml copy l shipment object w return l copied object

        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }
        
        //hya hna msh  nfs el original shipment object bs el member still shared. 
        
        public Shipment DeepCopy()
        {
            Shipment copiedShipment = (Shipment)MemberwiseClone();

            copiedShipment.Destination = new DeliveryAddress(
                Destination.City,
                Destination.Street,
                Destination.BuildingNumber
            );

            return copiedShipment;
        }
        // Deep copy creates a new Shipment object and also creates a separate DeliveryAddress object.
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine(
                "Tracking status changed to: " + newStatus
            );
        }
        //da implementation l el partial method elly 3mlna declaration hnaak.
    }
}
