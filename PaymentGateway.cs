using System;
namespace Pay
{
    public delegate void MyDelegate(string message);

    public interface IPaymentGateway<T> where T : struct
    {
        public T ProcessPayment();
    }

    public sealed class PaypalGateway : IPaymentGateway<decimal>
    {
        private readonly decimal amount;
        private readonly decimal cost;
        private readonly decimal charges = 2.0m;

        public PaypalGateway(decimal amount, decimal cost){
            this.amount = amount;
            this.cost = cost;
        }

        public decimal ProcessPayment(){
            //for paypal let's debit cost and charges from amount
            //let's make charges to be 2
            decimal totalCost = this.cost + this.charges;
            decimal balance = amount - totalCost;
            decimal amountPaid = totalCost;
            return totalCost;
        }

        public void Sing(string msg){
            Console.WriteLine($"I am singing {msg}");
        }

        public void Read(string msg){
            Console.WriteLine($"I am reading {msg}");
        }
    }
    

    public class NewGateway : IPaymentGateway<decimal>
    {
        private PaypalGateway _paypalGateway;
        public NewGateway(PaypalGateway paypalGateway){
            _paypalGateway = paypalGateway;
        }

        public decimal ProcessPayment(){
            decimal x = 500.0m;
            return x;
        }

        public void Shown(){
            Console.WriteLine(_paypalGateway.ProcessPayment());
        }
    }
}