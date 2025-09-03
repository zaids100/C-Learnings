namespace Delegates
{
    public delegate void PaymentHandler(double amount);

    class PaymentProcessor
    {
        public void PaymentByUpi(double amount)
        {
            Console.WriteLine("Payment of " + amount + " made using UPI.");
        }

        public void PaymentByCard(double amount)
        {
            Console.WriteLine("Payment of " + amount + " made using Card.");
        }

        public void PaymentByCash(double amount)
        {
            Console.WriteLine("Payment of " + amount + " made using Cash.");
        }

    }

    class Notifier
    {
        public void SendEmail(double amount)
        {
            Console.WriteLine("Email sent to customer for payment of " + amount + ".");
        }

        public void SendSMS(double amount)
        {
            Console.WriteLine("SMS sent to customer for payment of " + amount + ".");
        }


    }

    class Program
    {
        public static void Main(string[] args)
        {
            // Multicast delegates
            PaymentProcessor PaymntProc = new PaymentProcessor();
            Notifier notifier = new Notifier();


            // Delegate for UPI payment 
            PaymentHandler upiPayment = new PaymentHandler(PaymntProc.PaymentByUpi);
            upiPayment += notifier.SendEmail;
            upiPayment += notifier.SendSMS;


            // Delegate for Card payment
            PaymentHandler cardPayment = new PaymentHandler(PaymntProc.PaymentByCard);
            cardPayment += notifier.SendEmail;
            cardPayment += notifier.SendSMS;


            // Delegate for Cash payment
            PaymentHandler cashPayment = new PaymentHandler(PaymntProc.PaymentByCash);
            cashPayment += notifier.SendEmail;
            cashPayment += notifier.SendSMS;


            upiPayment(1000);
            cardPayment(2000);
            cashPayment(3000);
        }

    }

}