using AssignmentOfSession6.Smart_Delivery_Management_System;
using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOfSession7.Smart_Delivery_Management_System
{
    internal class StandardShipment : Shipment
    {
        #region Ctors
        public StandardShipment(string trackingCode,
        string description,
        int weight,
        decimal deliveryFee,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        #endregion


        #region Methods
        public override void PrintShipment()
        {
            Console.WriteLine($"TrackingCode: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"DeliveryFee: {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
        #endregion
    }
}
