using AssignmentOOP01.Interfaces;
using AssignmentOOP01.Struct;
using AssignmentOOP01.Struct.Encapsulation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssignmentOOP01
{
//    internal class ExpressShipment : Shipment , IInsurable , ITrackable
//    {

//        private decimal extraFee;

//        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
//        {
//            ExtraFee = extraFee;
//        }

//        public decimal ExtraFee
//        {

//            get
//            {
//                return extraFee;
//            }
//            set
//            {
//                if (value >= 0)
//                {
//                    extraFee = value;
//                }
//            }

//        }

//        public override decimal EstimatedCost
//        {
//            get
//            {
//                return DeliveryFee + (Weight * 5) + ExtraFee;
//            }
//        }

//        public decimal CalculateInsurance()
//        {
//            return 0.08m * EstimatedCost;
//        }

//        public override Shipment CopyShipment()
//        {
//            return new ExpressShipment(
//         TrackingCode,
//         Description,
//         Weight,
//         DeliveryFee,
//         Destination,ExtraFee);
//        }

//        public override Shipment DeepCopy()
//        {
//            return new ExpressShipment(
//TrackingCode,
//Description,
//Weight,
//DeliveryFee,
//new DeliveryAddress(
// Destination.Street,
// Destination.City,
// Destination.BuildingNumber
//), ExtraFee
//);
//        }

//        public string GetTrackingStatus()
//        {
//            return $"Shipment {TrackingCode} is Out for Delivery";
//        }

//        public override void PrintShipment()
//        {
//            Console.WriteLine($"Tracking Code: {TrackingCode}");
//            Console.WriteLine($"Description: {Description}");
//            Console.WriteLine($"Weight: {Weight} KG");
//            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
//            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
//            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
//            Console.WriteLine($" Extra Fee : {ExtraFee} \n Estimated Cost : {EstimatedCost}");
//        }

//    }

}
