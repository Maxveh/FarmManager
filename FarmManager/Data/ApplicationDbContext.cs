using FarmManager.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FarmManager.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<StockItem> StockItems { get; set; }
        public DbSet<ApplicationEmployee> ApplicationEmployees { get; set; }
        public DbSet<Certificate> Certificates { get; set; }

        public DbSet<ShoppingCart> ShoppingCarts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<DriverAssign> DriverAssigns { get; set; }
        public DbSet<Signature> Signatures { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Feed> Feeds { get; set; }
        public DbSet<ChickenGroup> ChickenGroups { get; set; }
        public DbSet<FeedingSchedule> FeedingSchedules { get; set; }
        public DbSet<FeedingTask> FeedingTasks { get; set; }
        public DbSet<VetBookingSlot> VetBookingSlots { get; set; }
        public DbSet<VaccineType> VaccineTypes { get; set; }
        public DbSet<CheckupType> CheckupTypes { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<BookingService> BookingServices { get; set; }
        public DbSet<VetVisitRecord> VetVisitRecords { get; set; }
        public DbSet<VaccinationRecord> VaccinationRecords { get; set; }

        public DbSet<Event> Events { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Taskk> Tasks { get; set; }
        public DbSet<TaskSubmission> TaskSubmissions { get; set; }
        public DbSet<TrainerAvailability> TrainerAvailabilities { get; set; }
        public DbSet<EventRating> EventRatings { get; set; }

        
        public DbSet<Question> Questions { get; set; }
        public DbSet<QuestionOption> QuestionOptions { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<EmploymentOffer> EmploymentOffers { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Order>()
                 .Property(o => o.Status)
                 .HasConversion<string>();

            // StockItem-Supplier (ApplicationUser) relationship
            modelBuilder.Entity<StockItem>()
                .HasOne(si => si.Supplier)
                .WithMany()
                .HasForeignKey(si => si.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            // CartItem-StockItem relationship
            modelBuilder.Entity<CartItem>()
                .HasOne(ci => ci.StockItem)
                .WithMany()
                .HasForeignKey(ci => ci.StockItemId)
                .OnDelete(DeleteBehavior.Restrict);

            // CartItem-ShoppingCart relationship
            modelBuilder.Entity<CartItem>()
         .HasOne(ci => ci.ShoppingCart)
         .WithMany(sc => sc.Items)
         .HasForeignKey(ci => ci.ShoppingCartId)
         .OnDelete(DeleteBehavior.Cascade);

            // Order-User (ApplicationUser) relationship
            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany()
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // OrderItem-Order relationship
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Restrict);

            // OrderItem-StockItem relationship
            modelBuilder.Entity<OrderItem>()
                .HasOne(oi => oi.StockItem)
                .WithMany()
                .HasForeignKey(oi => oi.StockItemId)
                .OnDelete(DeleteBehavior.Restrict);

            // Review-StockItem relationship
            modelBuilder.Entity<Review>()
                .HasOne(r => r.StockItem)
                .WithMany()
                .HasForeignKey(r => r.StockItemId)
                .OnDelete(DeleteBehavior.Restrict);

            // Review-User (ApplicationUser) relationship
            modelBuilder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // ShoppingCart -> ApplicationUser (Restrict delete behavior)
            modelBuilder.Entity<ShoppingCart>()
                .HasOne(sc => sc.User)
                .WithMany() // assuming users can have multiple shopping carts, adjust if needed
                .HasForeignKey(sc => sc.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ShoppingCart>()
           .HasMany(c => c.Items)
           .WithOne(i => i.ShoppingCart)
           .HasForeignKey(i => i.ShoppingCartId)
           .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Sender)
                .WithMany()  // Assuming no navigation property on ApplicationUser
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Message>()
                .HasOne(m => m.Receiver)
                .WithMany()  // Assuming no navigation property on ApplicationUser
                .HasForeignKey(m => m.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);

            // DriverAssign Relationships
            modelBuilder.Entity<DriverAssign>()
                .HasOne(da => da.Order)
                .WithMany(o => o.DriverAssigns)  // Assuming Order has a DriverAssignments collection
                .HasForeignKey(da => da.OrderId)
                .OnDelete(DeleteBehavior.Cascade);  // Choose the appropriate delete behavior

            modelBuilder.Entity<DriverAssign>()
                .HasOne(da => da.Inspector)
                .WithMany()  // Assuming no navigation property on IdentityUser
                .HasForeignKey(da => da.InspectorId)
                .OnDelete(DeleteBehavior.Restrict);  // Optional foreign key

            // Signature Relationships
            modelBuilder.Entity<Signature>()
                .HasOne(s => s.DriverAssign)
                .WithMany(da => da.Signatures)  // Assuming DriverAssign has a Signatures collection
                .HasForeignKey(s => s.DriverAssignId)
                .OnDelete(DeleteBehavior.Cascade);  // Choose the appropriate delete behavior

            modelBuilder.Entity<Signature>()
                .HasOne(s => s.Order)
                .WithMany(o => o.Signatures)  // Assuming Order has a Signatures collection
                .HasForeignKey(s => s.OrderId)
                .OnDelete(DeleteBehavior.Restrict);  // Choose the appropriate delete behavior

            modelBuilder.Entity<FeedingSchedule>()
                .HasOne(fs => fs.ChickenGroup)
                .WithMany()
                .HasForeignKey(fs => fs.ChickenGroupId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FeedingSchedule>()
                .HasOne(fs => fs.Feed)
                .WithMany()
                .HasForeignKey(fs => fs.FeedId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FeedingTask>()
                .HasOne(ft => ft.FeedingSchedule)
                .WithMany()
                .HasForeignKey(ft => ft.FeedingScheduleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<FeedingTask>()
                .HasOne(ft => ft.FarmWorker)
                .WithMany()
                .HasForeignKey(ft => ft.FarmWorkerId)
                .OnDelete(DeleteBehavior.Restrict);

            // VetBookingSlot configuration
            modelBuilder.Entity<VetBookingSlot>()
                .HasOne(v => v.Vet)
                .WithMany()
                .HasForeignKey(v => v.VetId)
                .OnDelete(DeleteBehavior.Restrict); // Restrict delete to avoid orphaned records

            // Booking configuration
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.VetBookingSlot)
                .WithMany()
                .HasForeignKey(b => b.VetBookingSlotId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.FarmManager)
                .WithMany()
                .HasForeignKey(b => b.FarmManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            // BookingService configuration
            modelBuilder.Entity<BookingService>()
                .HasOne(bs => bs.Booking)
                .WithMany(b => b.Services)
                .HasForeignKey(bs => bs.BookingId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BookingService>()
                .HasOne(bs => bs.VaccineType)
                .WithMany()
                .HasForeignKey(bs => bs.VaccineTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<BookingService>()
                .HasOne(bs => bs.CheckupType)
                .WithMany()
                .HasForeignKey(bs => bs.CheckupTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // VetVisitRecord configuration
            modelBuilder.Entity<VetVisitRecord>()
                .HasOne(vvr => vvr.Booking)
                .WithMany()
                .HasForeignKey(vvr => vvr.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            // VaccinationRecord configuration
            modelBuilder.Entity<VaccinationRecord>()
                .HasOne(vr => vr.VetVisitRecord)
                .WithMany(vvr => vvr.VaccinationRecords)
                .HasForeignKey(vr => vr.VetVisitRecordId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<VaccinationRecord>()
                .HasOne(vr => vr.VaccineType)
                .WithMany()
                .HasForeignKey(vr => vr.VaccineTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            //// Event - Trainer relationship
            //modelBuilder.Entity<Event>()
            //    .HasOne(e => e.Trainer)
            //    .WithMany() // Assuming one trainer can have multiple events
            //    .HasForeignKey(e => e.TrainerId)
            //    .OnDelete(DeleteBehavior.Restrict); // To prevent cascade delete

            //// Ticket - User relationship
            //modelBuilder.Entity<Ticket>()
            //    .HasOne(t => t.User)
            //    .WithMany() // Assuming a user can have many tickets
            //    .HasForeignKey(t => t.UserId)
            //    .OnDelete(DeleteBehavior.Restrict);

            //// Ticket - Event relationship
            //modelBuilder.Entity<Ticket>()
            //    .HasOne(t => t.Event)
            //    .WithMany() // Assuming an event can have many tickets
            //    .HasForeignKey(t => t.EventId)
            //    .OnDelete(DeleteBehavior.Cascade); // If event is deleted, tickets should be deleted

            //// Task - Event relationship
            //modelBuilder.Entity<Models.Taskk>()
            //    .HasOne(t => t.Event)
            //    .WithMany() // Assuming one event can have many tasks
            //    .HasForeignKey(t => t.EventId)
            //    .OnDelete(DeleteBehavior.Cascade);

            //// TaskSubmission - Task relationship
            //modelBuilder.Entity<TaskSubmission>()
            //    .HasOne(ts => ts.Task)
            //    .WithMany() // Assuming one task can have many submissions
            //    .HasForeignKey(ts => ts.TaskId)
            //    .OnDelete(DeleteBehavior.Cascade);

            //// TaskSubmission - User relationship
            //modelBuilder.Entity<TaskSubmission>()
            //    .HasOne(ts => ts.User)
            //    .WithMany() // Assuming a user can have many task submissions
            //    .HasForeignKey(ts => ts.UserId)
            //    .OnDelete(DeleteBehavior.Restrict);

            //// TrainerAvailability - Trainer relationship
            //modelBuilder.Entity<TrainerAvailability>()
            //    .HasOne(ta => ta.Trainer)
            //    .WithMany() // Assuming a trainer can have multiple availabilities
            //    .HasForeignKey(ta => ta.TrainerId)
            //    .OnDelete(DeleteBehavior.Restrict);

            //// EventRating - Event relationship
            //modelBuilder.Entity<EventRating>()
            //    .HasOne(er => er.Event)
            //    .WithMany() // Assuming one event can have multiple ratings
            //    .HasForeignKey(er => er.EventId)
            //    .OnDelete(DeleteBehavior.Cascade);

            //// EventRating - User relationship
            //modelBuilder.Entity<EventRating>()
            //    .HasOne(er => er.User)
            //    .WithMany() // Assuming a user can give multiple ratings
            //    .HasForeignKey(er => er.UserId)
            //    .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Event>()
            .HasOne(e => e.Trainer)
            .WithMany()
            .HasForeignKey(e => e.TrainerId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Event>()
                .HasMany(e => e.Tasks)
                .WithOne(t => t.Event)
                .HasForeignKey(t => t.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Event>()
                .HasMany(e => e.TrainerAvailabilities)
                .WithOne(ta => ta.BookedEvent)
                .HasForeignKey(ta => ta.BookedEventId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Event)
                .WithMany()
                .HasForeignKey(t => t.EventId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Taskk>()
                .HasMany(t => t.Questions)
                .WithOne(q => q.Task)
                .HasForeignKey(q => q.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Taskk>()
                .HasMany(t => t.TaskSubmissions)
                .WithOne(ts => ts.Task)
                .HasForeignKey(ts => ts.TaskId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Question>()
                .HasMany(q => q.Options)
                .WithOne(o => o.Question)
                .HasForeignKey(o => o.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TaskSubmission>()
                .HasOne(ts => ts.User)
                .WithMany()
                .HasForeignKey(ts => ts.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TaskSubmission>()
                .HasMany(ts => ts.Answers)
                .WithOne(a => a.TaskSubmission)
                .HasForeignKey(a => a.TaskSubmissionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Answer>()
                .HasOne(a => a.Question)
                .WithMany()
                .HasForeignKey(a => a.QuestionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Answer>()
                .HasOne(a => a.SelectedOption)
                .WithMany()
                .HasForeignKey(a => a.SelectedOptionId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Certificate>()
                .HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Certificate>()
                .HasOne(c => c.Event)
                .WithMany()
                .HasForeignKey(c => c.EventId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EmploymentOffer>()
                .HasOne(eo => eo.User)
                .WithMany()
                .HasForeignKey(eo => eo.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TrainerAvailability>()
                .HasOne(ta => ta.Trainer)
                .WithMany()
                .HasForeignKey(ta => ta.TrainerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EventRating>()
                .HasOne(er => er.Event)
                .WithMany()
                .HasForeignKey(er => er.EventId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EventRating>()
                .HasOne(er => er.User)
                .WithMany()
                .HasForeignKey(er => er.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
