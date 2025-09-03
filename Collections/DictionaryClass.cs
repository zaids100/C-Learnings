class DictionaryClass
{
    public void Run()
    {
        var dict = new Dictionary<int, List<int>>();
        var dict2 = new Dictionary<int, int>();

        dict[1] = new List<int> { 1, 2, 3, 4, 5 };
        dict[2] = new List<int> { 6, 7, 8, 9, 10 };

        dict2[1] = dict2.ContainsKey(1) ? dict2[1] + 1 : 1;
        dict2[2] = 10;

        Console.WriteLine(dict.Count);

        if (dict.ContainsKey(1))
        {
            for (int i = 0; i < dict[1].Count; i++)
            {
                Console.WriteLine(dict[1][i]);
            }
        }

        if (dict.Equals(dict2)){ 
            Console.WriteLine("Dictionaries are equal");
        }
        else
        {
            Console.WriteLine("Dictionaries are not equal");
        }

        Console.WriteLine(dict2.Count()); 
    }
}
