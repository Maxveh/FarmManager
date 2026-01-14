using FarmManager.Data;
using FarmManager.Models;
using Microsoft.EntityFrameworkCore;

namespace FarmManager.Services
{
    public interface IBookingService
    {
        Task<List<VetBookingSlot>> GetAvailableSlots(DateTime startDate, DateTime endDate);
        Task<Booking> CreateBooking(int slotId, string farmManagerId, List<BookingService> services);
        Task ConfirmPayment(int bookingId);
        Task<decimal> CalculateTotalCost(List<BookingService> services);
        Task<VetVisitRecord> RecordVisit(int bookingId, VetVisitRecord record);
    }

    public class BookingServic : IBookingService
    {
        private readonly ApplicationDbContext _context;

        public BookingServic(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<VetBookingSlot>> GetAvailableSlots(DateTime startDate, DateTime endDate)
        {
            return await _context.VetBookingSlots
                .Where(s => s.StartTime >= startDate && s.EndTime <= endDate && !s.IsBooked)
                .ToListAsync();
        }

        public async Task<Booking> CreateBooking(int slotId, string farmManagerId, List<BookingService> services)
        {
            var slot = await _context.VetBookingSlots.FindAsync(slotId);
            if (slot == null || slot.IsBooked)
            {
                throw new InvalidOperationException("The selected slot is not available.");
            }

            var totalCost = await CalculateTotalCost(services);

            var booking = new Booking
            {
                VetBookingSlotId = slotId,
                FarmManagerId = farmManagerId,
                Services = services,
                TotalCost = totalCost,
                Status = BookingStatus.Pending,
                ConfirmationCode = GenerateConfirmationCode()
            };

            _context.Bookings.Add(booking);
            slot.IsBooked = true;
            await _context.SaveChangesAsync();

            return booking;
        }

        public async Task ConfirmPayment(int bookingId)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking == null)
            {
                throw new InvalidOperationException("Booking not found.");
            }

            booking.IsPaid = true;
            booking.Status = BookingStatus.Confirmed;
            await _context.SaveChangesAsync();
        }

        public async Task<decimal> CalculateTotalCost(List<BookingService> services)
        {
            decimal total = 0;
            foreach (var service in services)
            {
                if (service.VaccineTypeId.HasValue)
                {
                    var vaccine = await _context.VaccineTypes.FindAsync(service.VaccineTypeId.Value);
                    total += vaccine.Cost * service.AnimalCount;
                }
                else if (service.CheckupTypeId.HasValue)
                {
                    var checkup = await _context.CheckupTypes.FindAsync(service.CheckupTypeId.Value);
                    total += checkup.Cost * service.AnimalCount;
                }
            }
            return total;
        }

        public async Task<VetVisitRecord> RecordVisit(int bookingId, VetVisitRecord record)
        {
            var booking = await _context.Bookings
                .Include(b => b.Services)
                .FirstOrDefaultAsync(b => b.Id == bookingId);

            if (booking == null)
            {
                throw new InvalidOperationException("Booking not found.");
            }

            record.BookingId = bookingId;
            _context.VetVisitRecords.Add(record);

            booking.Status = BookingStatus.Completed;
            await _context.SaveChangesAsync();

            return record;
        }

        private string GenerateConfirmationCode()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
        }
    }
}
