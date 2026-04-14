namespace GIP.Core.ViewModels.Dto.Request
{
    public class UpdateCompanyRequest
    {
        public string Email { get; set; }
        public string CompanyName { get; set; }
        /// <summary>Optional. If provided, the customer's password is updated.</summary>
        public string NewPassword { get; set; }
    }
}
