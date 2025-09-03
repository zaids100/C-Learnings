namespace Arrays {
    internal class Program {
        public static void Main()
        {
            // fixed size declaration
            int[] arr = new int[10]; // all will be initialized with zero 
            int[] arr2 = { 1, 33, 3, 4, 5, 6, 7 };

            for (int i = 0; i < arr2.Length; i++)
            {
                Console.WriteLine(arr2[i]);
            }

            // 2d array
            int[,] arr3 = new int[2, 3];  // means 2 rows and three columns initialized with 0
            int[,] arr4 = { { 1, 1 }, { 2, 2 }, { 3, 3 } };

            int rows = arr3.GetLength(0);
            int cols = arr3.GetLength(1);

            for (int i=0;i<rows;i++) {
                for (int j=0;j<cols;j++)
                {
                    Console.WriteLine(arr3[i,j]);
                }
            }

            Console.ReadLine();
        }
    }
}