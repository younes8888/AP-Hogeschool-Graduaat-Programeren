namespace ConsoleApp1
{
    internal class ArrayOefeningen
    {
        public static void ArrayTrueFalse()
        {
            bool[] arr = new bool[30];

            Console.WriteLine("Maak een array gevuld met afwisselen true en false(lengte is 30)");

            for (int i = 0; i < arr.Length; i++)
            {
                if (i % 2 == 0)
                {
                    arr[i] = true;
                }
            }

            for (int i = 0; i < arr.Length; i++)
            {
                if (i != arr.Length - 1)
                {
                    Console.Write($"{arr[i]}, ");

                }
                else
                {
                    Console.Write($"{arr[i]}");
                }
            }
        }

        public static void ArrayExercise()
        {
            int[] arr = new int[10];
            int userInput;
            Console.WriteLine("Voer 10 gehele getallen in");

            for (int i = 0; i < arr.Length; i++)
            {
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("******");

            Console.WriteLine($"Som is {arr.Sum()}, Gemiddelde is {arr.Average()}, Grootste getal is {arr.Max()}");

            Console.WriteLine("******");

            Console.WriteLine("Geef minimum getal in?");

            userInput = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] >= userInput)
                {
                    if (i != arr.Length - 1)
                    {
                        Console.Write($"{arr[i]} ");
                    }
                    else
                    {
                        Console.Write($"{arr[i]}");

                    }
                }
            }
        }

        public static void Shopping()
        {
            int NumOfItems;
            string itemAlreadyBought;
            string yesOrNo;

            Console.WriteLine("We gaan de boodschappenlijst samenstellen. Hoeveel items wil je opschrijven?");

            NumOfItems = Convert.ToInt32(Console.ReadLine());

            string[] arr = new string[NumOfItems];

            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine($"Wat is item {i + 1} op je lijst?");
                arr[i] = Console.ReadLine();
            }

            Console.WriteLine("Dit is je gesorteerde lijst:");
            Array.Sort(arr);

            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine($"{i + 1}: {arr[i]}");
            }
            Console.WriteLine("Op naar de winkel!");

            Console.WriteLine("Welk item heb je gekocht?");
            itemAlreadyBought = Console.ReadLine();

            Console.WriteLine("Nog winkelen? (Ja of Nee)");
            yesOrNo = Console.ReadLine();
            if (yesOrNo == "nee")
            {
                Console.WriteLine("Naar huis met de boodschappen!");
                Console.WriteLine("Volgende items van je lijst ben je vergeten te kopen:");
                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i] != itemAlreadyBought)
                    {
                        Console.Write($"{arr[i]} ");
                    }
                }
            }

        }

        public static void ChristmasShopping()
        {
            int budget;
            int numOfGifts;
            int totalPrice;

            Console.WriteLine("Wat is het budget voor je kerstinkopen?");
            budget = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Hoeveel cadeautjes wil je kopen?");
            numOfGifts = Convert.ToInt32(Console.ReadLine());

            int[] arrOfPrices = new int[numOfGifts];

            for (int i = 0; i < numOfGifts; i++)
            {
                Console.WriteLine($"Prijs van cadeau {i + 1}?");
                arrOfPrices[i] = Convert.ToInt32(Console.ReadLine());
            }

            totalPrice = arrOfPrices.Sum();

            if (totalPrice > budget)
            {
                Console.WriteLine($"Je bent al {(totalPrice - budget):F1} euro over het budget!");
            }
            Console.WriteLine("Info over je aankopen:");
            Console.WriteLine($"Totaal bedrag: {totalPrice:F1} euro");
            Console.WriteLine($"Duurste cadeau:  {arrOfPrices.Max():F1} euro");
            Console.WriteLine($"Goedkoopste cadeau:  {arrOfPrices.Min():F1} euro");
            Console.WriteLine($"Gemiddelde prijs:  {arrOfPrices.Average():F1} euro");
        }

        public static void lottery()
        {
            int counter = 0;
            Random random = new Random();
            int[] lotteryDraw = new int[6];
            int[] lotteryForm = new int[6];

            Console.WriteLine("Geef je 6 lotto getallen (getallen moeten tussen 1 en 42 liggen)");


            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine($"Geef lotto nummer {i + 1}");
                lotteryForm[i] = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine("Je gekozen cijfers zijn:");
            for (int i = 0; i < 6; i++)
            {
                Console.Write(lotteryForm[i] + " ");
            }

            Console.WriteLine("\nDe trekking cijfers zijn:");

            int countOfNonDuplicateNumbers = 0;
            while (countOfNonDuplicateNumbers < 6)
            {
                int generatedNumber = random.Next(42) + 1;

                if (Array.IndexOf(lotteryForm, countOfNonDuplicateNumbers) == -1)
                {
                    lotteryDraw[countOfNonDuplicateNumbers] = generatedNumber;
                    countOfNonDuplicateNumbers++;
                }
            }

            for (int i = 0; i < 6; i++)
            {
                Console.Write(lotteryDraw[i] + " ");
            }

            for (int i = 0; i < 6; i++)
            {
                int j = 0;
                while (j < 6)
                {
                    if (lotteryForm[i] == lotteryDraw[j])
                    {
                        counter++;
                    }
                    j++;
                }
            }
            if (counter == 3)
            {
                Console.WriteLine("\nJe hebt 10 Euro gewonnen");
            }
            else if (counter == 4)
            {
                Console.WriteLine("\nJe hebt 1000 Euro gewonnen");

            }
            else if (counter == 5)
            {
                Console.WriteLine("\nJe hebt 100.000 Euro gewonnen");

            }
            else if (counter == 6)
            {
                Console.WriteLine("\nJe hebt 10.000.000 Euro gewonnen");
            }
            else
            {
                Console.WriteLine("\nJe hebt 0 Euro gewonnen");
            }
        }
        public static void BinarySearch()
        {
            int num = 7;

            int low, high, len;

            int[] arr = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            len = arr.Length;

            low = 0;
            high = len - 1;

            while (low <= high)
            {
                int middle = low + (high - low) / 2;

                if (arr[middle] == num)
                {
                    Console.WriteLine(arr[middle]);
                }
                if (arr[middle] < num)
                {
                    low = middle + 1;
                }
                else
                {
                    high = middle - 1;
                }
            }
        }
    }
}
