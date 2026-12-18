using System;

namespace Session03_OOP
{
    public class StandardShipment : Shipment
    {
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