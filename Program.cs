using System;
using System.Text;
class Program
{
    static void Main(string[] args)
    {
        string gen = "AAAAAAAATATTTCGCTTTTCAAAAATTGTCAGATGAGAGAAAAAATAAAA";
        string koding = AlgorithmGen(gen);
        string dekoding = DekodingGen(koding);

        Console.WriteLine("Фрагмент гена мухи:    " + gen);
        Console.WriteLine("закодированный ген:  " + koding);
        Console.WriteLine("раскодированный ген мухи: " + dekoding);
        Console.WriteLine(koding + "-" + gen);
        Console.WriteLine("Удаленный символ А: " + Delite(koding));
    }
    static string AlgorithmGen(string gen)
    {
        if (string.IsNullOrEmpty(gen))
            return "";
        StringBuilder pr = new StringBuilder();
        int count = 1;
        for (int i = 1; i <= gen.Length; i++)
        {
            if (i < gen.Length && gen[i] == gen[i - 1])
            {
                count++;
            }
            else
            {
                if (count >= 3)
                {
                    pr.Append(count);
                    pr.Append(gen[i - 1]);
                }
                else
                {
                    pr.Append(gen[i - 1], count);
                }
                count = 1;
            }
        }
        return pr.ToString();
    }
    static string DekodingGen(string koding)
    {
        if (string.IsNullOrEmpty(koding))
            return "";
        StringBuilder result = new StringBuilder();
        int count = 1;
        int i = 0;
        while (i < koding.Length)
        {
            if (char.IsDigit(koding[i]))
            {
                count = int.Parse(koding[i].ToString());
            }
            else
            {
                result.Append(new string(koding[i], count));
                count = 1;
            }
            i++;
        }
        return result.ToString();
    }
    static string Delite(string input) {
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < input.Length; i++)
        {
            if (input[i] != 'A')
            {
                result.Append(input[i]);
            }
        }
        return result.ToString();
}
}


