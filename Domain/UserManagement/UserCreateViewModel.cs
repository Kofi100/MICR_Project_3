//using System.Collections.Generic;
//using System.ComponentModel.DataAnnotations;
////using Microsoft.AspNetCore.Mvc.Rendering;

//namespace WebUI.Models.ViewModels
//{
//    public class UserCreateViewModel
//    {

//		//public object Id { get; internal set; }

//		[Required(ErrorMessage = "Full Name is required")]
//        [Display(Name = "Full Name")]
//        [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters")]
//        public string FullName { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Username is required")]
//        [Display(Name = "Username")]
//        [StringLength(50, ErrorMessage = "Username cannot exceed 50 characters")]
//        public string Username { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Bank is required")]
//        [Display(Name = "Bank")]
//        public int BankId { get; set; }
        
//        //public List<SelectListItem> Banks { get; set; } = new List<SelectListItem>();

//        [Required(ErrorMessage = "Branch is required")]
//        [Display(Name = "Branch")]
//        public int BranchId { get; set; }
        
//        //public List<SelectListItem> Branches { get; set; } = new List<SelectListItem>();

//        [Required(ErrorMessage = "Password is required")]
//        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long")]
//        [DataType(DataType.Password)]
//        [Display(Name = "Password")]
//        public string Password { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Please confirm password")]
//        [DataType(DataType.Password)]
//        [Display(Name = "Confirm Password")]
//        [Compare("Password", ErrorMessage = "Passwords do not match")]
//        public string ConfirmPassword { get; set; } = string.Empty;

//        [Required(ErrorMessage = "Email is required")]
//        [EmailAddress(ErrorMessage = "Invalid email address")]
//        [Display(Name = "Email")]
//        [StringLength(256, ErrorMessage = "Email cannot exceed 256 characters")]
//        public string Email { get; set; } = string.Empty;

//        // Single role selection
//        [Required(ErrorMessage = "Please select a role")]
//        [Display(Name = "Role")]
//        public int SelectedRoleId { get; set; }

//        public List<RoleViewModel> Roles { get; set; } = new List<RoleViewModel>();
     
//    }

//    public class RoleViewModel
//    {
//        public int Id { get; set; }
        
//        public string Name { get; set; } = string.Empty;
        
//        public bool IsSelected { get; set; }
//    }
//}
