using AssignmentOfSession6.Smart_Delivery_Management_System;
using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOfSession8.Smart_Delivery_Management_System
{
    internal sealed class CompletedShipment : Shipment
    {
        #region Ctors
        public CompletedShipment(
            string trackingCode,
            string description,
            int weight,
            decimal deliveryFee,
            DeliveryAddress destination)
                : base(trackingCode, description, weight, deliveryFee, destination)
        {
        } 
        #endregion
    }
}
