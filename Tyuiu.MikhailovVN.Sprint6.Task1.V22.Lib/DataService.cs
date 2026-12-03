using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.MikhailovVN.Sprint6.Task1.V22.Lib
{
    public class DataService : ISprint6Task1V22
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                if (Math.Cos(x) + 1 == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    double y = 3 * x + 2 - ((2.0 * x - x) / (Math.Cos(x) + 1));
                    valueArray[count] = Math.Round(y, 2);
                }
                count++;
            }

            return valueArray;
        }
    }
}
