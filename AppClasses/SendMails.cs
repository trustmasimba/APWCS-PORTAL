using System;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using MimeKit;
using MimeKit.Utils;
//using Serilog.Context;

namespace Portal.AppClasses
{
    public class SendMails
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        private IHttpContextAccessor _accessor;
        private readonly string _recipientEmailAddress;
        private readonly string _emailBody;
        private readonly string _recipientName;
        private readonly string _emailSubject;
        private readonly string _sender;
        private readonly string _senderName;
        private readonly string _password;

        public SendMails(AppDbContext context, IWebHostEnvironment env, string recipientEmailAddress, string emailBody, string recipientName, string emailSubject, string sender, string sendername,string password, IHttpContextAccessor accessor)
        {
            _context = context;
            _accessor = accessor;
            _env = env;
            _recipientEmailAddress = recipientEmailAddress;
            _emailBody = emailBody;
            _recipientName = recipientName;
            _emailSubject = emailSubject;
            _sender = sender;
            _senderName = sendername;
            _password = password;
        }
        public bool Sendmail() 
        {
            //LogContext.PushProperty("HostMachine", _accessor.HttpContext.Connection.RemoteIpAddress.ToString());
            //LogContext.PushProperty("Username", _recipientEmailAddress);

            try {

                //EmailSettingsResponse emailSettings = new EmailSettingsResponse();
                //emailSettings = _context.EmailSetting.FromSqlRaw<EmailSettingsResponse>("EXEC P4Portal.uspEmailSettings")
                //      .ToList().FirstOrDefault();
                string smtp;
                string senderEmailAddress;
                string senderEmailPassword;
                Int32 portNumber;
                //if(emailSettings == null)
                //{
                    smtp = "smtp.office365.com";
                    senderEmailAddress = _sender;
                    portNumber = 587;
                    senderEmailPassword = _password;
                //}
                //{
                //    smtp = emailSettings.SMTP;
                //    senderEmailAddress = emailSettings.SenderEmail;
                //    portNumber = emailSettings.PortNumber;
                //    senderEmailPassword = emailSettings.Password;

                //}


                //1. Instatiate message MIME msg class

                var message = new MimeMessage();
            //2. From Address specify

            message.From.Add(new MailboxAddress(_senderName, senderEmailAddress));
            //3 Tp Addrs
            message.To.Add(new MailboxAddress(_recipientName, _recipientEmailAddress));

            //4 Subject
            message.Subject = _emailSubject;

                //5  email body
                //To create a message with combined plain text and html elements
                var bodybuilder = new BodyBuilder();

                //var image = bodybuilder.LinkedResources.Add($"{_env.WebRootPath}\\img\\nssacard.jpg");
                //image.ContentId = MimeUtils.GenerateMessageId();

                ////bodybuilder.HtmlBody = string.Format(_emailBody, "");



                //var bodybuilder = new BodyBuilder();

                var image = bodybuilder.LinkedResources.Add($"{_env.WebRootPath}\\img\\nssacard.jpg");
                image.ContentId = MimeUtils.GenerateMessageId();
                bodybuilder.HtmlBody = string.Format(_emailBody + @"<br /> <br /><left><img src=""cid:{0}""></left>", image.ContentId);


                //5  email body
                message.Body = bodybuilder.ToMessageBody();

                //5  email body
                message.Body = bodybuilder.ToMessageBody();

                using var client = new SmtpClient();
                client.Connect(smtp, portNumber, false);
                client.Authenticate(senderEmailAddress, senderEmailPassword);
                client.Send(message);
                client.Disconnect(true);
                //Serilog.Log.Information($"Send Email => {_emailSubject}  message sent successfully.");
            }
            catch (Exception){
                //Serilog.Log.Error($"Send Email => Fails to send {_emailSubject} email with error message : - {ex.Message}.");
                return false;
            }
            return true;
        }

    }
}
