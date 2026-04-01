using System;
using System.Reflection.Metadata.Ecma335;
public class PemrosesData {
    public T DapatkanNilaiTerbesar<T>(T nilai1, T nilai2, T nilai3)
    {
        Console.WriteLine("Nilai 1 :" + nilai1);
        Console.WriteLine("Nilai 2 :" + nilai2);    
        Console.WriteLine("Nilai 3 :" + nilai3);

        dynamic arr = nilai1;

        if (nilai1 > arr)
        {
            arr = nilai1;
        }
        if (nilai2 > arr)
        {
            arr = nilai2;
        }
        if (nilai3 > arr)
        {
            arr = nilai3;
        }

        Console.WriteLine("Nilai terbesar adalah :" + arr);
        return arr;
    } 
}

class Program
{
    private static void Main(string[] args)
    {
        PemrosesData pemroses = new PemrosesData();
        double max = pemroses.DapatkanNilaiTerbesar(10.0,20.0,30.0);
    }
}