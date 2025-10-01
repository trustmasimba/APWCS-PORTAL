using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portal.Contributions.Models
{
    public class AttachmentDto
    {
       public string FileNameWithoutExtension { get; set; }
       public byte[] FileContent { get; set; }
       public string FileExtension { get; set; }
    }
}
