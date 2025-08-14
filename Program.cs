using System;  // Needed for EventHandler and Console
// Removed `using Pay;` and `using Rg;` since they are not standard namespaces

namespace Pr
{
    // Rename class to something like OrderEventArgs to follow convention
    public class OrderProcessingEventArgs : EventArgs
    {
        public int Price { get; }
        public string Item { get; }

        public OrderProcessingEventArgs(int price, string item)
        {
            Price = price;
            Item = item;
        }
    }

    public class OrderProcessingPublisher
    {
        public event EventHandler<OrderProcessingEventArgs> PlaceOrder;

        // Method to raise the event (usually named OnPlaceOrder or similar)
        public void PublisherMethod(int price, string item)
        {
            Console.WriteLine($"The item is {item} and the price is {price}");
            PlaceOrder?.Invoke(this, new OrderProcessingEventArgs(price, item));
        }
    }

    public class OrderProcessingSubscriber1
    {
        public void SubscriberMethod(object sender, OrderProcessingEventArgs e)
        {
            Console.WriteLine($"Subscriber1: The item is {e.Item}");
        }
    }

    public class OrderProcessingSubscriber2
    {
        public void SubscriberMethod(object sender, OrderProcessingEventArgs e)
        {
            Console.WriteLine($"Subscriber2: The price is {e.Price}");
        }
    }


    public async Task<>

    public class Program
    {
        public static void Main(string[] args)
        {
            OrderProcessingPublisher op = new OrderProcessingPublisher();
            OrderProcessingSubscriber1 ops = new OrderProcessingSubscriber1();
            OrderProcessingSubscriber2 opss = new OrderProcessingSubscriber2();

            // Subscribe to the event
            op.PlaceOrder += ops.SubscriberMethod;
            op.PlaceOrder += opss.SubscriberMethod;

            // Raise the event by calling PublisherMethod
            op.PublisherMethod(200, "Laptop Macbook");
        }
    }
}
