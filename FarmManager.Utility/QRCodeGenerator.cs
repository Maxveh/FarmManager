//using iTextSharp.text.pdf.qrcode;
//using QRCoder;
//using System;
//using System.Collections.Generic;
//using System.Drawing;
//using System.Drawing.Imaging;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;


//namespace FarmManager.Utility
//{
//    public class QRCodeGenerator
//    {
//        public static string GenerateQRCode(string data, string webRootPath)
//        {
//            QRCoder.QRCodeGenerator qrGenerator = new QRCoder.QRCodeGenerator();
//            QRCodeData qrCodeData = qrGenerator.CreateQrCode(data, QRCoder.QRCodeGenerator.ECCLevel.Q);
//            QRCode qrCode = new QRCode(qrCodeData);

//            using (Bitmap qrCodeImage = qrCode.GetGraphic(20))
//            {
//                string fileName = $"qr_{Guid.NewGuid()}.png";
//                string filePath = Path.Combine(webRootPath, "qrcodes", fileName);
//                qrCodeImage.Save(filePath, ImageFormat.Png);
//                return fileName;
//            }
//        }
//    }
//}
using QRCoder;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace FarmManager.Utility
{
    public class QRCodeGenerator
    {
        public static string GenerateQRCode(string data, string webRootPath)
        {
            using (QRCoder.QRCodeGenerator qrGenerator = new QRCoder.QRCodeGenerator())
            {
                QRCodeData qrCodeData = qrGenerator.CreateQrCode(data, QRCoder.QRCodeGenerator.ECCLevel.Q);
                using (BitmapByteQRCode qrCode = new BitmapByteQRCode(qrCodeData))
                {
                    byte[] qrCodeImage = qrCode.GetGraphic(20);
                    string fileName = $"qr_{Guid.NewGuid()}.png";
                    string filePath = Path.Combine(webRootPath, "qrcodes", fileName);

                    using (MemoryStream ms = new MemoryStream(qrCodeImage))
                    {
                        using (Bitmap bitmap = new Bitmap(ms))
                        {
                            bitmap.Save(filePath, ImageFormat.Png);
                        }
                    }

                    return fileName;
                }
            }
        }
    }
}