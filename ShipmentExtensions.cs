using System;
using System.Collections.Generic;
using System.Text;

namespace OOP05
{

    // This static class contains extension methods  that add useful behavior to Shipment without modifying it directly.
    public static class ShipmentExtensions
        {
            public static string GetSummary(
                this Shipment shipment)
            {
                string shipmentType = "";

                if (shipment is StandardShipment)
                {
                    shipmentType = "Standard";
                }
                else if (shipment is ExpressShipment)
                {
                    shipmentType = "Express";
                }
                else if (shipment is InternationalShipment)
                {
                    shipmentType = "International";
                }

                return shipment.TrackingCode
                    + " | "
                    + shipmentType
                    + " | "
                    + shipment.Weight
                    + " KG | "
                    + shipment.GetTrackingStatus();
            }
        // The this keyword makes GetSummary available  as if it were an instance method inside Shipment.


        public static bool IsDelivered(
                this Shipment shipment)
            {
                return shipment.GetTrackingStatus()
                    == "Delivered";
        }
        }
    }
