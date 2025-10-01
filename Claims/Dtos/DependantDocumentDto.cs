// using System;
//
// namespace NssaEmployeeService.DependantDocuments.Dtos
// {
//     /// <summary>
//     /// Dependant Document Request object
//     /// </summary>
//     public class DependantDocumentDto
//     {   
//         /// <summary>
//         /// Dependant Ssn
//         /// </summary>
//         public string SsnNumber { get; set; }
//         
//         /// <summary>
//         /// Boolean value that shows if document is deleted or not.
//         /// </summary>
//         public string Deleted { get; set; }
//         
//         /// <summary>
//         /// Dependant's BusinessPartnerNumber
//         /// </summary>
//         public long BusinessPartnerNumber { get; set; }
//         
//         /// <summary>
//         /// Name of the dependant's document name.
//         /// </summary>
//         public string FileName { get; set; }
//         
//         /// <summary>
//         /// Username of the user that is logged in.
//         /// </summary>
//         public string Username { get; set; }
//         
//         /// <summary>
//         /// Reference
//         /// </summary>
//         public string Reference { get; set; }
//         
//         /// <summary>
//         /// If document was deleted who deleted it.
//         /// </summary>
//         public string DeletedBy { get; set; }
//         
//         /// <summary>
//         /// Name of the user who verified the document after it has been save.
//         /// </summary>
//         public string VerifiedBy { get; set; }
//         
//         /// <summary>
//         /// Region code
//         /// </summary>
//         public string RegionCode { get; set; }
//         
//         /// <summary>
//         /// File content as binary data
//         /// </summary>
//         public byte[] FileContent { get; set; }
//         
//         /// <summary>
//         /// Type of uploaded document.
//         /// </summary>
//         public string DocumentType { get; set; }
//         
//         /// <summary>
//         /// Name of the uploaded document
//         /// </summary>
//         public string DocumentName { get; set; }
//         
//         /// <summary>
//         /// Source module
//         /// </summary>
//         public string SourceModule { get; set; }
//         
//         /// <summary>
//         /// Extension of the uploaded document
//         /// </summary>
//         public string FileExtension { get; set; }
//         
//         /// <summary>
//         /// Document's extra notes
//         /// </summary>
//         public string DocumentNotes { get; set; }
//         
//         /// <summary>
//         /// If document was deleted this field contains the date when document was deleted.
//         /// </summary>
//         public DateTime? DateDeleted { get; set; }
//         
//         /// <summary>
//         /// The date when the document was uploaded.
//         /// </summary>
//         public DateTime? DateUploaded { get; set; }
//         
//         /// <summary>
//         /// The date when the document was verified.
//         /// </summary>
//         public DateTime? DateVerified { get; set; }
//         
//         /// <summary>
//         /// Cancellation reason
//         /// </summary>
//         public string CancellationReason { get; set; }
//     }
// }