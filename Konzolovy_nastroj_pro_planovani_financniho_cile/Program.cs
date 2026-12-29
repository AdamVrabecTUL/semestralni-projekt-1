using System;
using System.Globalization;
using System.Text;

namespace GoalBudgetSim
{
    internal class Program
    {
        private const int MonthsInYear = 12;

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            decimal initialBalance = 0m;
            decimal monthlyContribution = 5000m;
            decimal annualInterestRatePercent = 3.0m;
            decimal goalAmount = 300000m;
            int years = 5;

            decimal[,] adjustments = new decimal[years, MonthsInYear];
            decimal[,] balances = new decimal[years, MonthsInYear];
            bool hasSimulated = false;

            
        }

            

        private static void PrintMenu(
            decimal initialBalance,
            decimal monthlyContribution,
            decimal interestRate,
            decimal goalAmount,
            int years,
            bool hasSimulated)
        {
            Console.WriteLine("=== GoalBudgetSim - Simulátor cílového spoření ===");
            Console.WriteLine($"Start: {initialBalance:N0} Kč | Vklad/měs.: {monthlyContribution:N0} Kč | Úrok: {interestRate:N2}% p.a.");
            Console.WriteLine($"Cíl: {goalAmount:N0} Kč | Horizont: {years} let | Stav: {(hasSimulated ? "spoštěno" : "čeká na výpočet")}");
            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine("1 - Nastavit parametry spoření a horizont");
            Console.WriteLine("2 - Přidat/upravit jednorázový příjem nebo výdaj");
            Console.WriteLine("3 - Spustit simulaci");
            Console.WriteLine("4 - Zobrazit tabulku zůstatků (2D pole)");
            Console.WriteLine("5 - Zobrazit souhrn a měsíc dosažení cíle");
            Console.WriteLine("6 - Vymazat mimořádné položky");
            Console.WriteLine("0 - Ukončit program");
        }
    }

}