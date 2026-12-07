using System;
using System.Globalization;

namespace The_least_squares_method.Models
{
    /// <summary>
    /// Точка исходных данных (x, y).
    /// </summary>
    public class DataPoint
    {
        public double X { get; set; }

        public double Y { get; set; }

        public DataPoint()
        {
        }

        public DataPoint(double x, double y)
        {
            X = x;
            Y = y;
        }

        public override string ToString()
        {
            return string.Format(
                CultureInfo.InvariantCulture,
                "({0}; {1})",
                X.ToString("0.######", CultureInfo.InvariantCulture),
                Y.ToString("0.######", CultureInfo.InvariantCulture));
        }
    }
}
