// https://open.kattis.com/problems/anewalphabet?tab=metadata
using System.Collections.Immutable;

public class Program {
    ImmutableDictionary<char, string> charMap =
       new Dictionary<char, string> {
           ['a'] = "@",
           ['b'] = "8",
           ['c'] = "(",
           ['d'] = "|)",
           ['e'] = "3",
           ['f'] = "#",
           ['g'] = "6",
           ['h'] = "[-]",
           ['i'] = "|",
           ['j'] = "_|",
           ['k'] = "|<",
           ['l'] = "1",
           ['m'] = "[]\\/[]",
           ['n'] = "[]\\[]",
           ['o'] = "0",
           ['p'] = "|D",
           ['q'] = "(,)",
           ['r'] = "|Z",
           ['s'] = "$",
           ['t'] = "']['",
           ['u'] = "|_|",
           ['v'] = "\\/",
           ['w'] = "\\/\\/",
           ['x'] = "}{",
           ['y'] = "`/",
           ['z'] = "2",
       }.ToImmutableDictionary();

    public static void Main() {
        string sample;
        sample = ConvertString("All your base are belong to us.\n"); // @11 `/0|_||Z 8@$3 @|Z3 8310[]\[]6 ']['0 |_|$.
        Console.WriteLine("{0}", sample);
        sample = ConvertString("What's the Frequency, Kenneth?\n"); // \/\/[-]@'][''$ ']['[-]3 #|Z3(,)|_|3[]\[](`/, |<3[]\[][]\[]3']['[-]?
        Console.WriteLine("{0}", sample);
        sample = ConvertString("A new alphabet!\n"); // @ []\[]3\/\/ @1|D[-]@83']['!
        Console.WriteLine("{0}", sample);

        string input = Console.ReadLine();
        if (input != null) {
            Console.WriteLine("{0}", ConvertString(input));
        }
        else {
            Console.WriteLine("Invalid input");
        }
    }

    static string ReadInput() {
        while (true) {
            string? input = Console.ReadLine();

            if (string.IsNull(input)) {
                Console.WriteLine("Invalid input");
                continue;
            }

            return input;
        }
    }

    string ConvertString(string input) {
        string result = string.Concat( input.TakeWhile(c => c != '\n')
              .Select(ConvertChar)
              );

        return result;
    }

    string ConvertChar(char input) {
        return charMap.TryGetValue(char.ToLower(input), out var mapped) ? mapped : input.ToString();
    }
}
