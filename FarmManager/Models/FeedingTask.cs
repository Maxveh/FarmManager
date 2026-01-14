using System.ComponentModel.DataAnnotations;

namespace FarmManager.Models
{
    public class FeedingTask
    {
        [Key]
        public int Id { get; set; }
        public int? FeedingScheduleId { get; set; }
        public FeedingSchedule? FeedingSchedule { get; set; }
        public string? FarmWorkerId { get; set; }
        public ApplicationUser? FarmWorker { get; set; }
        public DateTime ScheduledTime { get; set; }
        public bool? IsCompleted { get; set; }
        public DateTime? CompletionTime { get; set; }
    }
}
