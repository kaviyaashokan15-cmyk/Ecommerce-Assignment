
using Module1_OOPS;

List<PaymentProcessor> payments = new List<PaymentProcessor>
{
    new CreditCardProcessor(5000),
    new PayPalProcessor(3000)
};

foreach (PaymentProcessor payment in payments)
{
    payment.ProcessPayment();
    payment.PrintReceipt();

    Console.WriteLine("----------------------");
}
