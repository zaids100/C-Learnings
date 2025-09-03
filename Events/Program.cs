namespace Events
{
    class Publisher
    { 
        public delegate void Notify();  // delegate declaration
        public event Notify OnNotify;    // event declaration

        public void RaiseEvent()
        {
            if (OnNotify != null)
            {
                OnNotify();  // raise the event
            }
        }
    }

    class Subscriber
    {
        public void Subscribe(Publisher publisher)
        {
            publisher.OnNotify += NotifyHandler;  // subscribe to the event
        }

        private void NotifyHandler()
        {
            Console.WriteLine("Event received!");
        }
    }
    class Program
    {
        public static void Main(string[] args)
        {
            Publisher publisher = new Publisher();
            Subscriber subscriber = new Subscriber();

            subscriber.Subscribe(publisher);  // subscribe to the event

            publisher.RaiseEvent();  // raise the event
        }
    }

}