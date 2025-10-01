using QRCoder;
using System.Drawing;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System;

namespace Portal.Staff.FactoryInspection.Services
{
    public class FactorySecurityFeatureService : IFactorySecurityFeatureService
    {
        public string GenerateFactoryCertificateNumber()
        {
            return $"FC-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }

        public string GenerateFactoryVerificationCode()
        {
            return Guid.NewGuid().ToString().Replace("-", "").Substring(0, 16).ToUpper();
        }

        public string GenerateFactoryDigitalSignature(string content)
        {
            using (var rsa = new RSACryptoServiceProvider(2048))
            {
                try
                {
                    var formatter = new RSAPKCS1SignatureFormatter(rsa);
                    formatter.SetHashAlgorithm("SHA256");

                    byte[] data = Encoding.UTF8.GetBytes(content);
                    byte[] hash = SHA256.Create().ComputeHash(data);

                    byte[] signature = formatter.CreateSignature(hash);
                    return Convert.ToBase64String(signature);
                }
                finally
                {
                    rsa.PersistKeyInCsp = false;
                }
            }
        }

        public byte[] GenerateFactoryQrCode(string content)
        {
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(content, QRCodeGenerator.ECCLevel.H);
            BitmapByteQRCode qrCode = new BitmapByteQRCode(qrCodeData);
            return qrCode.GetGraphic(20);
        }

        public byte[] GenerateFactoryDigitalStamp()
        {
            using (var bitmap = new Bitmap(300, 150))
            using (var graphics = Graphics.FromImage(bitmap))
            using (var memStream = new MemoryStream())
            {
                graphics.Clear(Color.White);

                using (var pen = new Pen(Color.Red, 3))
                {
                    graphics.DrawRectangle(pen, 5, 5, bitmap.Width - 10, bitmap.Height - 10);
                }

                using (var font = new Font("Arial", 12, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.Black))
                {
                    graphics.DrawString("NSSA ZIMBABWE", font, brush, new PointF(70, 30));
                    graphics.DrawString("OFFICIAL STAMP", font, brush, new PointF(70, 60));
                    graphics.DrawString(DateTime.Now.ToString("dd-MMM-yyyy"), font, brush, new PointF(70, 90));
                }

                bitmap.Save(memStream, System.Drawing.Imaging.ImageFormat.Png);
                return memStream.ToArray();
            }
        }
    }
}