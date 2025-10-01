using System;
using System.Net.Http;
using Microsoft.Extensions.Options;
using Portal.Services.Documents.PrepareViewDocumentsService.Models;

namespace Portal.HttpClients;

public class EmailApiHttpClient
{
    public EmailApiHttpClient(HttpClient httpClient, IOptions<ApplicationSettings> applicationSettings)
    {
        HttpClient = httpClient;
        HttpClient.DefaultRequestHeaders.Clear();
        HttpClient.BaseAddress = new Uri(applicationSettings.Value.NotificationApiUrl);
        HttpClient.Timeout = new TimeSpan(0, 0, 30);
    }

    public HttpClient HttpClient { get; }
}
