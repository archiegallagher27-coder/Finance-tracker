namespace PersonalFinanceTracker.UI
{
    public static class InputHandler
    {
        public static decimal GetDecimal(string message)
        {
            decimal result;

            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (decimal.TryParse(input, out result) && result >= 0)
                    return result;

                Console.WriteLine("❌ Invalid amount. Try again.");
            }
        }

        public static int GetInt(string message)
        {
            int result;

            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (int.TryParse(input, out result))
                    return result;

                Console.WriteLine("❌ Invalid number. Try again.");
            }
        }

        public static DateTime GetDate(string message)
        {
            DateTime result;

            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();

                if (DateTime.TryParse(input, out result))
                    return result;

                Console.WriteLine("❌ Invalid date. Format: yyyy-mm-dd");
            }
        }

        public static string GetString(string message)
        {
            string? input;

            do
            {
                Console.Write(message);
                input = Console.ReadLine();
            }
            while (string.IsNullOrWhiteSpace(input));

            return input.Trim();
        }
    }
}
