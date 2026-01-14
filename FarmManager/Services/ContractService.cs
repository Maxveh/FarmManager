
using FarmManager.Models;
using iTextSharp.text.pdf;
using iTextSharp.text;
using Microsoft.AspNetCore.Identity;

namespace FarmManager.Services
{
    public class ContractService
    {
        private readonly IWebHostEnvironment _environment;

        public ContractService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> GenerateOfferLetter(ApplicationEmployee employee)
        {
            string directoryPath = Path.Combine(_environment.WebRootPath, "OfferLetters");
            EnsureDirectoryExists(directoryPath);

            string fileName = $"offer_letter_{employee.IdentityUserId}.pdf";
            string filePath = Path.Combine(directoryPath, fileName);

            using (var document = new Document(PageSize.A4, 50, 50, 25, 25))
            using (var writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create)))
            {
                document.Open();

                // Add company letterhead
                document.Add(new Paragraph("FarmManager Ltd.", new Font(Font.FontFamily.HELVETICA, 18, Font.BOLD)));
                document.Add(new Paragraph("123 Farm Road, Countryside, CO 12345", new Font(Font.FontFamily.HELVETICA, 10)));
                document.Add(new Paragraph("Phone: (555) 123-4567 | Email: hr@farmmanager.com", new Font(Font.FontFamily.HELVETICA, 10)));
                document.Add(new Paragraph("\n"));

                // Add date
                document.Add(new Paragraph($"Date: {DateTime.Now.ToLongDateString()}", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("\n"));

                // Add recipient details
                document.Add(new Paragraph($"Dear {employee.Name} {employee.LastName},", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("\n"));

                // Offer details
                document.Add(new Paragraph("We are pleased to offer you the position of Farm Worker at FarmManager Ltd. We believe your skills and experience will be a valuable asset to our team.", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("\n"));

                document.Add(new Paragraph("Position Details:", new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD)));
                document.Add(new Paragraph("• Job Title: Farm Worker", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("• Start Date: [To be determined upon acceptance]", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("• Work Location: FarmManager Main Farm, 123 Farm Road, Countryside, CO 12345", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("• Employment Type: Full-time", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("\n"));

                document.Add(new Paragraph("Compensation and Benefits:", new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD)));
                document.Add(new Paragraph("• Annual Salary: $XX,XXX", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("• Health Insurance: Full medical, dental, and vision coverage", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("• Retirement Plan: 401(k) with company match up to 4%", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("• Paid Time Off: 2 weeks vacation, 5 sick days, and 10 paid holidays per year", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("\n"));

                document.Add(new Paragraph("This offer is contingent upon the successful completion of a background check and drug screening. Please review the attached employment contract for full terms and conditions of employment.", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("\n"));

                document.Add(new Paragraph("To accept this offer, please sign and return the enclosed employment contract within 5 business days.", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("\n"));

                document.Add(new Paragraph("We are excited about the prospect of you joining our team and contributing to the success of FarmManager Ltd.", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("\n"));

                document.Add(new Paragraph("Sincerely,", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("\n"));
                document.Add(new Paragraph("John Doe", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("Human Resources Manager", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("FarmManager Ltd.", new Font(Font.FontFamily.HELVETICA, 12)));

                document.Close();
            }

            return $"/OfferLetters/{fileName}";
        }

        public async Task<string> GenerateContract(ApplicationEmployee employee)
        {
            string directoryPath = Path.Combine(_environment.WebRootPath, "Contracts");
            EnsureDirectoryExists(directoryPath);

            string fileName = $"contract_{employee.IdentityUserId}.pdf";
            string filePath = Path.Combine(directoryPath, fileName);

            using (var document = new Document(PageSize.A4, 50, 50, 25, 25))
            using (var writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create)))
            {
                document.Open();

                document.Add(new Paragraph("EMPLOYMENT CONTRACT", new Font(Font.FontFamily.HELVETICA, 16, Font.BOLD)));
                document.Add(new Paragraph("\n"));

                document.Add(new Paragraph($"This agreement is made on {DateTime.Now.ToLongDateString()} between:", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("FarmManager Ltd. (hereinafter referred to as 'the Employer')", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("AND", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph($"{employee.Name} {employee.LastName} (hereinafter referred to as 'the Employee')", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("\n"));

                AddContractSection(document, "1. COMMENCEMENT AND TERM",
                    "The Employee's employment will commence on [START DATE] and continue for a fixed term of 5 years, subject to earlier termination as provided in this agreement.");

                AddContractSection(document, "2. POSITION AND DUTIES",
                    "The Employee will be employed as a Farm Worker and will perform duties including but not limited to:\n" +
                    "• Planting, cultivating, and harvesting crops\n" +
                    "• Operating and maintaining farm equipment\n" +
                    "• Caring for livestock\n" +
                    "• Maintaining farm facilities\n" +
                    "• Assisting with general farm operations as needed");

                AddContractSection(document, "3. WORK LOCATION",
                    "The primary work location will be FarmManager Main Farm, 123 Farm Road, Countryside, CO 12345. The Employee may be required to work at other locations as necessary.");

                AddContractSection(document, "4. COMPENSATION",
                    "The Employee will be paid a salary of $XX,XXX per annum, payable in equal monthly installments. Salary will be subject to annual review based on performance and company policy.");

                AddContractSection(document, "5. WORK HOURS",
                    "Standard work hours are from 7:00 AM to 4:00 PM, Monday through Friday. The Employee may be required to work additional hours as necessary to fulfill job responsibilities.");

                AddContractSection(document, "6. BENEFITS",
                    "The Employee will be eligible for benefits as per company policy, including:\n" +
                    "• Health insurance (medical, dental, vision)\n" +
                    "• 401(k) retirement plan with company match up to 4%\n" +
                    "• Paid time off: 2 weeks vacation, 5 sick days, and 10 paid holidays per year");

                AddContractSection(document, "7. PROBATIONARY PERIOD",
                    "The first 90 days of employment will be considered a probationary period. During this time, either party may terminate the employment relationship without notice.");

                AddContractSection(document, "8. TERMINATION",
                    "After the probationary period, either party may terminate this agreement with 30 days' written notice. The Employer reserves the right to terminate employment immediately for cause.");

                AddContractSection(document, "9. CONFIDENTIALITY",
                    "The Employee agrees to maintain the confidentiality of all proprietary information and trade secrets of the Employer during and after employment.");

                AddContractSection(document, "10. GOVERNING LAW",
                    "This agreement shall be governed by and construed in accordance with the laws of the State of Colorado.");

                document.Add(new Paragraph("\n"));
                document.Add(new Paragraph("IN WITNESS WHEREOF, the parties have executed this agreement as of the date first above written.", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("\n\n"));
                document.Add(new Paragraph("  ______________________________", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph(" Employee Signature", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("\n"));
                document.Add(new Paragraph(" ______________________________", new Font(Font.FontFamily.HELVETICA, 12)));
                document.Add(new Paragraph("Date", new Font(Font.FontFamily.HELVETICA, 12)));

                document.Close();
            }

            return $"/Contracts/{fileName}";
        }

        private void AddContractSection(Document document, string title, string content)
        {
            document.Add(new Paragraph(title, new Font(Font.FontFamily.HELVETICA, 12, Font.BOLD)));
            document.Add(new Paragraph(content, new Font(Font.FontFamily.HELVETICA, 12)));
            document.Add(new Paragraph("\n"));
        }

        private void EnsureDirectoryExists(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        public async Task UpdateContractContent(string filePath, string content)
        {
            await System.IO.File.WriteAllTextAsync(filePath, content);
        }

        public async Task AddSignatureToContract(string contractPath, string signaturePath)
        {
            using (var reader = new PdfReader(contractPath))
            using (var stamper = new PdfStamper(reader, new FileStream(contractPath + ".temp", FileMode.Create)))
            {
                var pdfContentByte = stamper.GetOverContent(reader.NumberOfPages);
                var image = Image.GetInstance(signaturePath);

                // Adjust these values to position the signature correctly
                // You may need to experiment with these values
                image.SetAbsolutePosition(100, 100);  // X, Y coordinates
                image.ScaleToFit(200, 50);  // Width, Height

                pdfContentByte.AddImage(image);
            }

            System.IO.File.Delete(contractPath);
            System.IO.File.Move(contractPath + ".temp", contractPath);
        }
    }
}