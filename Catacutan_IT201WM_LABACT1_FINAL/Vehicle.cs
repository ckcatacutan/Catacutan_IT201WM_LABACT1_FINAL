using System;

namespace Catacutan_IT201WM_LABACT1_FINAL
{
    public class Vehicle
    {
        public string PlateNumber { get; set; }
        public string VehicleType { get; set; }
        public double HoursParked { get; set; }
        public string SlotNumber { get; set; }
        public bool HasDiscount { get; set; }
        public string DiscountType { get; set; }
        public DateTime EntryTime { get; set; }

        public Vehicle(string plateNumber, string vehicleType, double hoursParked, string slotNumber, bool hasDiscount = false, string discountType = "None")
        {
            PlateNumber = plateNumber;
            VehicleType = vehicleType;
            HoursParked = hoursParked;
            SlotNumber = slotNumber;
            HasDiscount = hasDiscount;
            DiscountType = discountType;
            EntryTime = DateTime.Now;
        }

        public double GetHourlyRate()
        {
            switch (VehicleType)
            {
                case "Car":        return 50.0;
                case "Motorcycle": return 30.0;
                case "Van":        return 70.0;
                default:           return 50.0;
            }
        }

        public double ComputeBaseFee()
        {
            double rate = GetHourlyRate();
            if (HoursParked > 8)
                return (rate * 8) + ((HoursParked - 8) * rate * 1.5);
            return rate * HoursParked;
        }

        public double ComputeOvertimeFee()
        {
            if (HoursParked <= 8) return 0;
            return (HoursParked - 8) * GetHourlyRate() * 0.5;
        }

        public double ComputeStandardFee()
        {
            return GetHourlyRate() * Math.Min(HoursParked, 8);
        }

        public double ComputeDiscount(double baseFee)
        {
            if (!HasDiscount) return 0;
            if (DiscountType == "Senior Citizen") return baseFee * 0.20;
            if (DiscountType == "Employee")        return baseFee * 0.15;
            return 0;
        }

        public double ComputeTotalFee()
        {
            double baseFee = ComputeBaseFee();
            double discount = ComputeDiscount(baseFee);
            return baseFee - discount + 20.0;
        }

        public string GenerateReceipt()
        {
            double rate      = GetHourlyRate();
            double stdFee    = ComputeStandardFee();
            double otFee     = ComputeOvertimeFee();
            double baseFee   = ComputeBaseFee();
            double discount  = ComputeDiscount(baseFee);
            double total     = ComputeTotalFee();

            string r = "";
            r += "===========================================\r\n";
            r += "      SMART PARKING MANAGEMENT SYSTEM     \r\n";
            r += "            PARKING RECEIPT               \r\n";
            r += "===========================================\r\n";
            r += $"Date/Time    : {EntryTime:MM/dd/yyyy hh:mm tt}\r\n";
            r += "-------------------------------------------\r\n";
            r += $"Plate Number : {PlateNumber}\r\n";
            r += $"Vehicle Type : {VehicleType}\r\n";
            r += $"Parking Slot : {SlotNumber}\r\n";
            r += $"Hours Parked : {HoursParked} hour(s)\r\n";
            r += "-------------------------------------------\r\n";
            r += $"Rate/Hour    : P{rate:F0}\r\n";
            r += $"Standard Fee : P{stdFee:F0}\r\n";
            if (otFee > 0) r += $"Overtime Fee : P{otFee:F0}\r\n";
            if (HasDiscount && discount > 0)
                r += $"Discount ({DiscountType}): -P{discount:F0}\r\n";
            r += $"Service Charge: P20\r\n";
            r += "-------------------------------------------\r\n";
            r += $"TOTAL AMOUNT : P{total:F0}\r\n";
            r += "===========================================\r\n";
            r += "    Thank you for parking with us!        \r\n";
            r += "===========================================\r\n";
            return r;
        }
    }
}
