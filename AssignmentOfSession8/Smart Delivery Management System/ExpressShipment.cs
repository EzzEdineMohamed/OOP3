using AssignmentOfSession6.Smart_Delivery_Management_System;
using System;

namespace AssignmentOfSession7.Smart_Delivery_Management_System
{
    internal class ExpressShipment : Shipment
    {
        private decimal extrafee;

        #region Properties

        public decimal ExtraFee
        {
            get { return extrafee; }

            set
            {
                if (value >= 0)
                {
                    extrafee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        #endregion


        #region Ctors

        public ExpressShipment(
            string trackingCode,
            string description,
            int weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination)
        {
            ExtraFee = extraFee;
        }

        #endregion


        #region Methods

        public override void PrintShipment()
        {
            Console.WriteLine($"TrackingCode: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"DeliveryFee: {DeliveryFee} EGP");
            Console.WriteLine($"ExtraFee: {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        #endregion
    }
}