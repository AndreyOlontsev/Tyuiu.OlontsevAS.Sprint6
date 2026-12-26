using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.OlontsevAS.Sprint6.Task7.V4.Lib
{
    public class DataService : ISprint6Task7V4
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
                
            int rows = lines.Length;
            int columns = lines[0].Split(';').Length;
            int[,] matrix = new int[rows, columns];

            for (int r = 0; r < rows; r++)
            {
                string[] values = lines[r].Split(';');
                for (int c = 0; c < columns; c++)
                {
                    matrix[r, c] = Convert.ToInt32(values[c]);
                }
            }
            int xRow = 1;

            if (rows > xRow)
            {
                for (int c = 0; c < columns; c++)
                {
                    if (matrix[xRow, c] % 4 == 0)
                    {
                        matrix[xRow, c] = 4;
                    }
                }
            }

            return matrix;
        }
    }
}
