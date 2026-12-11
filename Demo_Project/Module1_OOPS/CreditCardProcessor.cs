
namespace Module1_OOPS
{
    public class CreditCardProcessor : PaymentProcessor
    {
        public CreditCardProcessor(decimal amount)
            : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("Credit Card Payment Processing...");
            Console.WriteLine("Card Authorization Successful!");
        }
    }
}
