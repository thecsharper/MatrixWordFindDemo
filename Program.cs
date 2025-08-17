using System.Text;

var solution = new Solution();
char[][] matrix =
[
            ['F', 'A', 'C', 'I'],
            [ 'O', 'B', 'Q', 'P' ],
            [ 'A', 'N', 'O', 'B' ],
            [ 'M', 'A', 'S', 'S' ]
];

var word1 = "FOAM";
var word2 = "MASS";

Console.WriteLine($"Matrix:");

foreach (var row in matrix)
    Console.WriteLine($"[{string.Join(", ", row)}]");

Console.WriteLine($"Word: {word1}, Found: {solution.FindWordInMatrix(matrix, word1)}");
Console.WriteLine($"Word: {word2}, Found: {solution.FindWordInMatrix(matrix, word2)}");

public class Solution
{
    public bool FindWordInMatrix(char[][] matrix, string word)
    {
        // Handle edge cases
        if (matrix == null || matrix.Length == 0 || matrix[0].Length == 0 ||
            string.IsNullOrEmpty(word))
            return false;

        int rows = matrix.Length;
        int cols = matrix[0].Length;

        // Check if word length is valid
        if (word.Length > rows && word.Length > cols)
            return false;

        // Check rows (left-to-right)
        for (int i = 0; i < rows; i++)
        {
            if (word.Length == cols) // Only check if word length matches row length
            {
                var row = new StringBuilder();
                for (int j = 0; j < cols; j++)
                {
                    row.Append(matrix[i][j]);
                }
                if (row.ToString() == word)
                    return true;
            }
        }

        // Check columns (up-to-down)
        for (int j = 0; j < cols; j++)
        {
            if (word.Length == rows) // Only check if word length matches column length
            {
                StringBuilder col = new StringBuilder();
                for (int i = 0; i < rows; i++)
                {
                    col.Append(matrix[i][j]);
                }
                if (col.ToString() == word)
                    return true;
            }
        }

        return false;
    }
}