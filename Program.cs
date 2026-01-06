namespace b3RashadBadalzade
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] input = Console.ReadLine().Split(' ');
            int T = int.Parse(input[0]);
            int S = int.Parse(input[1]);

            
            int[][] trains = new int[T][];
            for (int i = 0; i < T; i++)
            {
                trains[i] = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);
            }

            
            int[] result = new int[S];
            for (int j = 0; j < S; j++)
            {
                bool allStop = true;
                for (int i = 0; i < T; i++)
                {
                    if (trains[i][j] == 0)
                    {
                        allStop = false;
                        break;
                    }
                }
                result[j] = allStop ? 1 : 0;
            }

            Console.WriteLine(string.Join(" ", result));
        }
    }
}

