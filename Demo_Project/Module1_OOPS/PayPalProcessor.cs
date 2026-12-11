
namespace Module1_OOPS
{
    public class PayPalProcessor : PaymentProcessor
    {
        public PayPalProcessor(decimal amount)
            : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("PayPal Payment Processing...");
            Console.WriteLine("PayPal Login Verification Successful!");
        }
    }
}
