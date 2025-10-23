using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogiTrack
{
    internal class Shipment
    {
        public int orderID;
        public int shipmentID;
        public int driverID;
        public int VehicleID;
        public string pickupAddress;
        public string deliveryAddress;
        public DateTime actualPickupDate;
        public DateTime expextedDeliveryDate;
        public string status;
        public Shipment(int driverID, int VehicleID)
        {
            this.driverID = driverID;
            this.VehicleID = VehicleID;
        }
        public Shipment(int orderID, string status, DateTime expextedDeliveryDate)
        {
            this.orderID = orderID;
            this.status = status;
            this.expextedDeliveryDate = expextedDeliveryDate;
        }

        public Shipment()
        {
        }
        public Shipment(int orderID, int shipmentID, int driverID, int vehicleID, string pickupAddress, string deliveryAddress, DateTime actualPickupDate, DateTime expextedDeliveryDate, string status)
        {
            this.orderID = orderID;
            this.shipmentID = shipmentID;
            this.driverID = driverID;
            this.VehicleID = vehicleID;
            this.pickupAddress = pickupAddress;
            this.deliveryAddress = deliveryAddress;
            this.actualPickupDate = actualPickupDate;
            this.expextedDeliveryDate = expextedDeliveryDate;
            this.status = status;
        }
    }
}
