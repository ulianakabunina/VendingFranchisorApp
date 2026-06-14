using System;

namespace VendingFranchisorApp.Models
{
    public class VendingMachine
    {
        public int MachineID { get; set; }
        public string Location { get; set; }
        public string Model { get; set; }
        public string PaymentType { get; set; }
        public decimal FullIncome { get; set; }
        public string SerialNumber { get; set; }
        public string InventoryNumber { get; set; }
        public string Manufacturer { get; set; }
        public DateTime ManufactureDate { get; set; }
        public DateTime DateOfCommissioning { get; set; }
        public DateTime LastVerificationDate { get; set; }
        public int VerificationInterval { get; set; }
        public int ResourceHours { get; set; }
        public DateTime DateOfNextFixing { get; set; }
        public int MaintenanceTimeHours { get; set; }
        public string StatusName { get; set; }
        public string CountryName { get; set; }
        public DateTime InventoryDate { get; set; }
        public string LastCheckedByUser { get; set; }
    }
}