using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp7
{
    public class DeliveryCharge
    {
        public string DeliveryType { get; set; } = "";
        public int ChargePerKM { get; set; }

        public delegate int Delivery(int distance);

        public Delivery StandardDelivery=d => d * 10;

        public Delivery ExpressDelivery=d => d * 20;

        public Delivery PremiumDelivery=d => d * 30;

        /*
        public int StandardDeliveryCharge(int distance)
        {
            return distance * 10;
        }

        public int ExpressDeliveryCharge(int distance)
        {
            return distance * 20;
        }

        public int PremiumDeliveryCharge(int distance)
        {
            return distance * 30;
        }
        */
        public int CalculateDelivery(int distance, Delivery deliveryMethod)
        {
            return deliveryMethod(distance);
        }
    }


}
