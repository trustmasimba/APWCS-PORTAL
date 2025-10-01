using Microsoft.EntityFrameworkCore.Scaffolding.Metadata;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Models
{
    public class P4
    {
        public string SSRNumber { get; set; }
        public string WorksNumber { get; set; }
        public string SSNNumber { get; set; }
        public string PersonBP { get; set; }
        public string NationalIDNumber { get; set; }
        public string Period { get; set; }
        public string BirthDate { get; set; }
        public string Surname { get; set; }
        public string FirstName { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string NPSInsurableEarnings { get; set; }   
        public string NPSContributions { get; set; }
        public string BasicWCIF { get; set; }
        public string ActualInsurableEarnings { get; set; }
        public string InsurableEarningsVariance { get; set; } //*
        public string ActualContribution { get; set; } //*
        public string NPSContributionVariance { get; set; } //* 
        public string IsOK { get; set; }
        public string ErrMsg { get; set; }
        public string BatchNo { get; set; }
        public string SourceDoc { get; set; }
        public string Currency { get; set; }
        public string Rate { get; set; }

    }
}
