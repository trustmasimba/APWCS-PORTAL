// using System;
// using System.Collections.Generic;
// using System.Linq;
// using System.Threading.Tasks;
// using MailKit.Net.Smtp;
// using Microsoft.AspNetCore.Hosting;
// using Microsoft.AspNetCore.Http;
// using Microsoft.EntityFrameworkCore;
// using MimeKit;
// using MimeKit.Utils;
// using Portal.Areas.Identity.Pages.Account.Dtos;
// using Portal.Models;
// using Portal.Services.Documents.PrepareViewDocumentsService.Models;
// using Serilog;
//
// namespace Portal.Email.Send
// {
//     public class SendEmailService : ISendEmailService
//     {
//         private readonly AppDbContext _appDbContext;
//         private readonly IWebHostEnvironment _webHostEnvironment;
//
//         public SendEmailService(AppDbContext appDbContext, IWebHostEnvironment webHostEnvironment)
//         {
//             _appDbContext = appDbContext;
//             _webHostEnvironment = webHostEnvironment;
//         }
//
//         public async Task<bool> Sendmail(SendEmailRequestDto sendEmailRequestDto)
//         {
//             try
//             {
//                 EmailSettingsResponse emailSettingsResponse = await GetEmailSettingsAsync();
//                 
//                 MimeMessage mimeMessage = new();
//
//                 MailboxAddress mailboxAddress =
//                     new("NSSA Self-Service Portal", emailSettingsResponse.SenderEmail);
//
//                 mimeMessage.From.Add(mailboxAddress);
//                 mimeMessage.To.Add(new MailboxAddress(sendEmailRequestDto.RecipientName, sendEmailRequestDto.EmailAddress));
//                 mimeMessage.Subject = sendEmailRequestDto.Subject;
//                 
//                 BodyBuilder bodybuilder = new();
//                 MimeEntity mimeEntity
//                     = bodybuilder.LinkedResources.Add($"{_webHostEnvironment.WebRootPath}\\img\\nssabanner_29.jpg");
//                 mimeEntity.ContentId = MimeUtils.GenerateMessageId();
//                 bodybuilder.HtmlBody = string.Format(sendEmailRequestDto.EmailBody + @"<br /> <br /><left><img src=""cid:{0}""></left>",
//                     mimeEntity.ContentId);
//                 mimeMessage.Body = bodybuilder.ToMessageBody();
//
//                 using SmtpClient smtpClient = new();
//                 await smtpClient.ConnectAsync(emailSettingsResponse.SMTP, emailSettingsResponse.PortNumber, false);
//                 await smtpClient.AuthenticateAsync(emailSettingsResponse.SenderEmail, emailSettingsResponse.Password);
//                 await smtpClient.SendAsync(mimeMessage);
//                 await smtpClient.DisconnectAsync(true);
//                 Log.Information($"Send Email => {sendEmailRequestDto.Subject}  message sent successfully.");
//                 
//                 return true;
//             }
//             catch (Exception exception)
//             {
//                 Log.Error($"Send Email => Fails to send {sendEmailRequestDto.Subject} email with error message : - {exception.Message}.");
//                 return false;
//             }
//         }
//
//         private async Task<EmailSettingsResponse> GetEmailSettingsAsync()
//         {
//             try
//             {
//                 List<EmailSettingsResponse> emailSettings = await _appDbContext.EmailSetting
//                     .FromSqlRaw("EXEC P4Portal.uspEmailSettings")
//                     .ToListAsync();
//
//                 return emailSettings.Count != 0 ? emailSettings.FirstOrDefault() : null;
//             }
//             catch (Exception exception)
//             {
//                 Log.Error($"Send Email => Failed to get sender credentials. {exception.Message}");
//                 return new EmailSettingsResponse
//                 {
//                     SMTP = null,
//                     SenderEmail = null,
//                     PortNumber = 0,
//                     Password = null
//                 };
//             }
//         }
//     }
// }