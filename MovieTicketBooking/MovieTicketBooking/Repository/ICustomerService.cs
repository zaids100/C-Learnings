using MovieTicketBooking.Models;
namespace MovieTicketBooking.Repository
{
    public interface ICustomerService
    {
        Task<bool> SignupAsync(Customer cust);
        Task<Customer> LoginAsync(string email,string password);
    }
}
