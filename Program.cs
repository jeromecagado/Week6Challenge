namespace Week6Challenge
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] matrix = new int[3, 3]
            {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };
            Console.WriteLine("Original Matrix:");
            PrintMatrix(matrix);
            Console.WriteLine("Rotated Matrix:");
            PrintMatrix(RotateMatrix(matrix));
            
        }

        static int[,] RotateMatrix(int[,] matrix)
        {
            int l = 0;
            int r = matrix.GetLength(1) - 1;

            while (l < r)
            {
                for (int i = 0; i < r - l; i++)
                {
                    int top = l;
                    int bottom = r;
                    // save Top Left value
                    int topLeft = matrix[top, l + i];

                    // Move Bottom Left to Top left
                    matrix[top, l + i] = matrix[bottom - i, l];

                    // Move Bottom Right to Bottom Left
                    matrix[bottom - i, l] = matrix[bottom, r - i];

                    // Move Top Right to Bottom Right
                    matrix[bottom, r - i] = matrix[top + i, r];

                    // Move Top Left value to top right
                    matrix[top + i, r] = topLeft;
                }
                // update pointers
                l++;
                r--;
            }
            return matrix;
        }

        static void PrintMatrix(int[,] matrix)
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    Console.Write(matrix[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
