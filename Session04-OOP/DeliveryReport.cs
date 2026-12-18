using System;

namespace Session04_OOP
{
    #region Part02 Q6

    public class DeliveryReport
    {
        // Print the tracking status of any shipment :

        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        // Print the insurance cost of any shipment :

        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"Insurance Cost: {shipment.CalculateInsurance()} EGP");
        }
    }

    #endregion
}