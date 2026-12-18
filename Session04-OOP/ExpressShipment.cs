using System;

namespace Session04_OOP
{
    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        #region Fields

        private decimal extraFee;

        #endregion

        #region Properties

        public decimal ExtraFee
        {
            get
            {
                return extraFee;
            }

            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }


        #endregion

        #region Constructor

        public ExpressShipment(string trackingCode,
            string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight,
                  deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        #endregion


        #region Part02 Q3

        // Override EstimatedCost and PrintShipment for ExpressShipment :

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\nExpress Shipment");

            PrintBasicDetails();

            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");

            Console.WriteLine("--------------------------------");
        }

        #endregion

        #region Part02 Q4

        // Implement tracking status for ExpressShipment :

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        #endregion

        #region Part02 Q5

        // Calculate insurance for ExpressShipment :

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }

        #endregion

    }
}   