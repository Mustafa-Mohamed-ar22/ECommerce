using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using ECommerce.Core.Enums;

namespace ECommerce.MVC.ViewModels
{
    public class RegisterViewModel
    {
        public int Id { get; set; }
        [Required]
        [Remote(action: "CheckChars", controller: "Remote", ErrorMessage = "Can't have Charchters")]
        public string FullName { get; set; }
        [Required]
        [Remote(action: "checkAge", controller: "Remote", ErrorMessage = "Must be > 0")]
        public int Age { get; set; }
        public List<SelectListItem>? GenderList { get; set; }
        [Required(ErrorMessage = "Gender is Required")]
        [Remote(action: "CheckNoGender", controller: "Remote", ErrorMessage = "Please Select Danger")]
        public Gender Gender { get; set; }
        [Remote(action: "checkValid2", controller: "Remote", ErrorMessage = "Phone Can't have Charchters and must be 11 digits and must be unique")]
        public string Phone { get; set; }
        [Required]
        [Remote(action: "IsUnique", controller: "Remote", ErrorMessage = "UserName Already has been Taken !!!")]
        public string UserName { get; set; }
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [Required]
        public string FullAddress { get; set; }
    }
}
