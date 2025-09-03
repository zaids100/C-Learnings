namespace NonGenericCollections
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            // ------------------ ArrayList ------------------
            Console.WriteLine("ArrayList Example:");
            ArrayList arrayList = new ArrayList();
            arrayList.Add(10);
            arrayList.Add("Hello");
            arrayList.Add(true);

            foreach (var item in arrayList)
            {
                Console.WriteLine(item);
            }
            arrayList.Remove("Hello"); // remove by value
            Console.WriteLine("After removal:");
            foreach (var item in arrayList) Console.WriteLine(item);
            Console.WriteLine();

            // ------------------ Hashtable ------------------
            Console.WriteLine("Hashtable Example:");
            Hashtable ht = new Hashtable();
            ht["Id"] = 101;
            ht["Name"] = "Zaid";
            ht["Active"] = true;

            foreach (DictionaryEntry entry in ht)
            {
                Console.WriteLine($"{entry.Key} : {entry.Value}");
            }
            ht.Remove("Active"); // remove key
            Console.WriteLine("After removal:");
            foreach (DictionaryEntry entry in ht) Console.WriteLine($"{entry.Key} : {entry.Value}");
            Console.WriteLine();

            // ------------------ SortedList ------------------
            Console.WriteLine("SortedList Example:");
            SortedList sl = new SortedList();
            sl["z"] = 100;
            sl["a"] = 200;
            sl["m"] = 300; // keys auto sorted

            foreach (DictionaryEntry entry in sl)
            {
                Console.WriteLine($"{entry.Key} : {entry.Value}");
            }
            sl.Remove("m");
            Console.WriteLine("After removal:");
            foreach (DictionaryEntry entry in sl) Console.WriteLine($"{entry.Key} : {entry.Value}");
            Console.WriteLine();

            // ------------------ Stack ------------------
            Console.WriteLine("Stack Example (LIFO):");
            Stack stack = new Stack();
            stack.Push(1);
            stack.Push(2);
            stack.Push(3);

            Console.WriteLine("Pop: " + stack.Pop()); // removes 3
            Console.WriteLine("Peek: " + stack.Peek()); // shows 2
            Console.WriteLine("Remaining:");
            foreach (var item in stack) Console.WriteLine(item);
            Console.WriteLine();

            // ------------------ Queue ------------------
            Console.WriteLine("Queue Example (FIFO):");
            Queue q = new Queue();
            q.Enqueue("first");
            q.Enqueue("second");
            q.Enqueue("third");

            Console.WriteLine("Dequeue: " + q.Dequeue()); // removes "first"
            Console.WriteLine("Peek: " + q.Peek()); // shows "second"
            Console.WriteLine("Remaining:");
            foreach (var item in q) Console.WriteLine(item);
            Console.WriteLine();

        }
    }

}