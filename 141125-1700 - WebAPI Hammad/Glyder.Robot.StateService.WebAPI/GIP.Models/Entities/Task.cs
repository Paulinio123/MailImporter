using System;

namespace GIP.Core.DataModels.Entities
{
    public class Task : IEntity, ITenantEntity
    {
        public int Id { get; set; }

        public int TaskNumber { get; set; }

        public byte[] PDF { get; set; }

        public string FileName { get; set; }

        public string ClassificationID { get; set; }

        public string Name { get; set; }

        public int ProcessID { get; set; }

        public string IBAN { get; set; }

        public string VAT { get; set; }

        /// <summary>
        /// Purchase Order regex
        /// </summary>
        public string PORegex { get; set; }

        /// <summary>
        /// Project Number regex
        /// </summary>
        public string ProjectNrRegex { get; set; }

        /// <summary>
        /// Contract Number regex
        /// </summary>
        public string ContractNrRegex { get; set; }

        /// <summary>
        /// Custom regex 1
        /// </summary>
        public string CustomRegex1 { get; set; }

        /// <summary>
        /// Custom regex 2
        /// </summary>
        public string CustomRegex2 { get; set; }

        /// <summary>
        /// Custom regex 3
        /// </summary>
        public string CustomRegex3 { get; set; }

        public bool Text { get; set; }

        public bool OCR { get; set; }

        public bool Done { get; set; }

        public bool Success { get; set; }

        public bool Retrieved { get; set; }

        public DateTime? StartDateTime { get; set; }

        public DateTime? EndDateTime { get; set; }

        /// <summary>
        /// Public field for result xml. In case of errors some nodes will be left out.
        /// </summary>
        public string Xml { get; set; }

        public Guid CustomerID { get; set; }

        /// <summary>
        /// True if a configuration needs to be created using the editor, because no configuration was found.
        /// </summary>
        public bool RequiresConfig { get; set; }

        /// <summary>
        /// True if task was deleted through WebAPI, but is still needed to create a config. After creation of the config the task will then be deleted by the editor.
        /// </summary>
        public bool RemoveTask { get; set; }

        /// <summary>
        /// Optional: Administration that this document belongs to.
        /// </summary>
        public string Administration { get; set; }

        /// <summary>
        /// Optional: Email address of the sender of the pdf. 
        /// This is used for multiple things:
        /// - checking if an email address is listed as one that always supplies scanned documents (worker 99030)
        /// - finding the right config by IBAN (some companies use a factoring company, so there are multiple configs with the same IBAN)
        /// </summary>
        public string EmailAddress { get; set; }

        /// <summary>
        /// Required. Is the customer active or not?
        /// Not active means that the Robot will collect PDFs only for updating the library. No XML will be created with data from the PDF.
        /// </summary>
        public bool IsActive { get; set; }

        /// <summary>
        /// Required. Is the customer live (production) or not?
        /// </summary>
        public bool IsLive { get; set; }

        public int UserId { get; set; }

        /// <summary>
        /// Internal field for result xml, similar to field Xml.
        /// </summary>
        public string InternalXml { get; set; }

        /// <summary>
        /// Field for an MD5 hash of the file
        /// </summary>
        public string FileHash { get; set; }

        /// <summary>
        /// Node for customer specific fields (JSON-format)
        /// Note: this is not free text as data from this field will be actively used!
        /// </summary>
        public string CustomerSpecific { get; set; }

        /// <summary>
        /// Indicates if custom xml is desired. Set to false if regular robot xml is to be returned, or true if custom xml is to be returned.
        /// </summary>
        public bool CreateCustomXml { get; set; }

        /// <summary>
        /// If UseCustomXml is set to true, this field will be filled with the result.
        /// </summary>
        public string CustomXml { get; set; }

        /// <summary>
        /// Node for export info (JSON-format)
        /// Note: this is not free text as data from this field will be actively used!
        /// </summary>
        public string ExportInfo { get; set; }

        /// <summary>
        /// Key received from AI Recognition as a reference to a document being processed.
        /// Using the key, the status can be retrieved from the WebAPI, and (when ready) the data can be retrieved.
        /// </summary>
        public string AIKey { get; set; }

        /// <summary>
        /// Mail address of the sender
        /// </summary>
        public string SenderMailAddress { get; set; }
    }
}
