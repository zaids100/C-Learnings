class QueueClass
{
    public void Run()
    {
        // ---------------- Queue ----------------
        var Q = new Queue<string>();
        var DQ = new LinkedList<int>(); // double ended queue (manual)

        Q.Enqueue("Zaid");
        Q.Enqueue("Rohan");
        Q.Enqueue("Ganga");
        Q.Enqueue("Azara");
        Q.Dequeue(); // removes "Zaid"

        foreach (string str in Q)
        {
            Console.WriteLine(str);
        }

        // ---------------- Min Heap (PriorityQueue) ----------------
        var MinHeap = new PriorityQueue<string, int>();
        MinHeap.Enqueue("Task B", 10); // smaller priority dequeues first
        MinHeap.Enqueue("Task A", 2);
        MinHeap.Enqueue("Task C", 3);

        Console.WriteLine("\nMin Heap:");
        while (MinHeap.Count > 0)
        {
            Console.WriteLine(MinHeap.Dequeue());
        }

        // ---------------- Max Heap (using SortedSet) ----------------
        var maxHeap = new SortedSet<(int score, int rank)>(
            Comparer<(int score, int rank)>.Create((x, y) =>
            {
                // Sort descending by score
                int cmp = y.score.CompareTo(x.score);

                // If same score, sort ascending by rank
                if (cmp == 0)
                {
                    return x.rank.CompareTo(y.rank);
                }

                return cmp;
            })
        );

        // Must insert tuples (score, rank)
        maxHeap.Add((2, 1));
        maxHeap.Add((3, 2));
        maxHeap.Add((4, 3));
        maxHeap.Add((4, 1)); // tie in score → rank decides

        Console.WriteLine("\nMax Heap (SortedSet):");
        foreach (var e in maxHeap)
        {
            Console.WriteLine($"Score: {e.score}, Rank: {e.rank}");
        }
    }
}
