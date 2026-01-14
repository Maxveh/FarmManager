using iTextSharp.text;
using iTextSharp.text.pdf;
using FarmManager.Models;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;

namespace FarmManager.Services
{
    public interface ICertificateGenerator
    {
        Task<string> GenerateCertificatePdf(Certificate certificate, ApplicationEmployee employee);
    }

    public class CertificateGenerator : ICertificateGenerator
    {
        private readonly IWebHostEnvironment _environment;

        public CertificateGenerator(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> GenerateCertificatePdf(Certificate certificate, ApplicationEmployee employee)
        {
            var directoryPath = Path.Combine(_environment.WebRootPath, "certificates");
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            var fileName = $"certificate_{certificate.Id}.pdf";
            var filePath = Path.Combine(directoryPath, fileName);

            using (var fs = new FileStream(filePath, FileMode.Create))
            {
                var document = new Document(PageSize.A4, 50, 50, 50, 50);
                var writer = PdfWriter.GetInstance(document, fs);
                document.Open();

                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 24);
                var contentFont = FontFactory.GetFont(FontFactory.HELVETICA, 12);

                document.Add(new Paragraph(certificate.AwardTitle, titleFont) { Alignment = Element.ALIGN_CENTER });
                document.Add(new Paragraph("\n\n"));
                document.Add(new Paragraph("This is to certify that", contentFont) { Alignment = Element.ALIGN_CENTER });
                document.Add(new Paragraph($"{employee.Name} {employee.LastName}", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18)) { Alignment = Element.ALIGN_CENTER });
                document.Add(new Paragraph("has successfully completed the course", contentFont) { Alignment = Element.ALIGN_CENTER });
                document.Add(new Paragraph($"{certificate.Event.Title}", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16)) { Alignment = Element.ALIGN_CENTER });
                document.Add(new Paragraph($"on {certificate.IssueDate:MMMM dd, yyyy}", contentFont) { Alignment = Element.ALIGN_CENTER });
                document.Add(new Paragraph("\n\n"));
                document.Add(new Paragraph($"Certificate Number: {certificate.CertificateNumber}", contentFont) { Alignment = Element.ALIGN_CENTER });

                document.Close();
            }

            return filePath;
        }
    }
}