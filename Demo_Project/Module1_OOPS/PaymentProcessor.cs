
namespace Module1_OOPS
{
    public abstract class PaymentProcessor
    {
        protected decimal Amount { get; set; }

        public PaymentProcessor(decimal amount)
        {
            Amount = amount;
        }

        public abstract void ProcessPayment();

        public void PrintReceipt()
        {
            Console.WriteLine($"Payment Receipt: Amount = {Amount}");
        }
    }
}
