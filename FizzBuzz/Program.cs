// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

FizzBuzz(2, 3, 7);
FizzBuzz(2, 4, 7);
FizzBuzz(3, 5, 7);

void FizzBuzz(int x, int y, int N) {
   for (int i = 1; i <= 100; i++) {
      (bool fizzMod, bool buzzMod) = ((i % x) == 0, (i % y) == 0);

      if (!fizzMod && !buzzMod) {
         Console.WriteLine("{0}", i);
      }
      else {
         string fizzbuzzString = "";
         if (fizzMod) {
            fizzbuzzString += "Fizz";
         }
         if (buzzMod) {
            fizzbuzzString += "Buzz";
         }
         Console.WriteLine("{0}", fizzbuzzString);
      }
   }
}
