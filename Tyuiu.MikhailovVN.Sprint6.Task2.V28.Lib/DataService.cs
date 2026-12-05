using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.MikhailovVN.Sprint6.Task2.V28.Lib
{
    public class DataService : ISprint6Task2V28
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];

            int count = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 3 * x - 1;
                if (denominator == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    double y = (Math.Sin(x) - 2 * x) / denominator + Math.Sin(x) - 3 * x + 2;
                    valueArray[count] = Math.Round(y, 2);
                }
                count++;
            }

            return valueArray;
        }
    }
}
