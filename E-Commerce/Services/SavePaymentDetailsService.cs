using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NSSAEcocashPaymentsApi.Enums;
using Portal.E_Commerce.Dtos;
using Portal.E_Commerce.Models;

namespace Portal.E_Commerce.Services
{
    public class SavePaymentDetailsService : ISavePaymentDetailsService
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _appDbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ILogger<SavePaymentDetailsService> _logger;
        private readonly IFindCurrencyRateService _findCurrencyRateService;

        public SavePaymentDetailsService(
            IMapper mapper,
            AppDbContext appDbContext,
            IHttpContextAccessor httpContextAccessor, 
            ILogger<SavePaymentDetailsService> logger,
            IFindCurrencyRateService findCurrencyRateService)
        {
            _mapper = mapper;
            _logger = logger;
            _appDbContext = appDbContext;
            _httpContextAccessor = httpContextAccessor;
            _findCurrencyRateService = findCurrencyRateService;
        }

        public async Task<PaymentResponseDto> SaveEmployerPaymentDetailsAsync(PaymentRequestDto paymentRequestDto)
        {
            _logger.LogInformation("Now in MakeEmployerPayment() method");
            string ssrNumber = paymentRequestDto.SsrNumber;
            _logger.LogInformation("Making payment for SsrNumber {SsrNumber}", ssrNumber);

            string currency = paymentRequestDto.Currency;
            decimal middleRate = currency.Equals("ZWL") 
                ? 1
                : _findCurrencyRateService.FindCurrencyRate(paymentRequestDto.ValueDate, currency);
            
            int dateEnteredValue = int.Parse(DateTime.Now.ToString("yyyyMMdd"));
            string timeCreatedValue = paymentRequestDto.DateCreated.ToString("HH:m");
            int valueDateValue = int.Parse(paymentRequestDto.ValueDate.ToString("yyyyMMdd"));
            int dateCreatedValue = int.Parse(paymentRequestDto.DateCreated.ToString("yyyyMMdd"));

            decimal totalPaid = paymentRequestDto.TotalPaid * middleRate;
            decimal pobsAmount = paymentRequestDto.PobsAmount * middleRate;
            decimal apwcsAmount = (totalPaid - pobsAmount);
             
            string stringFiedPaymentResponse =
                _httpContextAccessor.HttpContext.Session.GetString("paymentDisplayResponseDto");
            PaymentDisplayResponseDto paymentDisplayResponseDto =
                JsonConvert.DeserializeObject<PaymentDisplayResponseDto>(stringFiedPaymentResponse);
            
            paymentDisplayResponseDto.Currency = currency;
            paymentDisplayResponseDto.SsrNumber = ssrNumber;
            paymentDisplayResponseDto.PobsAmount = pobsAmount.ToString("0.00");
            paymentDisplayResponseDto.TotalAmount = totalPaid.ToString("0.00");
            paymentDisplayResponseDto.ApwcsAmount = apwcsAmount.ToString("0.00"); 
            
            stringFiedPaymentResponse = JsonConvert.SerializeObject(paymentDisplayResponseDto);
            _httpContextAccessor.HttpContext.Session.SetString("paymentDisplayResponseDto", stringFiedPaymentResponse);

            try
            {
                string sqlQuery = "EXEC [COL].[InsertZimSwitchOnlinePaymentsReceiptWithBaseAmount] " +
                                  "@ValueDate = '" + valueDateValue + "' " +
                                  " ,@TimeCreated = '" + timeCreatedValue + "' " +
                                  " ,@DateEntered = '" + dateEnteredValue + "' " +
                                  " ,@PostingDate = '" + dateEnteredValue + "' " +
                                  " ,@DateCreated = '" + dateCreatedValue + "' " +
                                  " ,@Currency = '" + currency + "' " +
                                  " ,@Reference = '" + paymentRequestDto.Reference + "' " +
                                  " ,@SsrNumber = '" + ssrNumber + "' " +
                                  " ,@TotalPaid = '" + totalPaid + "' " +
                                  " ,@BaseAmount = '" + paymentRequestDto.TotalPaid + "' " +
                                  " ,@PobsAmount = '" + pobsAmount + "' " +
                                  " ,@APWCSAmount = '" + apwcsAmount + "' " +
                                  " ,@LotNumber = '" + paymentRequestDto.SourceBankName + "' " +
                                  " ,@BankNumber = '" + paymentRequestDto.DestinationBankName + "' " +
                                  " ,@BankAccount = '" + "025232" + "' " +
                                  " ,@UploadBatchNumber = '" + paymentRequestDto.SourceBankAccountNumber + "' " +
                                  " ,@CreatedBy = '" + "NSSA API" + "' " +
                                  " ,@MachineName = '" + "NSSA API SERVER" + "' " +
                                  " ,@PaymentMethodID = '" + 4 + "' " +
                                  " ,@UsageText = '" + "" + "' " +
                                  " ,@Payer = '" + "" + "' " +
                                  " ,@Additional = '" + "" + "' " +
                                  " ,@ClearingAccount = '" + 1002 + "' " +
                                  " ,@CashDeskNumber = '" + 0 + "' " +
                                  " ,@Change = '" + 0.00 + "' " +
                                  " ,@ChequeNumber = '" + "" + "' " +
                                  " ,@BankCountry = '" + "ZW" + "' " +
                                  " ,@ColTranCode = '" + 1 + "' " +
                                  " ,@Rate = '" + middleRate + "' " +
                                  " ,@ShiftDate = '" + null + "' " +
                                  " ,@RegionCode = '" + "HRE" + "' " +
                                  " ,@New_ReceiptNumber = '" + "" + "' " +
                                  " ,@RowsAffected = '" + 0 + "' " +
                                  " ,@ErrorNumber = '" + 0 + "' " +
                                  " ,@ErrorMessage = '" + "" + "' " +
                                  " ,@OfficeCode = '" + "HRE" + "' ";

                List<Payment> paymentResponses = await _appDbContext.Payments
                    .FromSqlRaw(sqlQuery)
                    .ToListAsync();

                return paymentResponses != null && paymentResponses.Any()
                    ? (string.IsNullOrEmpty(paymentResponses.FirstOrDefault()?.SSRNumber) 
                        ? GetDuplicateTransactionObject(paymentRequestDto) : GetSuccessObject(paymentResponses))
                    : GetNotFoundObject(paymentRequestDto);
            }
            catch (Exception exception)
            {
                _logger.LogError("{Message}", exception.Message);

                return GetErrorObject(paymentRequestDto);
            }
        }

        private PaymentResponseDto GetSuccessObject(IEnumerable<Payment> payments)
        {
            PaymentResponseDto paymentResponseDto = _mapper.Map<PaymentResponseDto>(payments.FirstOrDefault());

            _logger.LogInformation("Payment with reference {Reference} was successful", paymentResponseDto.Reference);
            
            paymentResponseDto.ResponseMessage = "Success";
            paymentResponseDto.ResponseCode = StatusCodes.Status200OK;
            
            return paymentResponseDto;
        }

        private static PaymentResponseDto GetDuplicateTransactionObject(PaymentRequestDto paymentRequestDto)
        {
            PaymentResponseDto paymentResponseDto = GetPaymentResponseDto(paymentRequestDto);

            paymentResponseDto.ResponseMessage = $"Payment with reference {paymentResponseDto.Reference} already exists.";

            return paymentResponseDto;
        }

        private PaymentResponseDto GetErrorObject(PaymentRequestDto paymentRequestDto)
        {
            return GetPaymentResponseDto(paymentRequestDto);
        }

        private static PaymentResponseDto GetNotFoundObject(PaymentRequestDto paymentRequestDto)
        {
            PaymentResponseDto paymentResponseDto = GetPaymentResponseDto(paymentRequestDto);

            paymentResponseDto.ResponseMessage = $"Employer with SsrNumber {paymentResponseDto.Reference} could not be found.";
            paymentResponseDto.ResponseCode = StatusCodes.Status404NotFound;

            return paymentResponseDto;
        }

        private static PaymentResponseDto GetPaymentResponseDto(PaymentRequestDto paymentRequestDto)
        {
            return new PaymentResponseDto
            {
                TradeName = null,
                ReceiptNumber = 0,
                DateCreated = DateTime.Now,
                Reference = paymentRequestDto.Reference,
                SsrNumber = paymentRequestDto.SsrNumber,
                PobsAmount = paymentRequestDto.PobsAmount,
                ApwcsAmount = paymentRequestDto.ApwcsAmount,
                ResponseCode = StatusCodes.Status500InternalServerError,
                ResponseMessage = $"Employer with SsrNumber {paymentRequestDto.SsrNumber} does not exist."
            };
        }
    }
}