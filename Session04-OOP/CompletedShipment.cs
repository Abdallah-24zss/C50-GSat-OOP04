namespace Session04_OOP
{
    #region Part02 - Q8 - Sealed Class

    // Prevents further inheritance.
    public sealed class CompletedShipment : Shipment, ITrackable
    {
        #region Constructor

        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        #endregion

        #region Part02 Q3

        // Implement inherited abstract members :

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("\nCompleted Shipment");

            PrintBasicDetails();

            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        #endregion

        #region Part02 Q4

        // Implement tracking status for CompletedShipment :

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        #endregion


    #endregion
    }


}