using NPOI.Util;
using System;

namespace Portal.Contributions.Dtos
{
    public class ContibutionUploadHistory
    {
        public int Uploadseq { get; set; }
        public long EmployerBP { get; set; }
        public string SSRNumber { get; set; } 
        public string Period { get; set; } 
        public DateTime DateUploaded { get; set; } 
        public string UploadStatus { get; set; }
        public string UploadComment { get; set; }
        public int NumberOfRows { get; set; }
        public string Username { get; set; }
    }
}
