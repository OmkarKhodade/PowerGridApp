using System.ComponentModel.DataAnnotations;

namespace PowerGridApp.Components.ViewModels
{
    public class RegisterViewModel
    {
        // --- ACCOUNT IDENTIFICATION ---

        [Required(ErrorMessage = "Full Legal Name is required.")]
        [Display(Name = "Legal Full Name")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "System Identity (Email) is required.")]
        [EmailAddress(ErrorMessage = "Invalid grid-compatible email format.")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact number is required.")]
        [Phone(ErrorMessage = "Invalid phone number format.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Please enter a valid 10-digit mobile number.")]
        [Display(Name = "Contact Number")]
        public string PhoneNo { get; set; } = string.Empty;


        // --- SECURITY KEYS ---

        [Required(ErrorMessage = "Access Key is required.")]
        [StringLength(40, MinimumLength = 8, ErrorMessage = "The {0} must be between {2} and {1} characters.")]
        [DataType(DataType.Password)]
        [Display(Name = "Create Access Key")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please verify your access key.")]
        [DataType(DataType.Password)]
        [Display(Name = "Verify Access Key")]
        [Compare("Password", ErrorMessage = "The security access keys do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;


        // --- SERVICE POINT ADDRESS ---

        [Required(ErrorMessage = "House Number is required.")]
        [Display(Name = "House #")]
        public string HouseNo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Street Address is required.")]
        [Display(Name = "Street / Colony")]
        public string AddressLine1 { get; set; } = string.Empty;

        [Required(ErrorMessage = "District is required.")]
        [Display(Name = "Administrative District")]
        public string District { get; set; } = string.Empty;

        [Required(ErrorMessage = "State is required.")]
        [Display(Name = "State")]
        public string State { get; set; } = string.Empty;

        [Required(ErrorMessage = "Country is required.")]
        [Display(Name = "Country")]
        public string Country { get; set; } = "India";

        [Required(ErrorMessage = "Postal Code is required.")]
        [RegularExpression(@"^\d{6}$", ErrorMessage = "Please enter a valid 6-digit Pincode.")]
        [Display(Name = "Postal Index Code")]
        public string PostalCode { get; set; } = string.Empty;
    }
}