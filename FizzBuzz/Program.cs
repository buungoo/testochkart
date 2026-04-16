// https://open.kattis.com/problems/fizzbuzz
public class Program {
    public static void Main() {
        (int x, int y, int N) = ReadInput();
        FizzBuzz(x, y, N);
    }

    static (int x, int y, int N) ReadInput() {
        while (true) {
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input)) {
                Console.WriteLine("Invalid input");
                continue;
            }

            string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 3) {
                Console.WriteLine("Invalid input");
                continue;
            }

            if (int.TryParse(parts[0], out int x) && int.TryParse(parts[1], out int y) && int.TryParse(parts[2], out int N)) {
                if (x > 1 && y > x && N > y && 100 >= N) {
                    return (x, y, N);
                }
            }

            Console.WriteLine("Invalid input");
        }
    }

    static void FizzBuzz(int x, int y, int N) {
        for (int i = 1; i <= N; i++) {
            (bool fizzMod, bool buzzMod) = ((i % x) == 0, (i % y) == 0);

            if (!fizzMod && !buzzMod) {
                Console.WriteLine("{0}", i);
                continue;
            }

            string fizzbuzzString = "";
            fizzbuzzString += fizzMod ? "Fizz" : "";
            fizzbuzzString += buzzMod ? "Buzz" : "";

            Console.WriteLine("{0}", fizzbuzzString);
        }
    }
}
