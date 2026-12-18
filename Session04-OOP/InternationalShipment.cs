using System;

namespace Session04_OOP
{
    public class InternationalShipment : Shipment
    {
        #region Fields

        private string destinationCountry = "Unknown";
        private decimal customsFee;

        #endregion

        #region Properties

        public string DestinationCountry
        {
            get
            {
                return destinationCountry;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get
            {
                return customsFee;
            }

            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + CustomsFee;
            }
        }

        #endregion

        #region Constructor

        public InternationalShipment(string trackingCode,
            string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination,
            string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight,
                  deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        #endregion

        #region Methods

        public override void PrintShipment()
        {
            Console.WriteLine("\nInternational Shipment");

            PrintBasicDetails();

            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");

            Console.WriteLine("--------------------------------");
        }
        #endregion


        #region Part02 - Q9 - Sealed Method

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("International Customs Report");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
        }

        #endregion

    }
}