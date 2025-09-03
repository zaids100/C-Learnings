class StackClass
{ 
    public void Run()
    {
        var St =new Stack<string>();
        St.Push("First");
        St.Push("Second");
        St.Push("Third");

        St.Pop();

        while (St.Count > 0)
        {
            Console.WriteLine(St.Pop());
        }
    }

}