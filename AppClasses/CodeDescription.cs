using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Portal.Models;
using Portal.SelectLists.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.AppClasses
{
    public class CodeDescription
    {
        private readonly AppDbContext _context;
        private IHttpContextAccessor _accessor;
        public CodeDescription(AppDbContext context, IHttpContextAccessor accessor)
        {
            _context = context;
            _accessor = accessor;
        }
        public string GetLoopDescription(string Option,string code)
        {
            string desc = string.Empty;
            switch (Option)
            {
                case "City":
                  City city = new City();
                  city  = _context.Cities.FromSqlRaw<City>("Select * from REG.tblCity where CityCode = '"+ code + "'").ToList().FirstOrDefault();
                    if (city != null)
                    {
                        desc = city.CityName;
                    }
                    break;
                case "Country":
                    Country country = new Country();
                    country = _context.Countries.FromSqlRaw<Country>("Select COUNTRY_ACODE As Code, COUNTRY_NAME As Description from REG.tblCountry where COUNTRY_ACODE = '" + code + "'").ToList().FirstOrDefault();
                    if (country != null)
                    {
                        desc = country.Description;
                    }
                    break;
                default:
                    desc = "";
                    break;
            }
            return desc;
        }
    }
}
