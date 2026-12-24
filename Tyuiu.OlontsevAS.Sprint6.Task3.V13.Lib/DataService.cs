using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.OlontsevAS.Sprint6.Task3.V13.Lib
{
    public class DataService : ISprint6Task3V13
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int[,] res = (int[,])matrix.Clone();

            int[] secondCol = new int[rows];
            for (int i = 0; i < rows; i++)
            {
                secondCol[i] = res[i, 1];
            }

            Array.Sort(secondCol);

            for (int i = 0; i < rows; i++)
            {
                res[i, 1] = secondCol[i];
            }

            return res;
        }
    }
}
