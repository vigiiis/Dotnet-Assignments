
using System;
using hospital;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the hospital");

        Patient p = new Patient(1, 1, 2);

        Patient p1 = new Patient(2, 8, 1);
        Console.WriteLine("The bill of patient is {0:0.00}", p.getBill());
        Console.WriteLine("Patient ID = {0}", p.PatientId);
        Console.WriteLine("Days = {0}", p.Days);
        Console.WriteLine("Bed type = {0}", p.BedType);

        Console.WriteLine();

        Console.WriteLine("The bill of patient is {0:0.00}", p1.getBill());
        Console.WriteLine("Patient ID = {0}", p1.PatientId);
        Console.WriteLine("Days = {0}", p1.Days);
        Console.WriteLine("Bed type = {0}", p1.BedType);
    }
}
