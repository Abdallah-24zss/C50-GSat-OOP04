using System;

namespace Session04_OOP
{
    public class ExpressShipment : Shipment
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

        // Overrides the base cost to include the extra fee :
        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + ExtraFee;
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

        #region Methods

        public override void PrintShipment()
        {
            Console.WriteLine("\nExpress Shipment");

            PrintBasicDetails();

            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");

            Console.WriteLine("--------------------------------");
        }

        #endregion
    }
}