using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment._9
{
    public abstract class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        public DeliveryAddress destination { set; get; }
        public string TrackingCode
        {
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
            get { return trackingCode; }
        }
        public string Description
        {
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
            get { return description; }
        }
        public decimal Weight
        {
            set
            {
                if (value >= 0)
                    weight = value;
            }
            get { return weight; }
        }
        public decimal DeliveryFee
        {
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
            get { return deliveryFee; }
        }
        public abstract decimal EstimatedCost { get; }
        public Shipment(string trackingCode)
        {
            this.trackingCode = trackingCode;
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            destination = default;
        }
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Weight = weight;
            Description = description;
            DeliveryFee = deliveryFee;
            this.destination = destination;
        }
        public void UpdateDiliveryFee(decimal newFee)
        {
            if (newFee > 0)
                deliveryFee = newFee;
        }
        public abstract void PrintShipment();
        public void UpdateWeight(decimal weight)
        {
            Weight = weight;
        }
        public void UpDateWeight(decimal weight, decimal extra)
        {
            Weight = weight + extra;
        }
    }
}
