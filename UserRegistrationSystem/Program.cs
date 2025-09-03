namespace UserRegistrationSystem
{
    class Program
    {
        public static void Main()
        {
            var registrationService = new UserRegistrationService();
            try
            {
                registrationService.Register("Zaid Shaikh", "Zaid@example.com", "StrongP@ss1");

                registrationService.Register("Azara Tamboli", "azara@example.com", "AnotherP@ss1");

                registrationService.Register("Rohan Raut", "Rohan@example.com", "pass123");
                
                registrationService.Register("Gangaprasad Pawale", "john@example.com", "Pass@123");
            }
            catch (RegistrationException ex)
            {
                Console.WriteLine($"Registration failed: {ex.Message}");
            }

        }
    }
}
