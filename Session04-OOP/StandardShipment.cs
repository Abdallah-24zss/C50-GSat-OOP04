using System;

namespace Session04_OOP
{
    public class StandardShipment : Shipment
    {

        // Uses the inherited EstimatedCost without overriding it :
        #region Constructor

        public StandardShipment(string trackingCode,
            string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight,
                  deliveryFee, destination)
        {
        }

        #endregion

        #region Methods

        public override void PrintShipment()
        {
            Console.WriteLine("\nStandard Shipment");
            base.PrintShipment();
            Console.WriteLine("--------------------------------");
        }

        #endregion
    }
}