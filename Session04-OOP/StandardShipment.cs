using System;

namespace Session04_OOP
{
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {

       
        #region Constructor

        public StandardShipment(string trackingCode,
            string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight,
                  deliveryFee, destination)
        {
        }

        #endregion

        #region Part02 Q3

        // Override EstimatedCost and PrintShipment
        // for StandardShipment.

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\nStandard Shipment");

            PrintBasicDetails();

            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");

            Console.WriteLine("--------------------------------");
        }

        #endregion

        #region Part02 Q4

        // Implement tracking status for StandardShipment :

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }

        #endregion

        #region Part02 Q5

        // Calculate insurance for StandardShipment :

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        #endregion
    }
}