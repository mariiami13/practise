class Program
{
    static void Main()
    {
        Console.WriteLine(UniqueFract());

        Console.WriteLine(MaxOccur("Computer Science"));


        Console.WriteLine(Sorting("Re4r"));

    }

    static double UniqueFract()
    {
        double sum = 0;

        for (int a = 1; a <= 9; a++)      
        {
            for (int b = a + 1; b <= 9; b++) 
            {
                bool reducible = false;

                for (int i = 2; i <= a; i++)
                {
                    if (a % i == 0 && b % i == 0)
                    {
                        reducible = true;
                        break;
                    }
                }

                if (!reducible)
                {
                    sum += (double)a / b;
                }
            }
        }

        return sum;
    }


    public static string MaxOccur(string text)
    {
        Dictionary<char, int> counts = new Dictionary<char, int>();

        foreach (char c in text)
        {
            if (c == ' ') continue; 

            if (counts.ContainsKey(c))
                counts[c]++;
            else
                counts[c] = 1;
        }

        int max = counts.Values.Max();

        if (max == 1)
            return "გამეორება არ არის";

        var result = counts
       .Where(x => x.Value == max)
      .Select(x => x.Key.ToString());

        return string.Join(", ", result);
    }




    static string Sorting(string text)
    {
        char[] arr = text.ToCharArray();
        Array.Sort(arr);

        return new string(arr);
    }


}