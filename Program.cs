namespace StringReverser
{
    class Program
    {
        static void Main(string[] args)
        {
            bool validInput;
            string input = "";
            do
            {
                Console.Write("Please enter a word: ");
                input = Console.ReadLine() ?? "";
                validInput = true;

                if (string.IsNullOrWhiteSpace(input))
                {
                    validInput = false;
                    Console.WriteLine("input should not be empty, null or all white spaces.");
                }
                else
                {
                    for (int i = 0; i < input.Length; i++)
                    {
                        if (!char.IsLetter(input[i]) && input[i] != ' ')
                        {
                            validInput = false;
                            Console.WriteLine("input should consist of letter and space only");
                            break;
                        }
                    }

                }
            }
            while (!validInput);

                for (int i = 0; i < input.Length; i++)
                {
                    Console.Write(input[input.Length - i - 1]);
                }
        }
    }
} 