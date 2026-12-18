using System;

namespace Session04_OOP
{
    public class DeliveryCenter
    {
        #region Fields

        private Shipment?[] shipments;

        #endregion

        #region Properties

        public string CenterName { get; set; } = "";
        public Driver? Driver { get; set; }

        #endregion

        #region Constructor

        public DeliveryCenter()
        {
            shipments = new Shipment?[20];
        }

        #endregion

        #region Indexers

        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return null;
            }

            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null &&
                        shipments[i]?.TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return null;
            }
        }

        #endregion

        #region Methods

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i]?.TrackingCode == trackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }

            return false;
        }

        // Dynamic Binding : The overridden method is selected at runtime based on the actual object type :

        public void PrintAllShipments()
        {
            foreach (Shipment? shipment in shipments)
            {
                shipment?.PrintShipment();
            }
        }

        #endregion

        #region Part02 Q7

        // Print tracking statuses using ITrackable interface :

        public void PrintTrackingStatuses()
        {
            foreach (var shipment in shipments)
            {
                if (shipment is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }

        #endregion
    }
}