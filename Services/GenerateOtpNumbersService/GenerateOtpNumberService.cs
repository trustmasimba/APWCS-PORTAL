using System;

namespace Portal.Services.GenerateOtpNumbersService
{
	public class GenerateOtpNumberService : IGenerateOtpNumberService
	{
		public string GenerateOtpNumber()
		{
			return new Random().Next(0, 1000000).ToString("D6");
		}
	}
}