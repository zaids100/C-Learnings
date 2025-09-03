using System.Collections.Generic;

class Pair
{
    public string first;
    public int second;

    public Pair(string first,int second) { 
        this.first = first; this.second = second;
    }
}

class ListClass
{   
    public void Run()
    {   
        
        List<(string name, int score)> l4 = new List<(string, int score)>();
        List<int> l3 = new List<int>(new int[5]);
        List<Pair> l2 = new List<Pair>();
        List<int> l = new List<int>();
        l.Add(1);
        l.Add(2);
        l.Add(3);

        l2.Add(new Pair("ZAID",1));

        l.Remove(2); // remove the first instance of 2 from list

        int size = l.Count;

        // traversing the list
        for(int i=0;i<size;i++)
        {
            Console.WriteLine(l[i]);
        }

        Console.WriteLine(l2[0].first + "-->" + l2[0].second);
        Console.WriteLine(l3[0]);

        l.Sort();
        l2.Sort((a, b) => a.second.CompareTo(b.second)); // sort with custom comparator

        foreach (var obj in l2) {
            Console.WriteLine(obj.first + obj.second);
        }

        for (int i = 0; i < size; i++)
        {
            Console.WriteLine(l[i]);
        }

        Console.ReadLine();
    }
}