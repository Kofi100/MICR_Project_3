using System.ComponentModel.DataAnnotations;
//temporal addition
namespace WebUI.Models
{
    public class CustomerRequestViewModel
    {
        [Required(ErrorMessage = "Account number is required")]
        [Display(Name = "Account Number")]
        public string? AccountNumber { get; set; }

        [Required(ErrorMessage = "Account name is required")]

		public string? AccountName { get; set; }

        [Required]
        public string? AccountBranchName { get; set; }

        public string? ModifiedAccountName { get; set; }
        public string? ModifiedAccountName2 { get; set; }

        [Required(ErrorMessage = "Please select a book type")]
        public string?  BookType { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "Copies must be between 1 and 100")]
        public int NumberOfCopies { get; set; }

        [Required]
        [Range(1, 1000, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }
    }
}