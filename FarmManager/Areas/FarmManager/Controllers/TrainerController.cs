using FarmManager.Data;
using FarmManager.Models;
using FarmManager.Services;
using FarmManager.Utility;
using FarmManager.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FarmManager.Areas.FarmManager.Controllers
{
    [Area("FarmManager")]

    public class TrainerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEmailSender _emailSender;
        private readonly ICertificateGenerator _certificateGenerator;


        public TrainerController(ApplicationDbContext context, IEmailSender emailSender, UserManager<IdentityUser> userManager, ICertificateGenerator certificateGenerator)
        {
            _context = context;
            _userManager = userManager;
            _emailSender = emailSender;
            _certificateGenerator = certificateGenerator;
        }

        public async Task<IActionResult> CreateAvailability()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAvailability(TrainerAvailability model)
        {
            //if (ModelState.IsValid)
            //{
                var currentUser = await _userManager.GetUserAsync(User);
                model.TrainerId = currentUser.Id;
                _context.TrainerAvailabilities.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(MyAvailabilities));
            //}
            //return View(model);
        }

        public async Task<IActionResult> MyAvailabilities()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var availabilities = await _context.TrainerAvailabilities
                .Where(ta => ta.TrainerId == currentUser.Id)
                .ToListAsync();
            return View(availabilities);
        }

        public async Task<IActionResult> PendingBookings()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var pendingBookings = await _context.TrainerAvailabilities
                .Where(ta => ta.TrainerId == currentUser.Id && ta.IsBooked == false && ta.BookedEvent.TrainerId != null)
                .Include(ta => ta.BookedEvent)
                .ToListAsync();
            return View(pendingBookings);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveBooking(int availabilityId)
        {
            var availability = await _context.TrainerAvailabilities
                .Include(ta => ta.BookedEvent)
                .FirstOrDefaultAsync(ta => ta.Id == availabilityId);

            if (availability == null)
            {
                return NotFound();
            }
            availability.IsBooked = true;
            availability.BookedEvent.TrainerId = availability.TrainerId;
            _context.TrainerAvailabilities.Update(availability);
            _context.Events.Update(availability.BookedEvent);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(PendingBookings));
        }

        [HttpPost]
        public async Task<IActionResult> DeclineBooking(int availabilityId)
        {
            var availability = await _context.TrainerAvailabilities
                .FindAsync(availabilityId);

            if (availability == null)
            {
                return NotFound();
            }

            availability.IsBooked = false;
            availability.BookedEventId = null;
            _context.TrainerAvailabilities.Update(availability);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(PendingBookings));
        }

        public async Task<IActionResult> AssessTask(int taskSubmissionId)
        {
            var taskSubmission = await _context.TaskSubmissions
                .Include(ts => ts.Task)
                .Include(ts => ts.User)
                .FirstOrDefaultAsync(ts => ts.Id == taskSubmissionId);

            if (taskSubmission == null)
            {
                return NotFound();
            }

            return View(taskSubmission);
        }

        [HttpPost]
        public async Task<IActionResult> AssessTask(int taskSubmissionId, int grade)
        {
            var taskSubmission = await _context.TaskSubmissions.FindAsync(taskSubmissionId);
            if (taskSubmission == null)
            {
                return NotFound();
            }

            taskSubmission.Grade = grade;
            _context.TaskSubmissions.Update(taskSubmission);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(MyTasks));
        }

        public async Task<IActionResult> MyTasks()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var tasks = await _context.Tasks
                .Where(t => t.Event.TrainerId == currentUser.Id)
                .Include(t => t.Event)
                .ToListAsync();
            return View(tasks);
        }

        public async Task<IActionResult> ApprovedEvents()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var approvedEvents = await _context.Events
                .Where(e => e.TrainerId == currentUser.Id &&
                            e.TrainerAvailabilities.Any(ta => ta.IsBooked == true))
                .Include(e => e.TrainerAvailabilities)
                .ToListAsync();

            return View(approvedEvents);
        }

       

        public async Task<IActionResult> CreateTask(int eventId)
        {
            var @event = await _context.Events.FindAsync(eventId);
            if (@event == null)
            {
                return NotFound();
            }

            var viewModel = new CreateTaskViewModel
            {
                EventId = eventId,
                EventTitle = @event.Title
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask(CreateTaskViewModel model)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var @event = await _context.Events
                .Include(e => e.TrainerAvailabilities)
                .FirstOrDefaultAsync(e => e.Id == model.EventId && e.TrainerId == currentUser.Id);

            if (@event == null || !@event.TrainerAvailabilities.Any(ta => ta.IsBooked))
            {
                return Forbid();
            }

            var task = new Taskk
            {
                Title = model.Title,
                Description = model.Description,
                EventId = model.EventId,
                StartTime = model.StartTime,
                EndTime = model.EndTime,
                TotalMarks = model.Questions.Sum(q => q.Marks),
                Questions = model.Questions.Select(q => new Question
                {
                    QuestionText = q.QuestionText,
                    Type = q.Type,
                    Marks = q.Marks,
                    Options = q.Options.Select(o => new QuestionOption
                    {
                        OptionText = o.OptionText,
                        IsCorrect = o.IsCorrect
                    }).ToList()
                }).ToList()
            };

            _context.Tasks.Add(task);
            await _context.SaveChangesAsync();

            // Redirect to TaskDetails action with the newly created task's Id
            return RedirectToAction(nameof(TaskDetails), new { id = task.Id });
        }




        public async Task<IActionResult> TaskDetails(int id)
        {
            var task = await _context.Tasks
                .Include(t => t.Questions)
                .ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
            {
                return NotFound();
            }

            var viewModel = new TaskDetailsViewModel
            {
                TaskId = task.Id,
                Title = task.Title,
                Description = task.Description,
                StartTime = task.StartTime,
                EndTime = task.EndTime,
                Questions = task.Questions.Select(q => new QuestionViewModel
                {
                    QuestionId = q.Id,
                    QuestionText = q.QuestionText,
                    Type = q.Type,
                    Marks = q.Marks,
                    Options = q.Options.Select(o => new QuestionOptionViewModel
                    {
                        Id = o.Id,
                        OptionText = o.OptionText,
                        IsCorrect = o.IsCorrect
                    }).ToList()
                }).ToList()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> TasksWithSubmissions()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var tasksWithSubmissions = await _context.Tasks
                .Where(t => t.Event.TrainerId == currentUser.Id)
                .Select(t => new TaskWithSubmissionsViewModel
                {
                    TaskId = t.Id,
                    TaskTitle = t.Title,
                    EventTitle = t.Event.Title,
                    TotalSubmissions = t.TaskSubmissions.Count(),
                    UnmarkedSubmissions = t.TaskSubmissions.Count(ts => !ts.IsMarked)
                })
                .ToListAsync();

            return View(tasksWithSubmissions);
        }

        public async Task<IActionResult> ReviewSubmissions(int taskId)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var task = await _context.Tasks
                .Include(t => t.Event)
                .FirstOrDefaultAsync(t => t.Id == taskId && t.Event.TrainerId == currentUser.Id);

            if (task == null)
            {
                return NotFound();
            }

            var submissions = await _context.TaskSubmissions
                .Where(ts => ts.TaskId == taskId)
                .Include(ts => ts.User)
                .ToListAsync();

            var viewModel = new ReviewSubmissionsViewModel
            {
                TaskId = taskId,
                TaskTitle = task.Title,
                Submissions = submissions.Select(s => new SubmissionViewModel
                {
                    SubmissionId = s.Id,
                    UserName = s.User.UserName,
                    SubmissionTime = s.SubmissionTime,
                    IsMarked = s.IsMarked,
                    Score = s.Score
                }).ToList()
            };

            return View(viewModel);
        }



        public async Task<IActionResult> MarkSubmission(int submissionId)
        {
            var submission = await _context.TaskSubmissions
                .Include(ts => ts.Task)
                .Include(ts => ts.Answers)
                    .ThenInclude(a => a.Question)
                        .ThenInclude(q => q.Options)
                .Include(ts => ts.User)
                .FirstOrDefaultAsync(ts => ts.Id == submissionId);

            if (submission == null)
            {
                return NotFound();
            }

            var viewModel = new MarkSubmissionViewModel
            {
                SubmissionId = submission.Id,
                TaskTitle = submission.Task.Title,
                UserName = submission.User.UserName,
                Answers = submission.Answers.Select(a => new AnswerViewModel
                {
                    QuestionText = a.Question.QuestionText,
                    QuestionType = a.Question.Type,
                    SelectedOptionText = a.SelectedOption?.OptionText,
                    TrueFalseAnswer = a.TrueFalseAnswer,
                    CorrectAnswer = a.Question.Options.FirstOrDefault(o => o.IsCorrect)?.OptionText
                        ?? a.Question.Options.FirstOrDefault(o => o.IsCorrect)?.IsCorrect.ToString(),
                    Marks = a.Question.Marks
                }).ToList(),



                        CorrectAnswers = submission.Answers.Select(a => new CorrectAnswerViewModel
                        {
                            QuestionText = a.Question.QuestionText,
                            CorrectAnswer = a.Question.Options.FirstOrDefault(opt => opt.IsCorrect)?.OptionText
                        }).ToList()
            };

            return View(viewModel);
        }

        
        //        Status = submission.Status,
        //        Answers = submission.Answers.Select(a => new AnswerViewModel
        //        {
        //            QuestionText = a.Question.QuestionText,
        //            SelectedOptionText = a.SelectedOption?.OptionText,
        //            TrueFalseAnswer = a.TrueFalseAnswer,
        //            CorrectAnswer = a.Question.Options.FirstOrDefault(opt => opt.IsCorrect)?.OptionText,
        //            Marks = a.Question.Marks,
        //            QuestionId = a.QuestionId
        //        }).ToList(),

        //        // Populate the correct answers
        //        CorrectAnswers = submission.Answers.Select(a => new CorrectAnswerViewModel
        //        {
        //            QuestionText = a.Question.QuestionText,
        //            CorrectAnswer = a.Question.Options.FirstOrDefault(opt => opt.IsCorrect)?.OptionText
        //        }).ToList()
        //    };

        //    return View(viewModel);
        //}





        [HttpPost]
        public async Task<IActionResult> MarkSubmission(MarkSubmissionViewModel model)
        {
            var submission = await _context.TaskSubmissions
                .Include(ts => ts.Task)
                .Include(ts => ts.User)
                .FirstOrDefaultAsync(ts => ts.Id == model.SubmissionId);

            if (submission == null)
            {
                return NotFound();
            }

            submission.Score = model.TotalScore;
            submission.FeedbackFromTrainer = model.Feedback;
            submission.IsMarked = true;

            submission.Status = submission.Score >= (submission.Task.TotalMarks / 2) ? SubmissionStatus.Passed : SubmissionStatus.Failed;


            _context.TaskSubmissions.Update(submission);
            await _context.SaveChangesAsync();

            // Send email to user about their marked submission
            await _emailSender.SendEmailAsync(
                submission.User.Email,
                "Your task submission has been marked",
                $"Your submission for the task '{submission.Task.Title}' has been marked. Your score is {submission.Score}. Status: {submission.Status}. Feedback: {submission.FeedbackFromTrainer}"
            );

            return RedirectToAction(nameof(ReviewSubmissions), new { taskId = submission.TaskId });
        }

        //        public async Task<IActionResult> PassedEmployees()
        //        {
        //            var events = await _context.Events
        //                .Include(e => e.Tasks)
        //                    .ThenInclude(t => t.TaskSubmissions)
        //                        .ThenInclude(ts => ts.User)
        //                .ToListAsync();

        //            var viewModel = new PassedEmployeesViewModel
        //            {
        //                Events = events.Select(e => new EventViewModel
        //                {
        //                    Id = e.Id,
        //                    Title = e.Title,
        //                    PassedEmployees = e.Tasks
        //                        .SelectMany(t => t.TaskSubmissions)
        //                        .Where(ts => ts.Status == SubmissionStatus.Passed)
        //                        .Select(ts => ts.User)
        //                        .Distinct()
        //                        .ToList()
        //                }).ToList()
        //            };

        //            return View(viewModel);
        //        }

        //        public async Task<IActionResult> GenerateCertificates(int eventId)
        //        {
        //            var @event = await _context.Events
        //                .Include(e => e.Tasks)
        //                .ThenInclude(t => t.TaskSubmissions)
        //                .ThenInclude(ts => ts.User)
        //                .FirstOrDefaultAsync(e => e.Id == eventId);

        //            if (@event == null)
        //            {
        //                return NotFound();
        //            }

        //            var passedAttendees = @event.Tasks
        //                .SelectMany(t => t.TaskSubmissions)
        //                .Where(ts => ts.Status == SubmissionStatus.Passed)
        //                .Select(ts => ts.User)
        //                .Distinct()
        //                .ToList();

        //            // Define the directory where certificates will be stored
        //            string certificatesDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "certificates");

        //            // Check if the directory exists, if not, create it
        //            if (!Directory.Exists(certificatesDirectory))
        //            {
        //                Directory.CreateDirectory(certificatesDirectory);
        //            }

        //            foreach (var attendee in passedAttendees)
        //            {
        //                var certificate = new Certificate
        //                {
        //                    UserId = attendee.Id,
        //                    EventId = @event.Id,
        //                    IssueDate = DateTime.Now,
        //                    CertificateNumber = Guid.NewGuid().ToString(),
        //                    AwardTitle = $"Certificate of Completion - {@event.Title}"
        //                };
        //                _context.Certificates.Add(certificate);

        //                // Pass the directory to your certificate generator
        //                var certificatePath = await _certificateGenerator.GenerateCertificatePdf(certificate);

        //                string emailBody = $@"Congratulations on successfully completing the course '{@event.Title}'. 
        //Please find your certificate attached.
        //You can view and download your certificate at: {certificatePath}";

        //                await _emailSender.SendEmailAsync(
        //                    attendee.Email,
        //                    "Congratulations on completing the course!",
        //                    emailBody
        //                );
        //            }

        //            await _context.SaveChangesAsync();
        //            return RedirectToAction(nameof(PassedEmployees));
        //        }
        public async Task<IActionResult> PassedEmployees()
        {
            var events = await _context.Events
                .Include(e => e.Tasks)
                .ThenInclude(t => t.TaskSubmissions)
                .ThenInclude(ts => ts.User)
                .ToListAsync();

            var viewModel = new PassedEmployeesViewModel
            {
                Events = events.Select(e => new EventViewModel
                {
                    Id = e.Id,
                    Title = e.Title,
                    PassedEmployees = e.Tasks
                        .SelectMany(t => t.TaskSubmissions)
                        .Where(ts => ts.Status == SubmissionStatus.Passed)
                        .Select(ts => ts.User)
                        .Distinct()
                        .ToList()
                }).ToList()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> GenerateCertificates(int eventId)
        {
            var @event = await _context.Events
                .Include(e => e.Tasks)
                .ThenInclude(t => t.TaskSubmissions)
                .ThenInclude(ts => ts.User)
                .FirstOrDefaultAsync(e => e.Id == eventId);

            if (@event == null)
            {
                return NotFound();
            }

            var passedAttendees = @event.Tasks
                .SelectMany(t => t.TaskSubmissions)
                .Where(ts => ts.Status == SubmissionStatus.Passed)
                .Select(ts => ts.User)
                .Distinct()
                .ToList();

            foreach (var attendee in passedAttendees)
            {
                var applicationEmployee = await _context.ApplicationEmployees
                    .FirstOrDefaultAsync(ae => ae.IdentityUserId == attendee.Id);

                if (applicationEmployee == null)
                {
                    continue;
                }

                var certificate = new Certificate
                {
                    UserId = attendee.Id,
                    EventId = @event.Id,
                    IssueDate = DateTime.Now,
                    CertificateNumber = Guid.NewGuid().ToString(),
                    AwardTitle = $"Certificate of Completion - {@event.Title}"
                };

                _context.Certificates.Add(certificate);
                await _context.SaveChangesAsync();

                var certificatePath = await _certificateGenerator.GenerateCertificatePdf(certificate, applicationEmployee);

                string emailBody = $@"Congratulations on successfully completing the course '{@event.Title}'. 
                Please find your certificate attached. You can view and download your certificate at: {certificatePath}";

                await _emailSender.SendEmailAsync(
                    attendee.Email,
                    "Congratulations on completing the course!",
                    emailBody
                );

                applicationEmployee.Certificates ??= new List<Certificate>();
                applicationEmployee.Certificates.Add(certificate);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(PassedEmployees));
        }
    }

}
