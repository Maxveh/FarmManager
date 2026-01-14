using System.ComponentModel.DataAnnotations;
using System.Drawing.Imaging;
using System.Drawing;

namespace FarmManager.Models
{
    public class Event
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public string Location { get; set; }
        public int Capacity { get; set; }
        public decimal TicketPrice { get; set; }
        public string TrainerId { get; set; }
        public ApplicationUser Trainer { get; set; }
        public List<Taskk> Tasks { get; set; }
        public List<TrainerAvailability> TrainerAvailabilities { get; set; }

    }

    public class Ticket
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public int EventId { get; set; }
        public Event Event { get; set; }
        public string? QRCodePath { get; set; }
        public bool IsScanned { get; set; }
        public DateTime PurchaseDate { get; set; }
    }

    public class Taskk
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int EventId { get; set; }
        public Event Event { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int TotalMarks { get; set; }
        public List<Question> Questions { get; set; }
        public List<TaskSubmission> TaskSubmissions { get; set; }

    }
    
    public class Question
    {
        [Key]
        public int Id { get; set; }
        public int TaskId { get; set; }
        public Taskk Task { get; set; }
        public string QuestionText { get; set; }
        public QuestionType Type { get; set; }
        public List<QuestionOption> Options { get; set; }
        public int Marks { get; set; }
    }

    public enum QuestionType
    {
        MultipleChoice,
        TrueFalse
    }

    public class QuestionOption
    {
        [Key]
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public Question Question { get; set; }
        public string OptionText { get; set; }
        public bool IsCorrect { get; set; }
    }

    public class TaskSubmission
    {
        [Key]
        public int Id { get; set; }
        public int TaskId { get; set; }
        public Taskk Task { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public DateTime SubmissionTime { get; set; }
        public int Score { get; set; }
        public int? Grade { get; set; }

        public string? SubmissionContent { get; set; }

        public bool IsMarked { get; set; }
        public string? FeedbackFromTrainer { get; set; }
        public List<Answer> Answers { get; set; }

        public SubmissionStatus Status { get; set; }
    }

    public enum SubmissionStatus
    {
        Pending,
        Passed,
        Failed
    }

    public class Answer
    {
        [Key]
        public int Id { get; set; }
        public int TaskSubmissionId { get; set; }
        public TaskSubmission TaskSubmission { get; set; }
        public int QuestionId { get; set; }
        public Question Question { get; set; }
        public int? SelectedOptionId { get; set; }
        public QuestionOption SelectedOption { get; set; }
        public bool? TrueFalseAnswer { get; set; }
    }

    public class Certificate
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public int EventId { get; set; }
        public Event Event { get; set; }
        public DateTime IssueDate { get; set; }
        public string CertificateNumber { get; set; }
        public string AwardTitle { get; set; }
    }

    public class EmploymentOffer
    {
        [Key]
        public int Id { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public DateTime OfferDate { get; set; }
        public string OfferLetterPath { get; set; }
        public string ContractPath { get; set; }
        public bool IsOfferAccepted { get; set; }
        public bool IsContractSigned { get; set; }

        public string? EmployeeName { get; set; }
        public string? Position { get; set; }
        [Range(0, double.MaxValue, ErrorMessage = "Please enter a valid salary")]
        public decimal? Salary { get; set; }
        [Required]
        public DateTime? StartDate { get; set; }
        public string? AdditionalTerms { get; set; }
        public bool IsAdminSigned { get; set; }

        public DateTime? ContractSignedDate { get; set; }
        public bool IsReadyForEmployeeSignature { get; set; }
        public string? AdminSignature { get; set; }
        public DateTime? AdminSignedDate { get; set; }
        public string? EmployeeSignature { get; set; }
        public DateTime? EmployeeSignedDate { get; set; }
    }

  
   


    public class TrainerAvailability
    {
        [Key]
        public int Id { get; set; }
        public string TrainerId { get; set; }
        public ApplicationUser Trainer { get; set; }
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public bool IsBooked { get; set; }
        public int? BookedEventId { get; set; }
        public Event BookedEvent { get; set; }
    }

    public class EventRating
    {
        [Key]
        public int Id { get; set; }
        public int EventId { get; set; }
        public Event Event { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        public int Rating { get; set; }
        public string Feedback { get; set; }
    }

   
}

