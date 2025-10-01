using DinkToPdf.Contracts;
using DinkToPdf;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc;
using Portal.Staff.FactoryInspection.Dtos;
using System.IO;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Routing;

namespace Portal.Staff.FactoryInspection.Services
{
    public class FactoryPdfGenerationService : IFactoryPdfGenerationService
    {
        private readonly IConverter _pdfConverter;
        private readonly ICompositeViewEngine _viewEngine;
        private readonly ITempDataProvider _tempDataProvider;
        private readonly IModelMetadataProvider _metadataProvider;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public FactoryPdfGenerationService(
            IConverter pdfConverter,
            ICompositeViewEngine viewEngine,
            ITempDataProvider tempDataProvider,
            IModelMetadataProvider metadataProvider,
            IHttpContextAccessor httpContextAccessor)
        {
            _pdfConverter = pdfConverter;
            _viewEngine = viewEngine;
            _tempDataProvider = tempDataProvider;
            _metadataProvider = metadataProvider;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<byte[]> GenerateFactoryPdfFromModel(FactoryCertificateViewModel model)
        {
            string htmlContent = await RenderViewToStringAsync("Certificate", model);

            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                    DocumentTitle = $"Factory Certificate - {model.CertificateNumber}"
                },
                Objects = {
                    new ObjectSettings() {
                        PagesCount = true,
                        HtmlContent = htmlContent,
                        WebSettings = { DefaultEncoding = "utf-8" },
                        HeaderSettings = {
                            FontSize = 9,
                            Right = "Page [page] of [toPage]",
                            Line = true,
                            Spacing = 2
                        },
                        FooterSettings = {
                            FontSize = 8,
                            Center = $"Certificate ID: {model.CertificateNumber} | Generated on: {DateTime.Now:yyyy-MM-dd}",
                            Line = true,
                            Spacing = 2
                        }
                    }
                }
            };

            return _pdfConverter.Convert(doc);
        }

        public async Task<string> RenderViewToStringAsync(string viewName, object model)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            if (httpContext == null)
            {
                throw new InvalidOperationException("HttpContext is not available");
            }

            var actionContext = new ActionContext(httpContext, httpContext.GetRouteData(), new Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor());

            using (var writer = new StringWriter())
            {
                var viewResult = _viewEngine.FindView(actionContext, viewName, false);

                if (viewResult.View == null)
                {
                    throw new ArgumentNullException($"{viewName} does not match any available view");
                }

                var viewData = new ViewDataDictionary(_metadataProvider, new ModelStateDictionary())
                {
                    Model = model
                };

                var tempData = new TempDataDictionary(httpContext, _tempDataProvider);

                var viewContext = new ViewContext(
                    actionContext,
                    viewResult.View,
                    viewData,
                    tempData,
                    writer,
                    new HtmlHelperOptions());

                await viewResult.View.RenderAsync(viewContext);

                return writer.ToString();
            }
        }
    }
}