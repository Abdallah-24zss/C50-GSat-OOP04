using System;

namespace Session04_OOP
{
    #region Part02 Q1 

    // Change the Shipment class into an abstract class.
    // It should still contain, with all validation rules kept:
    // TrackingCode : string
    // Description  : string
    // Weight       : decimal
    // DeliveryFee  : decimal
    // Destination  : DeliveryAddress
    public abstract class Shipment
    {
        #region Fields

        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;

        #endregion

        #region Properties

        public string TrackingCode
        {
            get
            {
                return trackingCode;
            }

            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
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
                    description = value;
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
                    weight = value;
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
                    deliveryFee = value;
            }
        }

        // Composition: Each shipment owns its own copy of the delivery address B: 
        public DeliveryAddress Destination { get; set; }


        #endregion

        #region Constructors

        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1, 50, default)
        {
        }

        public Shipment(string trackingCode,
            string description, decimal weight,
            decimal deliveryFee, DeliveryAddress destination)
        {
            this.trackingCode = "Unknown";
            this.description = "Unknown";
            this.weight = 1;
            this.deliveryFee = 50;

            Destination = destination;

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        #endregion

        #region Methods

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        protected void PrintBasicDetails()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        }

        #endregion


        #region Part02 Q2

        // Inside Shipment, add:
        // Abstract Property: decimal EstimatedCost
        // Abstract Method: void PrintShipment()

        // Each shipment type calculates its own estimated cost.
        // Each shipment type prints its own information.

        public abstract decimal EstimatedCost { get; }

        public abstract void PrintShipment();

        #endregion
        #region Assignment03 Q1 - Method Overloading

        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight,
            decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0)
                Weight = newWeight + packingWeight;
        }

        #endregion
    }
    #endregion
}