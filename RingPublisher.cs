using System;
namespace Rg
{
    public class RingPublisher
    {
        public event EventHandler RingEvent;

        public void Ring(){
            Console.WriteLine("Phone is Ringing");
            RingEvent?.Invoke(this, EventArgs.Empty);
        }
    }

    public class RingListener
    {
        public void Listen(Object sender, EventArgs e){
            Console.WriteLine("Wow, My phone can now ring");
        }
    }
}