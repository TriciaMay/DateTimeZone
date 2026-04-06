using System;
using System.Collections.Generic;

namespace TimeTrackingSystem
{
    // Abstract Class
    abstract class WorkHoursCalculator
    {
        public abstract double CalculateHours(DateTime timeIn, DateTime timeOut);
        public abstract string GetNote(double hoursWorked);
    }

    // Derived Class
    class TimeCalculator : WorkHoursCalculator
    {
        public override double CalculateHours(DateTime timeIn, DateTime timeOut)
        {
            return (timeOut - timeIn).TotalHours;
        }

        public override string GetNote(double hoursWorked)
        {
            if (hoursWorked == 9)
                return "";

            else if (hoursWorked < 9)
                return $"Early Out. Hours left: {9 - hoursWorked:F1} hours";

            else
                return $"Overtime. Hours extended: {hoursWorked - 9:F1} hours";
        }
    }

    // Encapsulation
    class EmployeeRecord
    {
        public int EmployeeNumber { get; set; }
        public string EmployeeName { get; set; }
        public string Location { get; set; }
        public DateTime TimeIn { get; set; }
        public DateTime TimeOut { get; set; }
        public double HoursWorked { get; set; }
        public string Note { get; set; }
    }

    class Program
    {
        static Dictionary<int, EmployeeRecord> records = new Dictionary<int, EmployeeRecord>();

        static void Main(string[] args)
        {
            Console.Write("Enter Employee Number: ");
            int empNum = int.Parse(Console.ReadLine());

            Console.Write("Enter Employee Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Location (Philippines / United States / India): ");
            string location = Console.ReadLine();

            TimeZoneInfo tz = GetTimeZone(location);
            DateTime timeIn = TimeZoneInfo.ConvertTime(DateTime.Now, tz);

            Console.WriteLine($"Time In Recorded: {timeIn}");

            Console.WriteLine("Press any key to Time Out...");
            Console.ReadKey();

            DateTime timeOut = TimeZoneInfo.ConvertTime(DateTime.Now, tz);

            TimeCalculator calc = new TimeCalculator();
            double hours = calc.CalculateHours(timeIn, timeOut);
            string note = calc.GetNote(hours);

            EmployeeRecord record = new EmployeeRecord
            {
                EmployeeNumber = empNum,
                EmployeeName = name,
                Location = location,
                TimeIn = timeIn,
                TimeOut = timeOut,
                HoursWorked = hours,
                Note = note
            };

            records[empNum] = record;

            DisplayRecord(record);
        }

        static TimeZoneInfo GetTimeZone(string location)
        {
            switch (location.ToLower())
            {
                case "philippines":
                    return TimeZoneInfo.FindSystemTimeZoneById("Singapore Standard Time");

                case "united states":
                    return TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");

                case "india":
                    return TimeZoneInfo.FindSystemTimeZoneById("India Standard Time");

                default:
                    throw new Exception("Invalid location");
            }
        }

        static void DisplayRecord(EmployeeRecord record)
        {
            Console.WriteLine("\n=== Employee Record ===");
            Console.WriteLine($"Employee #: {record.EmployeeNumber}");
            Console.WriteLine($"Name: {record.EmployeeName}");
            Console.WriteLine($"Location: {record.Location}");

            Console.WriteLine($"Time In: {record.TimeIn:MM/dd/yyyy hh:mm tt}");
            Console.WriteLine($"Time Out: {record.TimeOut:MM/dd/yyyy hh:mm tt}");

            Console.WriteLine($"Hours Worked: {record.HoursWorked:F2}");
            Console.WriteLine($"Note: {record.Note}");
        }
    }
}