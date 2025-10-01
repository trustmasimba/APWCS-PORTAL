using Portal.EventLog.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Convertors
{
    public class PeriodToDateConvertor : IPeriodToDateConvertor
    {
        public DateTime ConvertToDate(string period, string EndorStart)
        {
            try
            {
                string[] periodArray = period.Split(" ");
                DateTime myDate = new DateTime(Convert.ToInt32(periodArray[1]), GetMonthNumber(periodArray[0]), 01);
                if (EndorStart.Equals("end"))
                {
                    int lastDayOfMonth = DateTime.DaysInMonth(myDate.Year, myDate.Month);
                    return new DateTime(myDate.Year, myDate.Month, lastDayOfMonth);
                }
                else
                {
                    return new DateTime(myDate.Year, myDate.Month, 1);
                }
            }
            catch
            {
                return new DateTime(1900, 12, 31);
            }
        }

        private int GetMonthNumber(string MonthName)
        {
            switch (MonthName)
            {
                case "Jan":
                    return 1;
                case "Feb":
                    return 2;
                case "Mar":
                    return 3;
                case "Apr":
                    return 4;
                case "May":
                    return 5;
                case "Jun":
                    return 6;
                case "Jul":
                    return 7;
                case "Aug":
                    return 8;
                case "Sep":
                    return 9;
                case "Oct":
                    return 10;
                case "Nov":
                    return 11;
                case "Dec":
                    return 12;
                default:
                    return 1;
            }
        }
    }
}
