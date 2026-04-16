// https://open.kattis.com/problems/bst
// Could have done this using nodes with pointers but I thought this would make it more interesting
public class Program {
   public static void Main() {
      BST bst = new BST();
      int numElements = ReadInt();
      int counter = 0;

      while (numElements > 0) {
         int element = ReadInt();
         numElements -= 1;
         int depth = bst.InsertElement(element);
         counter += depth;
         Console.WriteLine("{0}", counter);
      }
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
}

public class BST {
   List<int?> bst;

   public BST() {
      this.bst = new List<int?>();
   }

   // Returns depth of node
   public int InsertElement(int element) {
      int i = 0;
      while (true) {
         // Need to make sure index exists before validating and inserting
         if (i >= bst.Count) {
            while (bst.Count <= i) {
               bst.Add(null);
            }
         }

         // New insertion
         if (bst[i] == null) {
            bst[i] = element;
            int nodeDepth = (int)Math.Floor(Math.Log2(i + 1));
            return nodeDepth;
         }

         // "Left" is the odd index
         if (element < bst[i]) {
            i = i * 2 + 1;
         } // "Right" is the even index
         else {
            i = i * 2 + 2;
         }
      }
   }
}
