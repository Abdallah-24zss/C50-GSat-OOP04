namespace Session04_OOP
{
    public class Driver
    {
        #region Properties

        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        #endregion

        #region Constructor

        public Driver(int driverId, string fullName,
            string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }

        #endregion
    }
}