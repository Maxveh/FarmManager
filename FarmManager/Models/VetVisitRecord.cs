using System.ComponentModel.DataAnnotations;

namespace FarmManager.Models
{
    public class VetVisitRecord
    {
        [Key]
        public int Id { get; set; }
        public int BookingId { get; set; }
        public Booking Booking { get; set; }
        public string Notes { get; set; }
        public bool IsCompleted { get; set; }
        public List<VaccinationRecord> VaccinationRecords { get; set; }
    }

    public class VaccinationRecord
    {
        [Key]
        public int Id { get; set; }
        public int VetVisitRecordId { get; set; }
        public VetVisitRecord VetVisitRecord { get; set; }
        public int VaccineTypeId { get; set; }
        public VaccineType VaccineType { get; set; }
        public int AnimalCount { get; set; }
    }

    public class DashboardViewModel
    {
        public int UpcomingAppointmentsCount { get; set; }
        public int CompletedVisitsCount { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<Booking> RecentBookings { get; set; }
    }
    public class VaccinationReportViewModel
    {
        public string VaccineName { get; set; }
        public int TotalAnimalsVaccinated { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
