using System;
using System.Diagnostics;

class Car
{
    public string Model { get; set; }
    public int Year { get; set; }

    public Car(string model, int year)
    {
        Model = model;
        Year = year;
    }
}

class MemoryAllocator
{
    private Car[] cars;

    public MemoryAllocator(int size)
    {
        cars = new Car[size];
        for (int i = 0; i < size; i++)
        {
            cars[i] = new Car("Audi", 2020);
        }
    }

    public void SimulateMemoryLoad(int iterations)
    {
        for (int i = 0; i < iterations; i++)
        {
            Car temp = new Car("BMW", 2000);
        }
    }

    public void PrintGeneration()
    {
        Console.WriteLine(GC.GetGeneration(cars[0]));
    }

    public void ForceGC()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
    }
}

class Program
{
    static void Main()
    {
        Stopwatch sw = Stopwatch.StartNew();

        MemoryAllocator allocator = new MemoryAllocator(1_000_000);

        allocator.PrintGeneration();

        allocator.SimulateMemoryLoad(500_000);

        Console.WriteLine(GC.GetTotalMemory(false));

        allocator.ForceGC();

        allocator.PrintGeneration();

        Console.WriteLine(GC.GetTotalMemory(true));

        sw.Stop();
        Console.WriteLine(sw.ElapsedMilliseconds);
    }
}