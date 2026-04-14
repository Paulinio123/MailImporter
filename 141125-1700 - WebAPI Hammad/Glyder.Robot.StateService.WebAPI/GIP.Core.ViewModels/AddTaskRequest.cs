using System;

namespace GIP.Core.ViewModels
{
    public class AddTaskRequest
    {
        public byte[] PDF { get; set; }

        public string FileName { get; set; }

        public int ProcessID { get; set; }

        public Guid CustomerID { get; set; }

        public string Name { get; set; }

        public string IBAN { get; set; }

        public string VAT { get; set; }

        public string PORegex { get; set; }

        public string ProjectNrRegex { get; set; }

        public string ContractNrRegex { get; set; }

        public string CustomRegex1 { get; set; }

        public string CustomRegex2 { get; set; }

        public string CustomRegex3 { get; set; }

        public string Administration { get; set; }

        public string EmailAddress { get; set; }

        public bool IsActive { get; set; }

        public bool IsLive { get; set; }

        public string FileHash { get; set; }

        public string CustomerSpecific { get; set; }

        public bool CreateCustomXml { get; set; }

        public string SenderMailAddress { get; set; }
    }
}
