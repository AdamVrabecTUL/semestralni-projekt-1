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

            bool running = true;
            while (running)
            {
                PrintMenu(initialBalance, monthlyContribution, annualInterestRatePercent, goalAmount, years, hasSimulated);
                int choice = ReadIntInRange("Vyberte akci (0-6): ", 0, 6);

                Console.WriteLine();
                switch (choice)
                {
                    case 1:
                        initialBalance = ReadDecimalInRange("Počáteční zůstatek (Kč): ", -10_000_000m, 100_000_000m);
                        monthlyContribution = ReadDecimalInRange("Měsíční vklad (Kč): ", -1_000_000m, 10_000_000m);
                        annualInterestRatePercent = ReadDecimalInRange("Roční úroková sazba (%): ", -50m, 100m);
                        goalAmount = ReadDecimalInRange("Cílová částka (Kč): ", 0m, 1_000_000_000m);
                        years = ReadIntInRange("Počet let simulace (1-30): ", 1, 30);

                        adjustments = new decimal[years, MonthsInYear];
                        balances = new decimal[years, MonthsInYear];
                        hasSimulated = false;
                        WriteColored("Parametry uloženy. Nezapomeňte spustit simulaci.", ConsoleColor.Cyan);
                        break;

                    case 2:
                        int yearIndex = ReadIntInRange($"Rok (1-{years}): ", 1, years) - 1;
                        int monthIndex = ReadIntInRange("Měsíc (1-12): ", 1, MonthsInYear) - 1;
                        decimal delta = ReadDecimalInRange(
                            "Jednorázová úprava (+ příjem / - výdaj v Kč): ",
                            -50_000_000m,
                            50_000_000m);

                        adjustments[yearIndex, monthIndex] = delta;
                        hasSimulated = false;
                        WriteColored("Mimořádná položka byla zapsána.", ConsoleColor.Cyan);
                        break;

                    case 3:
                        RunSimulation(
                            initialBalance,
                            monthlyContribution,
                            annualInterestRatePercent,
                            adjustments,
                            balances,
                            out decimal totalContributions,
                            out decimal totalAdjustments,
                            out decimal totalInterest);
                        hasSimulated = true;
                        WriteColored("Simulace dokončena.", ConsoleColor.Green);
                        PrintSummary(balances, goalAmount, totalContributions, totalAdjustments, totalInterest);
                        break;

                    case 4:
                        if (!hasSimulated)
                        {
                            WriteColored("Nejprve spusťte simulaci (volba 3).", ConsoleColor.Yellow);
                            break;
                        }
                        PrintBalanceMatrix(balances, goalAmount);
                        break;

                    case 5:
                        if (!hasSimulated)
                        {
                            WriteColored("Nejprve spusťte simulaci (volba 3).", ConsoleColor.Yellow);
                            break;
                        }
                        RunSimulation(
                            initialBalance,
                            monthlyContribution,
                            annualInterestRatePercent,
                            adjustments,
                            balances,
                            out decimal tc,
                            out decimal ta,
                            out decimal ti);
                        PrintSummary(balances, goalAmount, tc, ta, ti);
                        break;

                    case 6:
                        Array.Clear(adjustments, 0, adjustments.Length);
                        hasSimulated = false;
                        WriteColored("Všechny mimořádné položky byly vymazány.", ConsoleColor.Yellow);
                        break;

                    case 0:
                        running = false;
                        break;
                }

                if (running)
                {
                    Console.WriteLine();
                    Console.Write("Stiskněte libovolnou klávesu pro návrat do menu...");
                    Console.ReadKey(intercept: true);
                    Console.Clear();
                }
            }
        

            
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
        private static void RunSimulation(
            decimal initialBalance,
            decimal monthlyContribution,
            decimal annualInterestRatePercent,
            decimal[,] adjustments,
            decimal[,] balances,
            out decimal totalContributions,
            out decimal totalAdjustments,
            out decimal totalInterest)
        {
            int years = balances.GetLength(0);
            decimal currentBalance = initialBalance;
            decimal monthlyRate = (annualInterestRatePercent / 100m) / MonthsInYear;

            totalContributions = 0m;
            totalAdjustments = 0m;
            totalInterest = 0m;

            for (int y = 0; y < years; y++)
            {
                for (int m = 0; m < MonthsInYear; m++)
                {
                    decimal interest = currentBalance * monthlyRate;
                    decimal adj = adjustments[y, m];

                    currentBalance = currentBalance + interest + monthlyContribution + adj;
                    balances[y, m] = currentBalance;

                    totalInterest += interest;
                    totalContributions += monthlyContribution;
                    totalAdjustments += adj;
                }
            }
        }
        private static void PrintBalanceMatrix(decimal[,] balances, decimal goalAmount)
        {
            int years = balances.GetLength(0);
            Console.WriteLine("Rok  | Leden    Únor     Březen   Duben    Květen   Červen   Červenec Srpen    Září     Říjen    Listopad Prosinec");
            Console.WriteLine(new string('-', 120));

            for (int y = 0; y < years; y++)
            {
                Console.Write($"R{y + 1,-3}| ");
                for (int m = 0; m < MonthsInYear; m++)
                {
                    decimal val = balances[y, m];
                    ConsoleColor color = val < 0m
                        ? ConsoleColor.Red
                        : val >= goalAmount
                            ? ConsoleColor.Green
                            : ConsoleColor.Gray;

                    ConsoleColor previous = Console.ForegroundColor;
                    Console.ForegroundColor = color;
                    Console.Write($"{val,8:N0} ");
                    Console.ForegroundColor = previous;
                }
                Console.WriteLine();
            }
        }
            private static void PrintSummary(
            decimal[,] balances,
            decimal goalAmount,
            decimal totalContributions,
            decimal totalAdjustments,
            decimal totalInterest)
        {
            int years = balances.GetLength(0);
            decimal minBalance = decimal.MaxValue;
            decimal maxBalance = decimal.MinValue;
            string? firstGoalReached = null;

            for (int y = 0; y < years; y++)
            {
                for (int m = 0; m < MonthsInYear; m++)
                {
                    decimal val = balances[y, m];
                    if (val < minBalance) minBalance = val;
                    if (val > maxBalance) maxBalance = val;
                    if (firstGoalReached is null && val >= goalAmount)
                    {
                        firstGoalReached = $"Rok {y + 1}, měsíc {m + 1}";
                    }
                }
            }

            decimal finalBalance = balances[years - 1, MonthsInYear - 1];

            Console.WriteLine("--- Souhrn simulace ---");
            Console.WriteLine($"Celkové pravidelné vklady: {totalContributions:N2} Kč");
            Console.WriteLine($"Celkové mimořádné úpravy:  {totalAdjustments:N2} Kč");
            Console.WriteLine($"Celkové připsané úroky:     {totalInterest:N2} Kč");
            Console.WriteLine($"Nejnižší zůstatek:          {minBalance:N2} Kč");
            Console.WriteLine($"Nejvyšší zůstatek:          {maxBalance:N2} Kč");
            Console.Write("Konečný zůstatek:           ");
            Console.Write("Konečný zůstatek:           ");
            WriteColored($"{finalBalance:N2} Kč", finalBalance < 0m ? ConsoleColor.Red : finalBalance >= goalAmount ? ConsoleColor.Green : ConsoleColor.Yellow);
            Console.WriteLine($"Cíl dosažen:                {firstGoalReached ?? "V horizontu nedosaženo"}");
        }
        private static int ReadIntInRange(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();

                if (int.TryParse(input?.Trim(), NumberStyles.Integer, CultureInfo.CurrentCulture, out int value) &&
                    value >= min && value <= max)
                {
                    return value;
                }

                WriteColored($"Neplatný vstup. Zadejte celé číslo v rozsahu {min} až {max}.", ConsoleColor.Red);
            }
        }
        private static decimal ReadDecimalInRange(string prompt, decimal min, decimal max)
        {
            while (true)
            {
                Console.Write(prompt);
                string? raw = Console.ReadLine()?.Trim();

                if (!string.IsNullOrEmpty(raw))
                {
                    string normalized = raw.Replace(',', '.');
                    if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value) &&
                        value >= min && value <= max)
                    {
                        return value;
                    }
                }

                WriteColored($"Neplatný vstup. Zadejte číslo v rozsahu {min:N0} až {max:N0}.", ConsoleColor.Red);
            }
        }

        private static void WriteColored(string message, ConsoleColor color)
        {
            ConsoleColor previous = Console.ForegroundColor;
            Console.ForegroundColor = color;
            Console.WriteLine(message);
            Console.ForegroundColor = previous;
        }
    }

}