using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MovieTicketBooking.Repository;

namespace MovieTicketBooking.Pages
{
    public class LoginModel : PageModel
    {
        private readonly ICustomerService _customerService;

        public LoginModel(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Message = "Please enter valid credentials.";
                return Page();
            }

            var user = await _customerService.LoginAsync(Email, Password);

            if (user != null)
            {
                Message = $"Welcome, {user.Username}!";
                return RedirectToPage("/Movie");
            }
            else
            {
                Message = "Invalid email or password.";
                return Page();
            }
        }
    }
}
