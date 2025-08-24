using System;

class Program
{
    // Step 1: Declare delegates
    public delegate int InvoiceCalculator(int tuition, int transport);
    public delegate void InvoicePrinter(int tuition, int transport, int total);

    // Step 2: Method to calculate invoice
    public static int CalculateTotal(int tuition, int transport)
    {
        return tuition + transport;
    }

    // Step 3a: Page 1 - Print actual invoice
    public static void PrintPage1(int tuition, int transport, int total)
    {
        Console.WriteLine("---- Invoice Page 1 ----");
        Console.WriteLine("Tuition Fees  : ₹" + tuition);
        Console.WriteLine("Transport Fees: ₹" + transport);
        Console.WriteLine("Total Invoice : ₹" + total);
        Console.WriteLine("------------------------");
    }

    // Step 3b: Page 2 - Deduct 100% tuition fees
    public static void PrintPage2(int tuition, int transport, int total)
    {
        int waivedTotal = total - tuition;
        Console.WriteLine("---- Invoice Page 2 ----");
        Console.WriteLine("Tuition Fees  : ₹" + tuition + " (100% waived)");
        Console.WriteLine("Transport Fees: ₹" + transport);
        Console.WriteLine("Total Invoice : ₹" + waivedTotal);
        Console.WriteLine("------------------------");
    }

    static void Main()
    {
        int tuitionFees = 20000;
        int transportFees = 5000;

        // Step 4: Use delegates
        InvoiceCalculator calc = CalculateTotal;
        int total = calc(tuitionFees, transportFees);

        // Assign different print methods
        InvoicePrinter print1 = PrintPage1;
        InvoicePrinter print2 = PrintPage2;

        // Print both versions
        print1(tuitionFees, transportFees, total);  // Page 1: Full invoice
        print2(tuitionFees, transportFees, total);  // Page 2: Deducted invoice
    }
}
