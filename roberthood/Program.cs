// https://open.kattis.com/problems/roberthood
public class Program {
   public static void Main() {
      int numShots = ReadInt();
      Shot[] shots = new Shot[numShots];
      for (int i = 0; i < numShots; i++) {
         shots[i] = ReadShot();
      }
      double longestDistance = CalculateLongestDistance(shots);

      Console.WriteLine("{0}", longestDistance);
   }

   static int ReadInt() {
      while (true) {
         string? input = Console.ReadLine();

         if (string.IsNullOrWhiteSpace(input)) {
            Console.WriteLine("Invalid input");
            continue;
         }

         if (int.TryParse(input, out int result)) {
            return result;
         }

         Console.WriteLine("Invalid input");
      }
   }

   static Shot ReadShot() {
      while (true) {
         string? input = Console.ReadLine();

         if (string.IsNullOrWhiteSpace(input)) {
            Console.WriteLine("Invalid input");
            continue;
         }

         string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

         if (parts.Length != 2) {
            Console.WriteLine("Invalid input");
            continue;
         }

         if (int.TryParse(parts[0], out int x) && int.TryParse(parts[1], out int y)) {
            return new Shot(x, y);
         }

         Console.WriteLine("Invalid input");
      }
   }

   static double CalculateLongestDistance(Shot[] shots) {
      double result = 0.0;

      for (int i = 0; i < shots.Length; i++) {
         for (int j = i + 1; j < shots.Length; j++) {
            Shot a = shots[i];
            Shot b = shots[j];

            int dx = a.x - b.x;
            int dy = a.y - b.y;
            double distance = Math.Sqrt(dx * dx + dy * dy);
            result = distance > result ? distance : result;
         }
      }

      return result;
   }
}

record Shot(int x, int y);
