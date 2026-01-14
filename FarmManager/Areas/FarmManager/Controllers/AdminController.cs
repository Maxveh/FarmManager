using FarmManager.Data;
using FarmManager.Models;
using FarmManager.ViewModels;
using System.IO;
using FarmManager.Utility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FarmManager.Services;
using Microsoft.AspNetCore.StaticFiles;

namespace FarmManager.Areas.FarmManager.Controllers
{
    [Area("FarmManager")]


   

    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly IEmailSender _emailSender;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly ContractService _contractService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(ILogger<AdminController> logger, UserManager<IdentityUser> userManager, ApplicationDbContext context, IEmailSender emailSender, IWebHostEnvironment webHostEnvironment, ContractService contractService)
        {
            _userManager = userManager;
            _context = context;
            _emailSender = emailSender;
            _webHostEnvironment = webHostEnvironment;
            _contractService = contractService;
            _logger = logger;

           


        }

        public async Task<IActionResult> Dashboard()
        {
            var totalUsers = await _userManager.Users.CountAsync();
            var totalEvents = await _context.Events.CountAsync();
            var totalTicketsSold = await _context.Tickets.CountAsync();
            var totalRevenue = await _context.Tickets.SumAsync(t => t.Event.TicketPrice);

            var viewModel = new ViewModels.DashboardViewModel
            {
                TotalUsers = totalUsers,
                TotalEvents = totalEvents,
                TotalTicketsSold = totalTicketsSold,
                TotalRevenue = totalRevenue
            };

            return View(viewModel);
        }

        public async Task<IActionResult> ManageApplications()
        {
            var applications = await _context.ApplicationEmployees
                .Where(a => a.ApplicationStatus == ApplicationStatu.Pending)
                .Include(a => a.IdentityUser)
                .OrderByDescending(a => a.Id)
                .ToListAsync();

            // Calculate statistics
            ViewBag.PendingCount = applications.Count;
            ViewBag.ProcessedToday = await _context.ApplicationEmployees
                .Where(a => a.ApplicationStatus != ApplicationStatu.Pending)
                .CountAsync();
            ViewBag.TotalApplications = await _context.ApplicationEmployees.CountAsync();

            return View(applications);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveApplication(int applicationId)
        {
            var application = await _context.ApplicationEmployees
                .Include(a => a.IdentityUser)
                .FirstOrDefaultAsync(a => a.Id == applicationId);

            if (application != null)
            {
                application.ApplicationStatus = ApplicationStatu.Approved;
                await _context.SaveChangesAsync();

                // Send detailed approval email
                var emailBody = $@"
                Dear {application.Name} {application.LastName},

                We are pleased to inform you that your application for the Poultry Farming Training Program has been approved!

                Next Steps:
                1. Log in to your account to view available training events
                2. Select your preferred training dates
                3. Complete any required pre-training documentation

                If you have any questions, please don't hesitate to contact us.

                Best regards,
                The Farm Manager Team";

                await _emailSender.SendEmailAsync(
                    application.IdentityUser.Email,
                    "Application Approved - Next Steps",
                    emailBody);

                TempData["SuccessMessage"] = "Application successfully approved and notification email sent.";
            }

            return RedirectToAction(nameof(ManageApplications));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeclineApplication(int applicationId)
        {
            var application = await _context.ApplicationEmployees
                .Include(a => a.IdentityUser)
                .FirstOrDefaultAsync(a => a.Id == applicationId);

            if (application != null)
            {
                application.ApplicationStatus = ApplicationStatu.Declined;
                await _context.SaveChangesAsync();

                // Send detailed decline email
                var emailBody = $@"
                Dear {application.Name} {application.LastName},

                We regret to inform you that your application for the Poultry Farming Training Program has not been successful at this time.

                You may apply again for future training opportunities after 3 months. We encourage you to:
                - Review our eligibility criteria
                - Gather any additional relevant experience
                - Ensure all documentation is complete

                If you have any questions about your application, please contact our support team.

                Best regards,
                The Farm Manager Team";

                await _emailSender.SendEmailAsync(
                    application.IdentityUser.Email,
                    "Application Status Update",
                    emailBody);

                TempData["SuccessMessage"] = "Application declined and notification email sent.";
            }

            return RedirectToAction(nameof(ManageApplications));
        }

        public async Task<IActionResult> DownloadDocument(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName))
            {
                return BadRequest("File name and folder name cannot be empty.");
            }

            try
            {
                // Sanitize the folder name
                folderName = folderName.Trim();
                if (folderName != "CVs" && folderName != "Documents")
                {
                    return BadRequest("Invalid folder name.");
                }

                // Sanitize filename to prevent path traversal
                fileName = Path.GetFileName(fileName);

                // Move storage location outside wwwroot
                var uploadsFolder = Path.Combine(Directory.GetParent(_webHostEnvironment.WebRootPath).FullName, "SecureUploads", folderName);
                var fullPath = Path.Combine(uploadsFolder, fileName);

                // Add authorization check
                var application = await _context.ApplicationEmployees
                    .FirstOrDefaultAsync(a => a.CVFilePath == fileName || a.DocumentFilePath == fileName);

                if (application == null)
                {
                    return NotFound();
                }

                // Verify user has permission
                if (!User.IsInRole(SD.Role_FarmManager))
                {
                    return Forbid();
                }

                // Verify file exists
                if (!System.IO.File.Exists(fullPath))
                {
                    return NotFound($"File not found: {fileName}");
                }

                var provider = new FileExtensionContentTypeProvider();
                if (!provider.TryGetContentType(fileName, out string contentType))
                {
                    contentType = "application/octet-stream";
                }

                // Stream file securely
                var memory = new MemoryStream();
                using (var stream = new FileStream(fullPath, FileMode.Open))
                {
                    await stream.CopyToAsync(memory);
                }
                memory.Position = 0;

                // Return file with original filename
                var originalFileName = fileName.Substring(fileName.IndexOf('_') + 1);
                return File(memory, contentType, originalFileName);
            }
            catch (Exception ex)
            {
                // Add proper logging here
                return StatusCode(500, "An error occurred while downloading the file.");
            }
        }

        private string GetMimeType(string fileName)
        {
            var provider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
            if (!provider.TryGetContentType(fileName, out string contentType))
            {
                contentType = "application/octet-stream";
            }
            return contentType;
        }


        public async Task<IActionResult> CreateEvent()
        {
            var trainers = await _userManager.GetUsersInRoleAsync(SD.Role_Trainer);
            ViewBag.Trainers = trainers;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateEvent(Event model)
        {
            //if (ModelState.IsValid)
            //{
                _context.Events.Add(model);
                await _context.SaveChangesAsync();
            //}
            var trainers = await _userManager.GetUsersInRoleAsync(SD.Role_Trainer);
            ViewBag.Trainers = trainers;
            return RedirectToAction(nameof(Dashboard));

        }


        public async Task<IActionResult> BookTrainer()
        {
            var availableTrainers = await _context.TrainerAvailabilities
                .Where(ta => !ta.IsBooked)
                .Include(ta => ta.Trainer)
                .ToListAsync();

            var events = await _context.Events
                .Where(e => e.TrainerId != null)
                .ToListAsync();

            var viewModel = new BookTrainerViewModel
            {
                TrainerAvailabilities = availableTrainers,
                Events = events
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> BookTrainer(int availabilityId, int eventId)
        {
            var availability = await _context.TrainerAvailabilities.FindAsync(availabilityId);
            var @event = await _context.Events.FindAsync(eventId);

            if (availability == null || @event == null)
            {
                return NotFound();
            }

            @event.TrainerId = availability.TrainerId;
            availability.IsBooked = false;
            availability.BookedEventId = eventId;

            _context.Events.Update(@event);
            _context.TrainerAvailabilities.Update(availability);
            await _context.SaveChangesAsync();

            await _emailSender.SendEmailAsync(
                availability.Trainer.Email,
                "New Booking Request",
                $"You have a new booking request for the event '{@event.Title}' from {@event.StartDateTime} to {@event.EndDateTime}. Please log in to approve or decline this booking.");

            return RedirectToAction(nameof(Dashboard));
        }

        public async Task<IActionResult> VerifyTicket(string qrCode)
        {
            var ticket = await _context.Tickets
                .Include(t => t.Event)
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.QRCodePath == qrCode);

            if (ticket == null)
            {
                return View("InvalidTicket");
            }

            if (ticket.IsScanned)
            {
                return View("TicketAlreadyScanned");
            }

            ticket.IsScanned = true;
            _context.Tickets.Update(ticket);
            await _context.SaveChangesAsync();

            return View(ticket);
        }

        [HttpPost]
        public async Task<IActionResult> MarkTicketAsScanned(int ticketId)
        {
            var ticket = await _context.Tickets.FindAsync(ticketId);
            if (ticket == null)
            {
                return NotFound();
            }

            ticket.IsScanned = true;
            _context.Update(ticket);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(VerifyTicket), new { qrCode = ticket.QRCodePath });
        }

        public async Task<IActionResult> PassedAttendees()
        {
            var passedAttendees = await _context.TaskSubmissions
                .Where(ts => ts.Status == SubmissionStatus.Passed)
                .Include(ts => ts.User)
                .Include(ts => ts.Task)
                .ThenInclude(t => t.Event)
                .Select(ts => new PassedAttendeeViewModel
                {
                    UserId = ts.UserId,
                    UserName = ts.User.UserName,
                    EventTitle = ts.Task.Event.Title,
                    Score = ts.Score
                })
                .Distinct()
                .ToListAsync();
            return View(passedAttendees);
        }

        public async Task<IActionResult> SendEmploymentOffer(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return NotFound();
            }

            var employee = await _context.ApplicationEmployees
                .FirstOrDefaultAsync(ae => ae.IdentityUserId == userId);

            if (employee == null)
            {
                return NotFound();
            }

            var offerLetterPath = await _contractService.GenerateOfferLetter(employee);
            var contractPath = await _contractService.GenerateContract(employee);

            var offer = new EmploymentOffer
            {
                UserId = userId,
                OfferDate = DateTime.Now,
                OfferLetterPath = offerLetterPath,
                ContractPath = contractPath,
                StartDate = DateTime.Now.AddDays(14), // Default start date
                IsOfferAccepted = false,
                IsContractSigned = false
            };

            _context.EmploymentOffers.Add(offer);
            await _context.SaveChangesAsync();



            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            await _emailSender.SendEmailAsync(
                user.Email,
                "Employment Offer",
                $"Congratulations! We are pleased to offer you employment. Please find the offer letter and contract attached.\n\n" +
                $"Offer Letter: {baseUrl}{offer.OfferLetterPath}\n" +
                $"Contract: {baseUrl}{offer.ContractPath}"
            );

            return RedirectToAction(nameof(EditContract), new { offerId = offer.Id });

        }

        public async Task<IActionResult> ViewContracts()
        {
            var contracts = await _context.EmploymentOffers
                .Where(eo => eo.IsOfferAccepted)
                .Include(eo => eo.User)
                .ToListAsync();
            return View(contracts);
        }
        public async Task<IActionResult> ReviewSignedContract(int offerId)
        {
            var offer = await _context.EmploymentOffers
                .Include(eo => eo.User)
                .FirstOrDefaultAsync(eo => eo.Id == offerId);

            if (offer == null)
            {
                return NotFound();
            }

            var employee = await _context.ApplicationEmployees
                .FirstOrDefaultAsync(ae => ae.IdentityUserId == offer.UserId);

            if (employee == null)
            {
                return NotFound();
            }

            var viewModel = new ReviewSignedContractViewModel
            {
                OfferId = offer.Id,
                EmployeeName = $"{employee.Name} {employee.LastName}",
                SignedContractPath = employee.SignedContractPath,
                OfferDate = offer.OfferDate,
                EmployeeEmail = offer.User.Email,
                Position = "Farm Worker", // You might want to store this in the EmploymentOffer or ApplicationEmployee model
                Salary = 50000M, // You might want to store this in the EmploymentOffer model
                ContractSignedDate = offer.ContractSignedDate ?? DateTime.Now // Assuming you have this property in your EmploymentOffer model
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> ApproveContract(int offerId)
        {
            var offer = await _context.EmploymentOffers.FindAsync(offerId);
            if (offer == null)
            {
                return NotFound();
            }

            offer.IsContractSigned = true;
            _context.Update(offer);

            var employee = await _context.ApplicationEmployees
                .FirstOrDefaultAsync(ae => ae.IdentityUserId == offer.UserId);

            if (employee != null)
            {
                employee.ApplicationStatus = ApplicationStatu.Approved;
                _context.Update(employee);
            }

            await _context.SaveChangesAsync();

            // Update user role
            var user = await _userManager.FindByIdAsync(offer.UserId);
            await _userManager.RemoveFromRoleAsync(user, SD.Role_PotentialEmployee);
            await _userManager.AddToRoleAsync(user, SD.Role_FarmWorker);

            return RedirectToAction(nameof(ViewContracts));
        }

        [HttpGet]
        public async Task<IActionResult> EditContract(int offerId)
        {
            var offer = await _context.EmploymentOffers
                .Include(eo => eo.User)
                .FirstOrDefaultAsync(eo => eo.Id == offerId);

            if (offer == null)
            {
                return NotFound();
            }

            var employee = await _context.ApplicationEmployees
                .FirstOrDefaultAsync(ae => ae.IdentityUserId == offer.UserId);

            if (employee == null)
            {
                return NotFound();
            }

            var viewModel = new EditContractViewModel
            {
                OfferId = offer.Id,
                EmployeeName = $"{employee.Name} {employee.LastName}",
                Position = "Farm Worker",
                Salary = 50000M, // Default salary
                StartDate = DateTime.Now.AddDays(14) // Default start date

            };

            // Ensure the directory exists
            var offerLetterDirectory = Path.GetDirectoryName(offer.OfferLetterPath);
            var contractDirectory = Path.GetDirectoryName(offer.ContractPath);

            if (!Directory.Exists(offerLetterDirectory))
            {
                Directory.CreateDirectory(offerLetterDirectory);
            }

            if (!Directory.Exists(contractDirectory))
            {
                Directory.CreateDirectory(contractDirectory);
            }

            // Read offer letter content
            if (System.IO.File.Exists(offer.OfferLetterPath))
            {
                viewModel.OfferLetterContent = await System.IO.File.ReadAllTextAsync(offer.OfferLetterPath);
            }
            else
            {
                viewModel.OfferLetterContent = "Offer letter not found.";
                // Optional: log this for further investigation
            }

            // Read contract content
            if (System.IO.File.Exists(offer.ContractPath))
            {
                viewModel.ContractContent = await System.IO.File.ReadAllTextAsync(offer.ContractPath);
            }
            else
            {
                viewModel.ContractContent = "Contract not found.";
                // Optional: log this for further investigation
            }

            return View(viewModel);
        }


        [HttpPost]
        public async Task<IActionResult> EditContract(EditContractViewModel model)
        {
            //if (!ModelState.IsValid)
            //{
            //    return View(model);
            //}

            var offer = await _context.EmploymentOffers.FindAsync(model.OfferId);

            if (offer == null)
            {
                return NotFound();
            }

            // Update offer letter and contract content
            await _contractService.UpdateContractContent(offer.OfferLetterPath, model.OfferLetterContent);
            await _contractService.UpdateContractContent(offer.ContractPath, model.ContractContent);

            // Update other details if necessary
            offer.Salary = model.Salary;
            offer.OfferDate = DateTime.Now;
            
             offer.StartDate = DateTime.Now.AddDays(14); // Default start date
           offer.IsOfferAccepted = false;
            offer.IsContractSigned = false;
            _context.Update(offer);
            await _context.SaveChangesAsync();

            //    return RedirectToAction(nameof(ViewContracts));
            return RedirectToAction(nameof(SignContract), new { offerId = offer.Id });
        }

        //[HttpGet]
        //public async Task<IActionResult> SignContract(int offerId)
        //{
        //    var offer = await _context.EmploymentOffers.FindAsync(offerId);

        //    if (offer == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(offer);
        //}


        //[HttpPost]
        //public async Task<IActionResult> SignContract(int offerId, string adminSignature)
        //{
        //    var offer = await _context.EmploymentOffers.FindAsync(offerId);

        //    if (offer == null)
        //    {
        //        return NotFound();
        //    }

        //    if (string.IsNullOrWhiteSpace(adminSignature))
        //    {
        //        ModelState.AddModelError("", "Please provide your signature.");
        //        return View(offer);
        //    }

        //    // Convert Base64 string to image and save it
        //    var signaturePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "signatures", $"admin_signature_{offerId}.png");
        //    var signatureBytes = Convert.FromBase64String(adminSignature.Replace("data:image/png;base64,", ""));
        //    await System.IO.File.WriteAllBytesAsync(signaturePath, signatureBytes);

        //    // Update the offer with signature and other data
        //    offer.AdminSignature = $"/signatures/admin_signature_{offerId}.png";
        //    offer.AdminSignedDate = DateTime.Now;
        //    offer.IsReadyForEmployeeSignature = true;

        //    _context.Update(offer);
        //    await _context.SaveChangesAsync();

        //    // Send notification email
        //    var user = await _userManager.FindByIdAsync(offer.UserId);
        //    await _emailSender.SendEmailAsync(
        //        user.Email,
        //        "Employment Offer Ready for Review",
        //        "Your employment offer has been signed by the admin and is ready for your review and signature."
        //    );

        //    return RedirectToAction(nameof(PassedAttendees)); // Replace with your actual action.
        //}
        [HttpGet]
        public async Task<IActionResult> SignContract(int offerId)
        {
            var offer = await _context.EmploymentOffers
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == offerId);

            if (offer == null)
            {
                return NotFound();
            }

            return View(offer);
        }

        [HttpPost]
        public async Task<IActionResult> SignContract(int offerId, string adminSignature)
        {
            // Ensure the Signatures directory exists
            Directory.CreateDirectory(Path.Combine(_webHostEnvironment.WebRootPath, "Signatures"));

            var offer = await _context.EmploymentOffers
                .Include(o => o.User)
                .FirstOrDefaultAsync(o => o.Id == offerId);

            if (offer == null)
            {
                return NotFound();
            }

            // Check if the signature is empty or invalid
            //if (string.IsNullOrWhiteSpace(adminSignature) || adminSignature == "data:," || adminSignature.StartsWith("data:image/png;base64,"))
            //{
            //    ModelState.AddModelError("", "Please provide a valid signature.");
            //    return View(offer);
            //}

            try
            {
                // Save the signature image
                //string fileName = $"admin_signature_{offer.Id}.png";
                //string signaturePath = Path.Combine(_webHostEnvironment.WebRootPath, "Signatures", fileName);
                //await SaveSignatureImage(adminSignature, signaturePath);

                // Update offer details
                //offer.AdminSignature = $"/Signatures/{fileName}";
                offer.AdminSignedDate = DateTime.Now;
                offer.IsReadyForEmployeeSignature = true;
                offer.IsAdminSigned = true;
                offer.Salary = 5000M;
                offer.OfferDate = DateTime.Now;

                offer.StartDate = DateTime.Now.AddDays(14); // Default start date
                offer.IsOfferAccepted = false;
                offer.IsContractSigned = false;
                _context.Update(offer);
                await _context.SaveChangesAsync();

                // Ensure the contract path is set and the file exists
                if (string.IsNullOrEmpty(offer.ContractPath) || !System.IO.File.Exists(offer.ContractPath))
                {
                    // Create an ApplicationEmployee object from the User data
                    var employee = new ApplicationEmployee
                    {
                        IdentityUserId = offer.User.Id,
                        Name = offer.User.Name,
                        LastName = offer.User.LastName,
                        // Add other properties as needed
                    };

                    // Generate the contract if it doesn't exist
                    offer.ContractPath = await _contractService.GenerateContract(employee);
                    _context.Update(offer);
                    await _context.SaveChangesAsync();
                }

                // Add the signature to the contract
                //await _contractService.AddSignatureToContract(offer.ContractPath, signaturePath);

                // Send email to the potential employee
                var user = await _userManager.FindByIdAsync(offer.UserId);
                await _emailSender.SendEmailAsync(
                    user.Email,
                    "Employment Offer Ready for Review",
                    "Your employment offer has been signed by the admin and is ready for your review and signature."
                );

                TempData["SuccessMessage"] = "Contract signed successfully and sent to the employee.";
                return RedirectToAction(nameof(PassedAttendees));
            }
            catch (Exception ex)
            {
                // Log the exception
                _logger.LogError(ex, "Error occurred while signing the contract.");
                ModelState.AddModelError("", "An error occurred while processing your signature. Please try again.");
                return View(offer);
            }
        }

        private async Task SaveSignatureImage(string signatureData, string filePath)
        {
            var base64Data = signatureData.Split(',')[1];
            var imageBytes = Convert.FromBase64String(base64Data);
            await System.IO.File.WriteAllBytesAsync(filePath, imageBytes);
        }

    }
}
