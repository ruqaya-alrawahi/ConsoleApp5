using System;

class Program
{
    static void Main(string[] args)
    {
        // ===================== Task 1: Absolute Difference =====================
        Console.WriteLine("=== Task 1: Absolute Difference ===");
        Console.Write("Enter first number: ");
        double num1 = Convert.ToDouble(Console.ReadLine());
        Console.Write("Enter second number: ");
        double num2 = Convert.ToDouble(Console.ReadLine());
        double diff = Math.Abs(num1 - num2);
        Console.WriteLine("Absolute Difference: " + diff);
        Console.WriteLine();

        // ===================== Task 2: Power & Root Explorer =====================
        Console.WriteLine("=== Task 2: Power & Root Explorer ===");
        Console.Write("Enter a number: ");
        double num = Convert.ToDouble(Console.ReadLine());
        double square = Math.Pow(num, 2);
        double sqrt = Math.Sqrt(num);
        Console.WriteLine("Square: " + square);
        Console.WriteLine("Square Root: " + sqrt);
        Console.WriteLine();

        // ===================== Task 3: Name Formatter =====================
        Console.WriteLine("=== Task 3: Name Formatter ===");
        Console.Write("Enter your full name: ");
        string fullName = Console.ReadLine();
        Console.WriteLine("Uppercase: " + fullName.ToUpper());
        Console.WriteLine("Lowercase: " + fullName.ToLower());
        Console.WriteLine("Character Count: " + fullName.Length);
        Console.WriteLine();

        // ===================== Task 4: Subscription End Date =====================
        Console.WriteLine("=== Task 4: Subscription End Date ===");
        Console.Write("Enter number of trial days: ");
        int trialDays = Convert.ToInt32(Console.ReadLine());
        DateTime startDate = DateTime.Today;
        DateTime endDate = startDate.AddDays(trialDays);
        Console.WriteLine("Trial End Date: " + endDate.ToString("yyyy-MM-dd"));
        Console.WriteLine();

        // ===================== Task 5: Grade Rounding System =====================
        Console.WriteLine("=== Task 5: Grade Rounding System ===");
        Console.Write("Enter your raw exam score: ");
        double rawScore = Convert.ToDouble(Console.ReadLine());
        double roundedScore = Math.Round(rawScore, 0);
        Console.WriteLine("Rounded Score: " + roundedScore);
        if (roundedScore >= 60)
        {
            Console.WriteLine("Result: Pass");
        }
        else
        {
            Console.WriteLine("Result: Fail");
        }
        Console.WriteLine();

        // ===================== Task 6: Password Strength Checker =====================
        Console.WriteLine("=== Task 6: Password Strength Checker ===");
        Console.Write("Enter a password: ");
        string password = Console.ReadLine();
        bool longEnough = password.Length >= 8;
        bool containsForbidden = password.ToLower().Contains("password");
        if (longEnough && !containsForbidden)
        {
            Console.WriteLine("Password Strength: Strong");
        }
        else
        {
            Console.WriteLine("Password Strength: Weak");
            if (!longEnough)
            {
                Console.WriteLine("Reason: Password must be at least 8 characters long.");
            }
            if (containsForbidden)
            {
                Console.WriteLine("Reason: Password must not contain the word 'password'.");
            }
        }
        Console.WriteLine();

        // ===================== Task 7: Clean Name Comparator =====================
        Console.WriteLine("=== Task 7: Clean Name Comparator ===");
        Console.Write("Enter the name (first time): ");
        string nameOne = Console.ReadLine();
        Console.Write("Enter the name (second time): ");
        string nameTwo = Console.ReadLine();
        string cleanNameOne = nameOne.Trim().ToUpper();
        string cleanNameTwo = nameTwo.Trim().ToUpper();
        if (cleanNameOne == cleanNameTwo)
        {
            Console.WriteLine("Result: Match");
        }
        else
        {
            Console.WriteLine("Result: No Match");
        }
        Console.WriteLine();

        // ===================== Task 8: Membership Expiry Checker =====================
        Console.WriteLine("=== Task 8: Membership Expiry Checker ===");
        Console.Write("Enter membership start date (yyyy-MM-dd): ");
        string startDateText = Console.ReadLine();
        Console.Write("Enter number of valid membership days: ");
        int validDays = Convert.ToInt32(Console.ReadLine());
        try
        {
            DateTime memberStart = DateTime.Parse(startDateText);
            DateTime memberExpiry = memberStart.AddDays(validDays);
            if (memberExpiry >= DateTime.Today)
            {
                Console.WriteLine("Membership Status: Active");
            }
            else
            {
                Console.WriteLine("Membership Status: Expired");
            }
            Console.WriteLine("Expiry Date: " + memberExpiry.ToString("yyyy-MM-dd"));
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid date format entered.");
        }
        Console.WriteLine();

        // ===================== Task 9: Round Up / Round Down Explorer =====================
        Console.WriteLine("=== Task 9: Round Up / Round Down Explorer ===");
        Console.Write("Enter a decimal number: ");
        double decimalNumber = Convert.ToDouble(Console.ReadLine());
        double nearest = Math.Round(decimalNumber);
        double roundedUp = Math.Ceiling(decimalNumber);
        double roundedDown = Math.Floor(decimalNumber);
        Console.WriteLine("Rounded to Nearest: " + nearest);
        Console.WriteLine("Always Rounded Up (Ceiling): " + roundedUp);
        Console.WriteLine("Always Rounded Down (Floor): " + roundedDown);
        Console.WriteLine();

        // ===================== Task 10: Word Position Finder =====================
        Console.WriteLine("=== Task 10: Word Position Finder ===");
        Console.Write("Enter a full sentence: ");
        string sentence = Console.ReadLine();
        Console.Write("Enter a word to search for: ");
        string searchWord = Console.ReadLine();
        if (sentence.Contains(searchWord))
        {
            int firstIndex = sentence.IndexOf(searchWord);
            int lastIndex = sentence.LastIndexOf(searchWord);
            Console.WriteLine("First Occurrence Position: " + firstIndex);
            Console.WriteLine("Last Occurrence Position: " + lastIndex);
        }
        else
        {
            Console.WriteLine("Word not found in the sentence.");
        }
        Console.WriteLine();

        // ===================== Task 11: One-Time Password (OTP) Generator =====================
        Console.WriteLine("=== Task 11: One-Time Password (OTP) Generator ===");
        Random random = new Random();
        int otpCode = random.Next(1000, 10000); // upper bound is exclusive, so max possible is 9999
        Console.WriteLine("Your OTP code is: " + otpCode);
        int attempts = 0;
        bool verified = false;
        while (attempts < 3 && !verified)
        {
            Console.Write("Enter the code sent to you: ");
            string enteredText = Console.ReadLine();
            try
            {
                int enteredCode = Convert.ToInt32(enteredText);
                if (enteredCode == otpCode)
                {
                    verified = true;
                    Console.WriteLine("Verified");
                }
                else
                {
                    attempts++;
                    Console.WriteLine("Incorrect code. Attempts remaining: " + (3 - attempts));
                }
            }
            catch (FormatException)
            {
                attempts++;
                Console.WriteLine("Invalid input, numbers only. Attempts remaining: " + (3 - attempts));
            }
        }
        if (!verified)
        {
            Console.WriteLine("Verification Failed");
        }
        Console.WriteLine();

        // ===================== Task 12: Birthday Insights =====================
        Console.WriteLine("=== Task 12: Birthday Insights ===");
        Console.Write("Enter your date of birth (yyyy-MM-dd): ");
        string dobText = Console.ReadLine();
        try
        {
            DateTime dob = DateTime.Parse(dobText);
            DateTime today = DateTime.Today;
            int age = today.Year - dob.Year;
            if (today.Month < dob.Month || (today.Month == dob.Month && today.Day < dob.Day))
            {
                age = age - 1;
            }
            DayOfWeek birthDay = dob.DayOfWeek;
            Console.WriteLine("Age: " + age + " years");
            Console.WriteLine("Born on a: " + birthDay);
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid date format entered.");
        }

        Console.WriteLine();
        Console.WriteLine("=== All Tasks Complete ===");
        Console.ReadLine();
    }
}