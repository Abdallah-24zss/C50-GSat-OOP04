namespace Session04_OOP
{
    public static class DeliveryHelper
    {
        #region Methods

        // Dynamic Binding: Calls the appropriate overridden method based on the actual object type : 
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }

        #endregion
    }
}