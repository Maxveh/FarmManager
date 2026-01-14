using FarmManager.Models;
using System.ComponentModel.DataAnnotations;

namespace FarmManager.ViewModels
{
    public class SearchResultViewModel
    {
        public List<Event> Events { get; set; }
        public List<ApplicationUser> Users {get; set; }
    }

    public class DashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalEvents { get; set; }
        public int TotalTicketsSold { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class BuyTicketViewModel
    {
        public Event Event { get; set; }
        [Required]
        [CreditCard]
        public string CardNumber { get; set; }
        [Required]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/([0-9]{2})$", ErrorMessage = "Expiry date must be in MM/YY format")]
        public string ExpiryDate { get; set; }
        [Required]
        [StringLength(3, MinimumLength = 3)]
        public string CVV { get; set; }
        public decimal TicketPrice { get; set; }
    }

    public class CompleteTaskViewModel
    {
        public int TaskId { get; set; }
        public string TaskTitle { get; set; }
        public string TaskDescription { get; set; }
        [Required]
        public string SubmissionContent { get; set; }
        public List<QuestionViewModel> Questions { get; internal set; }
    }

    public class RateEventViewModel
    {
        public int EventId { get; set; }
        public string EventTitle { get; set; }
        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }
        [Required]
        public string Feedback { get; set; }
    }

    public class BookTrainerViewModel
    {
        public IEnumerable<TrainerAvailability> TrainerAvailabilities { get; set; }
        public IEnumerable<Event> Events { get; set; }
    }

    public class CreateTaskViewModel
    {
        public int EventId { get; set; }
        public string EventTitle { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Description { get; set; }

        [Required]
        public DateTime StartTime { get; set; }

        [Required]
        public DateTime EndTime { get; set; }

        public List<QuestionViewModel> Questions { get; set; } = new List<QuestionViewModel>();
    }

    public class QuestionViewModel
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; }
        public QuestionType Type { get; set; }

        [Required]
        [Range(1, 10)]
        public int Marks { get; set; }
        public List<QuestionOptionViewModel> Options { get; set; }
    }

   

    public class QuestionOptionViewModel
    {
        public int Id { get; set; }
        public string OptionText { get; set; }

        public bool IsCorrect { get; set; }
    }

    public class MarkSubmissionViewModel
    {
        public int SubmissionId { get; set; }
        public string TaskTitle { get; set; }
        public string UserName { get; set; }
        public List<AnswerViewModel> Answers { get; set; }
        public int TotalScore { get; set; }
        public string Feedback { get; set; }
        public SubmissionStatus Status { get; set; }

        // New property to store correct answers for each question
        public List<CorrectAnswerViewModel> CorrectAnswers { get; set; }

    }

    public class CorrectAnswerViewModel
    {
        public string QuestionText { get; set; }
        public string CorrectAnswer { get; set; }
        public int QuestionId { get; set; }
        public string CorrectAnswerText { get; set; }
    }

   



    public class AnswerViewModel
    {
        public string QuestionText { get; set; }
        public QuestionType QuestionType { get; set; }
        public string SelectedOptionText { get; set; }
        public bool? TrueFalseAnswer { get; set; }
        public string CorrectAnswer { get; set; }
        public int Marks { get; set; }

        public int QuestionId { get; set; } // To identify the question
    }

   
    public class TaskDetailsViewModel
    {
        public int TaskId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public List<QuestionViewModel> Questions { get; set; }
    }
    public class TaskSubmissionViewModel
    {
        public int TaskId { get; set; }
        public List<AnswerSubmissionViewModel> Answers { get; set; }
    }

    public class AnswerSubmissionViewModel
    {
        public int QuestionId { get; set; }
        public int? SelectedOptionId { get; set; }
        public bool? TrueFalseAnswer { get; set; }
    }

    public class TaskWithSubmissionsViewModel
    {
        public int TaskId { get; set; }
        public string TaskTitle { get; set; }
        public string EventTitle { get; set; }
        public int TotalSubmissions { get; set; }
        public int UnmarkedSubmissions { get; set; }
    }

    public class ReviewSubmissionsViewModel
    {
        public int TaskId { get; set; }
        public string TaskTitle { get; set; }
        public List<SubmissionViewModel> Submissions { get; set; }
    }

    public class SubmissionViewModel
    {
        public int SubmissionId { get; set; }
        public string UserName { get; set; }
        public DateTime SubmissionTime { get; set; }
        public bool IsMarked { get; set; }
        public int? Score { get; set; }
    }

    // MarkSubmissionViewModel remains the same as before

    public class EmploymentOfferViewModel
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string UserName { get; set; }
        public DateTime OfferDate { get; set; }
        public string OfferLetterPath { get; set; }
        public string ContractPath { get; set; }
        public bool IsOfferAccepted { get; set; }
        public bool IsContractSigned { get; set; }
    }

    public class PassedAttendeeViewModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string EventTitle { get; set; }
        public int Score { get; set; }

        public List<Event> Events { get; set; }
    }

    public class PassedEmployeesViewModel
    {
        public List<EventViewModel> Events { get; set; }
    }

    public class EventViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public List<ApplicationUser> PassedEmployees { get; set; }
    }
    public class ReviewSignedContractViewModel
    {
        public int OfferId { get; set; }
        public string EmployeeName { get; set; }
        public string SignedContractPath { get; set; }
        public DateTime OfferDate { get; set; }
        public string EmployeeEmail { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public DateTime ContractSignedDate { get; set; }
    }

    public class EditContractViewModel
    {
        public int OfferId { get; set; }
        public string EmployeeName { get; set; }
        public string Position { get; set; }
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Please enter a valid salary")]
        public decimal Salary { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        public string AdditionalTerms { get; set; }
        public string OfferLetterContent { get; set; }
        public string ContractContent { get; set; }
    }
}
