using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Portal.Services.Documents.PrepareViewDocumentsService.Models
{
    public class ActivityLog
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        public DateTime ActivityTime { get; set; }
        public string ActivityDescription { get; set; }
        public string User { get; set; }
        public string HostMachine { get; set; }
    }
}