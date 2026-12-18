namespace Session04_OOP
{
    #region Part02 - Q8 - Sealed Class

    // Prevents further inheritance.
    public sealed class CompletedShipment : Shipment
    {
        #region Constructor

        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        #endregion
    }

    #endregion
}