using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(EsAnagrama("amor", "roma")); 
        Console.WriteLine(EsAnagrama("rota", "otra")); 
        Console.WriteLine(EsAnagrama("otra", "otra")); 
    }

    static bool EsAnagrama(string A, string B)
    {
        A = A.Replace(" ", "").ToLower();
        B = B.Replace(" ", "").ToLower();

        if (A == B)
            return false;

        if (A.Length != B.Length)
            return false;

        char[] ArrayA = A.ToCharArray();
        char[] ArrayB = B.ToCharArray();

        Array.Sort(ArrayA);
        Array.Sort(ArrayB);

        for (int i = 0; i < ArrayA.Length; i++)
        {
            if (ArrayA[i] != ArrayB[i])
                return false;
        }

        return true;
    }
}