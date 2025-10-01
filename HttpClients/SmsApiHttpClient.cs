using System;
using System.Net.Http;
using Microsoft.Extensions.Options;
using Portal.HttpClients.Settings;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.HttpClients;

public class SmsApiHttpClient
{
    public SmsApiHttpClient(HttpClient httpClient, IOptions<ApplicationSettings> applicationSettings)
    {
        HttpClient = httpClient;
        HttpClient.DefaultRequestHeaders.Clear();
        HttpClient.Timeout = new TimeSpan(0, 0, 30);
        HttpClient.BaseAddress = new Uri(applicationSettings.Value.NotificationApiUrl);
    }

    public HttpClient HttpClient { get; }
}
