// Case Study 01 - Multithreading
// Updated: 2025-06-25
using System;
using System.IO;
using CalculatingFunctions;
using System.Threading;
using System;
using System.Text.Json;
using System.Diagnostics;

class Program
{
    const int dataLength = 10000000;
    static decimal[] data = new decimal[11000001];
    static decimal result = 0;
    static readonly CalClass CF = new();

    static int threadLimit = 10;
    static int threadLoop = 10000000; // Number of iterations for each thread
    static readonly object resultLock = new object();

    //Algorithm of CalClass.Calculate1()
    //{

    //    index = 0;
    //    while (index < 110000000)
    //    {
    //        decimal sum = 0;


    //        if ((int)data[index] % 2 == 0)
    //        {
    //            sum += (decimal)((double)data[index] * 0.002);
    //        }
    //        else if ((int)data[index] % 3 == 0)
    //        {
    //            sum += (decimal)((double)data[index] * 0.003);
    //        }
    //        else if ((int)data[index] % 5 == 0)
    //        {
    //            sum += (decimal)((double)data[index] * 0.005);
    //        }
    //        else if ((int)data[index] % 7 == 0)
    //        {
    //            sum += (decimal)((double)data[index] * 0.007);
    //        }
    //        else
    //        {
    //            sum += (decimal)((double)data[index] * 0.001);
    //        }


    //        if ((long)sum % 2 == 0)
    //        {
    //            result += sum * (decimal)0.00001;
    //        }
    //        else
    //        {
    //            result += (sum * (-1)) * (decimal)0.00001;
    //        }

    //        data[index] *= (decimal)0.1;
    //        index++;

    //    }
    //}

    private static void ThreadWork(decimal[] threadData)
    {
        CalClass CF = new CalClass();
        decimal threadTotal = 0;

        for (int i = 0; i < 30; i++)
        {
            for (int j = 0; j < threadData.Length; j++)
            {
                threadTotal += CF.Calculate1(ref threadData, ref j);
            }
        }

        lock (resultLock)
        {
            result += threadTotal;
        }
    }

    private static void LoadData()
    {
        // Console.WriteLine("Loading data...");
        FileStream fs = new("data.bin", FileMode.Open);
        BinaryReader br = new(fs);
        for (int i = 0; i < data.Length; i++)
        {
            float f = br.ReadSingle();
            data[i] = (decimal)(f * 36);
        }
        // Console.WriteLine("Data loaded successfully.\n\n");
    }

    public static void SpawnThreads(int threads)
    {

    }

    private static void Main(string[] args)
    {
        Stopwatch stLoad = new();
        Stopwatch stSlice = new();
        Stopwatch stCalc = new();

        Console.WriteLine("Loading Data...");
        stLoad.Start();
        LoadData();
        stLoad.Stop();
        Console.WriteLine($"Data loading finished in {stLoad.ElapsedMilliseconds} ms.");


        Console.WriteLine("Calculation start ...");


        Console.WriteLine("Slicing Data...");
        stSlice.Start();
        Thread[] threads = new Thread[threadLimit];
        int chunkSize = dataLength / threadLimit;
        var threadData = new decimal[threadLimit+1][];

        for (int i = 0; i < threadLimit; i++)
        {
            int start = i * chunkSize;
            int end = (i == threadLimit - 1) ? threadLoop : start + chunkSize - 1;

            threadData[i] = data[start..end];
        }
        stSlice.Stop();
        Console.WriteLine($"Data slicing finished in {stLoad.ElapsedMilliseconds} ms.");


        Console.WriteLine("Calculating...");
        stCalc.Start();
        for (int i = 0; i < threadLimit; i++)
        {
            threads[i] = new Thread(() => ThreadWork(threadData[i]));
            threads[i].Start();
        }
        foreach (var thread in threads)
        {
            thread.Join();
        }
        stCalc.Stop();

        string correctOutput = "715.5556661152230339999809352";
        string calculatedOutput = result.ToString("F25");

        Console.WriteLine($"Calculation finished in {stCalc.ElapsedMilliseconds} ms. Result: {calculatedOutput}");
        Console.WriteLine($"Same as expected output: {correctOutput == calculatedOutput}");
    }
}