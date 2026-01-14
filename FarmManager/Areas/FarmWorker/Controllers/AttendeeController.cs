using FarmManager.Data;
using FarmManager.Models;
using FarmManager.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Drawing.Imaging;
using System.Drawing;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using FarmManager.ViewModels;

namespace FarmManager.Areas.FarmWorker.Controllers
{
    [Area("FarmWorker")]

    public class AttendeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly IEmailSender _emailSender;

        public AttendeeController(ApplicationDbContext context, UserManager<IdentityUser> userManager, IWebHostEnvironment webHostEnvironment, IEmailSender emailSender)
        {
            _context = context;
            _userManager = userManager;
            _webHostEnvironment = webHostEnvironment;
            _emailSender = emailSender;
        }

      
        public async Task<IActionResult> Apply()
        {
            var identityUser = await _userManager.GetUserAsync(User);
            var applicationEmployee = await _context.ApplicationEmployees
                .FirstOrDefaultAsync(e => e.IdentityUserId == identityUser.Id);

            if (applicationEmployee == null)
            {
                applicationEmployee = new ApplicationEmployee
                {
                    IdentityUserId = identityUser.Id,
                    DateOfBirth = DateTime.Now.AddYears(-18) // Default value
                };
            }

            return View(applicationEmployee);
        }



        [HttpPost]
        public async Task<IActionResult> Apply(ApplicationEmployee model, IFormFile cv, IFormFile document)
        {
            //if (ModelState.IsValid)
            //{
                var identityUser = await _userManager.GetUserAsync(User);
                var currentUser = await _context.ApplicationEmployees
                    .FirstOrDefaultAsync(e => e.IdentityUserId == identityUser.Id);

                if (currentUser == null)
                {
                    currentUser = new ApplicationEmployee
                    {
                        IdentityUserId = identityUser.Id,
                    };
                    _context.ApplicationEmployees.Add(currentUser);
                }

                // Update properties
                currentUser.Name = model.Name;
                currentUser.LastName = model.LastName;
                currentUser.Address = model.Address;
                currentUser.City = model.City;
                currentUser.State = model.State;
                currentUser.PostalCode = model.PostalCode;
                currentUser.HasDisability = model.HasDisability;
            currentUser.DateOfBirth = model.DateOfBirth;
            currentUser.ApplicationStatus = ApplicationStatu.Pending;

                if (cv != null)
                {
                    currentUser.CVFilePath = await UploadFile(cv, "CVs");
                }
                if (document != null)
                {
                    currentUser.DocumentFilePath = await UploadFile(document, "Documents");
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(ApplicationStatus));
            //}

            //return View(model);
        }
        private async Task<string> UploadFile(IFormFile file, string folderName)
        {
            var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, folderName);

            // Ensure the directory exists
            if (!Directory.Exists(uploadsFolder))
            {
                Directory.CreateDirectory(uploadsFolder);
            }

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + file.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(fileStream);
            }

            return uniqueFileName;
        }
       

        public async Task<IActionResult> ApplicationStatus()
        {
            var identityUser = await _userManager.GetUserAsync(User);
            var applicationEmployee = await _context.ApplicationEmployees
                .FirstOrDefaultAsync(e => e.IdentityUserId == identityUser.Id);

            if (applicationEmployee == null)
            {
                applicationEmployee = new ApplicationEmployee
                {
                    IdentityUserId = identityUser.Id,
                    // Initialize with default values if needed
                };
            }

            return View(applicationEmployee);
        }

        public async Task<IActionResult> Events()
        {
            var identityUser = await _userManager.GetUserAsync(User); // Get the logged-in user

            var currentUser = await _context.ApplicationEmployees
         .FirstOrDefaultAsync(e => e.IdentityUserId == identityUser.Id);

            if (currentUser.ApplicationStatus != ApplicationStatu.Approved)
            {
                return RedirectToAction(nameof(ApplicationStatus));
            }

            var events = await _context.Events
                .Where(e => e.StartDateTime > DateTime.Now)
                .Include(e => e.Trainer)
                .ToListAsync();
            return View(events);
        }

        public async Task<IActionResult> BuyTicket(int eventId)
        {
            var @event = await _context.Events.FindAsync(eventId);
            if (@event == null)
            {
                return NotFound();
            }

            var viewModel = new ViewModels.BuyTicketViewModel
            {
                Event = @event,
                TicketPrice = @event.TicketPrice
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> BuyTicket(ViewModels.BuyTicketViewModel model)
        {
            //if (ModelState.IsValid)
            //{
                var currentUser = await _userManager.GetUserAsync(User);
                var @event = await _context.Events.FindAsync(model.Event.Id);

                // Simulate payment process (replace with actual payment gateway integration)
                bool paymentSuccessful = SimulatePayment(model.CardNumber, model.ExpiryDate, model.CVV, @event.TicketPrice);

                if (paymentSuccessful)
                {
                    var ticket = new Ticket
                    {
                        UserId = currentUser.Id,
                        EventId = @event.Id,
                        PurchaseDate = DateTime.Now,
                        IsScanned = false
                    };

                    _context.Tickets.Add(ticket);
                    await _context.SaveChangesAsync();

                    // Generate QR Code
                    string qrCodeData = $"TicketId:{ticket.Id},EventId:{@event.Id},UserId:{currentUser.Id}";
                    string qrCodePath = GenerateQRCode(qrCodeData);
                    ticket.QRCodePath = qrCodePath;
                    _context.Tickets.Update(ticket);
                    await _context.SaveChangesAsync();

                    // Send email with QR code
                    await SendTicketEmail(currentUser.Email, @event, qrCodePath);

                    return RedirectToAction(nameof(MyTickets));
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Payment failed. Please try again.");
                }
            //}

            return View(model);
        }

        private bool SimulatePayment(string cardNumber, string expiryDate, string cvv, decimal amount)
        {
            // In a real-world scenario, this would integrate with a payment gateway
            // For this simulation, we'll just return true
            return true;
        }

        private string GenerateQRCode(string data)
        {
            return QRCodeGenerator.GenerateQRCode(data, _webHostEnvironment.WebRootPath);
        }

        private async System.Threading.Tasks.Task SendTicketEmail(string email, Event @event, string qrCodePath)
        {
            string subject = $"Your Ticket for {@event.Title}";
            string qrCodeUrl = $"{Request.Scheme}://{Request.Host}/qrcodes/{qrCodePath}";
            string body = $@"
                <h1>Your Ticket</h1>
                <p>Event: {@event.Title}</p>
                <p>Date: {@event.StartDateTime}</p>
                <p>Location: {@event.Location}</p>
                <img src='{qrCodeUrl}' alt='Ticket QR Code' />
                <p>Please present this QR code at the event entrance.</p>";

            await _emailSender.SendEmailAsync(email, subject, body);
        }

        public async Task<IActionResult> MyTickets()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            var tickets = await _context.Tickets
                .Where(t => t.UserId == currentUser.Id)
                .Include(t => t.Event)
                .ToListAsync();
            return View(tickets);
        }


        public async Task<IActionResult> MyTasks()
        {
            var user = await _userManager.GetUserAsync(User);
            var tickets = await _context.Tickets
                .Where(t => t.UserId == user.Id)
                .Include(t => t.Event)
                .ThenInclude(e => e.Tasks)
                .ToListAsync();

            var tasks = tickets.SelectMany(t => t.Event.Tasks).ToList();
            return View(tasks);
        }

        public async Task<IActionResult> TaskDetails(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var task = await _context.Tasks
                .Include(t => t.Questions)
                .ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (task == null)
            {
                return NotFound();
            }

            // Check if the user has bought a ticket for this task's event
            var hasTicket = await _context.Tickets
                .AnyAsync(t => t.UserId == user.Id && t.EventId == task.EventId);

            if (!hasTicket)
            {
                return Forbid();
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
                    Options = q.Options.Select(o => new QuestionOptionViewModel
                    {
                        Id = o.Id,
                        OptionText = o.OptionText
                    }).ToList()
                }).ToList()
            };

            return View(viewModel);
        }


   

        [HttpPost]
        public async Task<IActionResult> SubmitTask(TaskSubmissionViewModel model)
        {
            //if (!ModelState.IsValid)
            //{
            //    return View(model);
            //}

            var user = await _userManager.GetUserAsync(User);
            var task = await _context.Tasks
                .Include(t => t.Questions)
                .ThenInclude(q => q.Options)
                .FirstOrDefaultAsync(t => t.Id == model.TaskId);

            if (task == null)
            {
                return NotFound();
            }

            // Check if the user has bought a ticket for this task's event
            var hasTicket = await _context.Tickets
                .AnyAsync(t => t.UserId == user.Id && t.EventId == task.EventId);

            if (!hasTicket)
            {
                return Forbid();
            }

            var submission = new TaskSubmission
            {
                TaskId = model.TaskId,
                UserId = user.Id,
                SubmissionTime = DateTime.Now,
                Answers = new List<Answer>()
            };

            int score = 0;
            foreach (var answer in model.Answers)
            {
                var question = task.Questions.FirstOrDefault(q => q.Id == answer.QuestionId);
                if (question == null)
                {
                    continue;
                }

                var newAnswer = new Answer
                {
                    QuestionId = answer.QuestionId
                };

                if (question.Type == QuestionType.MultipleChoice)
                {
                    newAnswer.SelectedOptionId = answer.SelectedOptionId;
                    if (question.Options.FirstOrDefault(o => o.Id == answer.SelectedOptionId)?.IsCorrect == true)
                    {
                        score += question.Marks;
                    }
                }
                else if (question.Type == QuestionType.TrueFalse)
                {
                    newAnswer.TrueFalseAnswer = answer.TrueFalseAnswer;
                    if (answer.TrueFalseAnswer == (question.Options.FirstOrDefault(o => o.IsCorrect)?.OptionText == "True"))
                    {
                        score += question.Marks;
                    }
                }

                submission.Answers.Add(newAnswer);
            }

            submission.Score = score;
            _context.TaskSubmissions.Add(submission);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(SubmissionConfirmation), new { submissionId = submission.Id });
        }

        public async Task<IActionResult> SubmissionConfirmation(int submissionId)
        {
            var submission = await _context.TaskSubmissions
                .Include(ts => ts.Task)
                .FirstOrDefaultAsync(ts => ts.Id == submissionId);

            if (submission == null)
            {
                return NotFound();
            }

            return View(submission);
        }


        public async Task<IActionResult> MyResults()
        {
            var user = await _userManager.GetUserAsync(User);
            var submissions = await _context.TaskSubmissions
                .Where(ts => ts.UserId == user.Id && ts.IsMarked)
                .Include(ts => ts.Task)
                .ToListAsync();

            return View(submissions);
        }

      

        public async Task<IActionResult> RateEvent(int eventId)
        {
            var @event = await _context.Events.FindAsync(eventId);
            if (@event == null)
            {
                return NotFound();
            }

            var viewModel = new ViewModels.RateEventViewModel
            {
                EventId = eventId,
                EventTitle = @event.Title
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> RateEvent(ViewModels.RateEventViewModel model)
        {
            if (ModelState.IsValid)
            {
                var currentUser = await _userManager.GetUserAsync(User);
                var eventRating = new EventRating
                {
                    EventId = model.EventId,
                    UserId = currentUser.Id,
                    Rating = model.Rating,
                    Feedback = model.Feedback
                };

                _context.EventRatings.Add(eventRating);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(MyTickets));
            }

            return View(model);
        }

        public async Task<IActionResult> ViewEmploymentOffer()
        {
            var user = await _userManager.GetUserAsync(User);

            // Retrieve all offers where IsOfferAccepted is false
            var offers = await _context.EmploymentOffers
                .Where(eo => eo.UserId == user.Id && !eo.IsOfferAccepted)
                .ToListAsync();

            if (offers == null || !offers.Any())
            {
                return NotFound();
            }

            return View(offers); // Return the list of offers to the view
        }

        [HttpPost]
        public async Task<IActionResult> AcceptOffer(int offerId)
        {
            var offer = await _context.EmploymentOffers.FindAsync(offerId);
            if (offer == null)
            {
                return NotFound();
            }

            offer.IsOfferAccepted = true;
            _context.Update(offer);
            await _context.SaveChangesAsync();

            // Redirect to the ViewContract action with the offerId
            return RedirectToAction(nameof(ViewContract), new { offerId });
        }

        //public async Task<IActionResult> ViewContract()
        //{
        //    var user = await _userManager.GetUserAsync(User);
        //    var offer = await _context.EmploymentOffers
        //        .FirstOrDefaultAsync(eo => eo.UserId == user.Id && eo.IsOfferAccepted);

        //    if (offer == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(offer);
        //}

        public async Task<IActionResult> ViewContract(int offerId)
        {
            var user = await _userManager.GetUserAsync(User);
            var offer = await _context.EmploymentOffers
                .FirstOrDefaultAsync(eo => eo.Id == offerId)
                ;

            if (offer == null)
            {
                return NotFound();
            }

            return View(offer);
        }


        //public async Task<IActionResult> ViewContract()
        //{
        //    var user = await _userManager.GetUserAsync(User);
        //    var offer = await _context.EmploymentOffers
        //        .FirstOrDefaultAsync(eo => eo.UserId == user.Id && eo.IsOfferAccepted && eo.IsAdminSigned);

        //    if (offer == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(offer);
        //}

        //[HttpGet]
        //public async Task<IActionResult> DownloadContract(int offerId)
        //{
        //    var offer = await _context.EmploymentOffers.FindAsync(offerId);
        //    if (offer == null)
        //    {
        //        return NotFound();
        //    }

        //    var path = Path.Combine(_webHostEnvironment.WebRootPath, offer.ContractPath.TrimStart('/'));
        //    var memory = new MemoryStream();
        //    using (var stream = new FileStream(path, FileMode.Open))
        //    {
        //        await stream.CopyToAsync(memory);
        //    }
        //    memory.Position = 0;
        //    return File(memory, "application/pdf", Path.GetFileName(path));
        //}

        //[HttpGet]
        //public async Task<IActionResult> DownloadOfferLetter(int offerId)
        //{
        //    var offer = await _context.EmploymentOffers.FindAsync(offerId);
        //    if (offer == null)
        //    {
        //        return NotFound();
        //    }

        //    var path = Path.Combine(_webHostEnvironment.WebRootPath, offer.OfferLetterPath.TrimStart('/'));
        //    var memory = new MemoryStream();
        //    using (var stream = new FileStream(path, FileMode.Open))
        //    {
        //        await stream.CopyToAsync(memory);
        //    }
        //    memory.Position = 0;
        //    return File(memory, "application/pdf", Path.GetFileName(path));
        //}
        [HttpGet]
        public async Task<IActionResult> DownloadContract(int offerId)
        {
            var offer = await _context.EmploymentOffers.FindAsync(offerId);
            if (offer == null)
            {
                return NotFound();
            }

            var filePath = offer.ContractPath;
            if (!System.IO.File.Exists(filePath))
            {
                return NotFound();
            }

            var memory = new MemoryStream();
            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;

            return File(memory, "application/pdf", Path.GetFileName(filePath));
        }
        //public async Task<IActionResult> DownloadContract(int offerId)
        //{
        //    var offer = await _context.EmploymentOffers.FindAsync(offerId);
        //    if (offer == null)
        //    {
        //        return NotFound();
        //    }

        //    var path = Path.Combine(_webHostEnvironment.WebRootPath, offer.ContractPath.TrimStart('/'));
        //    var memory = new MemoryStream();
        //    using (var stream = new FileStream(path, FileMode.Open))
        //    {
        //        await stream.CopyToAsync(memory);
        //    }
        //    memory.Position = 0;
        //    return File(memory, "application/pdf", Path.GetFileName(path));
        //}

        [HttpGet]
        public async Task<IActionResult> DownloadOfferLetter(int offerId)
        {
            var offer = await _context.EmploymentOffers.FindAsync(offerId);
            if (offer == null)
            {
                return NotFound();
            }

            var path = Path.Combine(_webHostEnvironment.WebRootPath, offer.OfferLetterPath.TrimStart('/'));
            var memory = new MemoryStream();
            using (var stream = new FileStream(path, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;
            return File(memory, "application/pdf", Path.GetFileName(path));
        }
        //[HttpPost]
        //public async Task<IActionResult> SignContract(int offerId, string signature)
        //{
        //    var user = await _userManager.GetUserAsync(User);
        //    var offer = await _context.EmploymentOffers
        //        .FirstOrDefaultAsync(eo => eo.Id == offerId && eo.UserId == user.Id);

        //    if (offer == null)
        //    {
        //        return NotFound();
        //    }

        //    if (string.IsNullOrWhiteSpace(signature))
        //    {
        //        ModelState.AddModelError("", "Please provide your signature.");
        //        return View(nameof(ViewContract), offer);
        //    }

        //    offer.IsContractSigned = true;
        //    offer.ContractSignedDate = DateTime.Now;
        //    offer.EmployeeSignature = signature;

        //    _context.Update(offer);
        //    await _context.SaveChangesAsync();

        //    // Update user role
        //    await _userManager.RemoveFromRoleAsync(user, SD.Role_PotentialEmployee);
        //    await _userManager.AddToRoleAsync(user, SD.Role_FarmWorker);

        //    return RedirectToAction(nameof(ViewEmploymentOffer));
        //}

        [HttpPost]
        public async Task<IActionResult> SignContract(int offerId, string signature)
        {
            var user = await _userManager.GetUserAsync(User);
            var offer = await _context.EmploymentOffers
                .FirstOrDefaultAsync(eo => eo.Id == offerId && eo.UserId == user.Id);

            if (offer == null)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(signature))
            {
                ModelState.AddModelError("", "Please provide your signature.");
                return View(nameof(ViewContract), offer);
            }

            offer.IsContractSigned = true;
            offer.EmployeeSignature = signature;
            offer.EmployeeSignedDate = DateTime.Now;

            _context.Update(offer);
            await _context.SaveChangesAsync();

            // Update user role
            await _userManager.RemoveFromRoleAsync(user, SD.Role_PotentialEmployee);
            await _userManager.AddToRoleAsync(user, SD.Role_FarmWorker);

            return RedirectToAction(nameof(ViewEmploymentOffer));
        }

        [HttpPost]
        public async Task<IActionResult> UploadSignedContract(IFormFile signedContract)
        {
            if (signedContract == null || signedContract.Length == 0)
            {
                ModelState.AddModelError("", "Please upload a signed contract.");
                return View(nameof(ViewContract));
            }

            var user = await _userManager.GetUserAsync(User);
            var employee = await _context.ApplicationEmployees
                .FirstOrDefaultAsync(ae => ae.IdentityUserId == user.Id);

            if (employee == null)
            {
                return NotFound();
            }

            var fileName = $"signed_contract_{user.Id}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "SignedContracts", fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await signedContract.CopyToAsync(stream);
            }

            employee.SignedContractPath = $"/SignedContracts/{fileName}";
            _context.Update(employee);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(ViewEmploymentOffer));
        }

        public async Task<IActionResult> ViewCertificates()
        {
            var user = await _userManager.GetUserAsync(User);
            var applicationEmployee = await _context.ApplicationEmployees
                .Include(ae => ae.Certificates)
                .FirstOrDefaultAsync(ae => ae.IdentityUserId == user.Id);

            if (applicationEmployee == null)
            {
                return NotFound();
            }

            return View(applicationEmployee.Certificates);
        }

        public async Task<IActionResult> DownloadCertificate(int certificateId)
        {
            var certificate = await _context.Certificates.FindAsync(certificateId);

            if (certificate == null)
            {
                return NotFound();
            }

            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "certificates", $"certificate_{certificate.Id}.pdf");

            var memory = new MemoryStream();
            using (var stream = new FileStream(path, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;

            return File(memory, "application/pdf", $"Certificate_{certificate.Id}.pdf");
        }
    }

   
}
