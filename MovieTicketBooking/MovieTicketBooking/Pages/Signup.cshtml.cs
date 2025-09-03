using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using MovieTicketBooking.Models;
using MovieTicketBooking.Repository;

namespace MovieTicketBooking.Pages
{
    public class SignupModel : PageModel
    {
        private readonly ICustomerService _customerService;

        public SignupModel(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [BindProperty]
        [Required(ErrorMessage = "User ID is required.")]
        public string? UserId { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Username is required.")]
        public string? Username { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid email format.")]
        public string? Email { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        public string Message { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            
            if (!ModelState.IsValid)
            {
                Message = "Please fill all required fields correctly.";
                return Page();
            }

            var customer = new Customer
            {
                UserId = UserId!,
                Username = Username!,
                Email = Email!,
                Password = Password!
            };

            bool result = await _customerService.SignupAsync(customer);

            if (result)
            {
                Message = "Signup successful! Please login.";
                return RedirectToPage("/Login");
            }
            else
            {
                Message = "Signup failed (user may already exist).";
                return Page();
            }
        }
    }
}
