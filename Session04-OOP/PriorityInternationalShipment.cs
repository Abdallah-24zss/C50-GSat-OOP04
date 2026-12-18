using System;

namespace Session04_OOP
{
    #region Part02 - Q9 - Sealed Method

    public class PriorityInternationalShipment : InternationalShipment
    {
        #region Constructor

        public PriorityInternationalShipment(string trackingCode,string description,decimal weight,decimal deliveryFee,DeliveryAddress destination,
        string destinationCountry,decimal customsFee) : base(trackingCode, description, weight,deliveryFee, destination,
        destinationCountry, customsFee)
        {
        }

        #endregion

        #region Methods

       
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority Customs Report");
            base.GenerateCustomsReport();
        }

        #endregion
    }

    #endregion
}