using System;
using System.Collections.Generic;
using The_least_squares_method.Models;

namespace The_least_squares_method.Services
{
    public enum TrendType
    {
        Linear,
        Quadratic
    }

    public class DataGenerationOptions
    {
        public int PointCount { get; set; }

        public double XMin { get; set; }

        public double XMax { get; set; }

        public double NoiseLevel { get; set; }

        public TrendType Trend { get; set; }
    }

    /// <summary>
    /// Генерация тестовых наборов точек по линейному или квадратичному тренду
    /// с равномерным случайным шумом.
    /// </summary>
    public class DataGeneratorService
    {
        public List<DataPoint> Generate(DataGenerationOptions options)
        {
            if (options == null)
            {
                throw new ArgumentNullException(nameof(options));
            }

            if (options.PointCount < 2)
            {
                throw new InvalidOperationException("Количество точек должно быть не меньше 2.");
            }

            if (options.PointCount > 100000)
            {
                throw new InvalidOperationException("Слишком много точек. Допустимо не более 100000.");
            }

            if (!IsFinite(options.XMin) || !IsFinite(options.XMax) || !IsFinite(options.NoiseLevel))
            {
                throw new InvalidOperationException("Параметры генерации содержат недопустимые числа.");
            }

            if (options.XMax <= options.XMin)
            {
                throw new InvalidOperationException("Значение Xmax должно быть больше Xmin.");
            }

            if (options.NoiseLevel < 0.0)
            {
                throw new InvalidOperationException("Уровень шума не может быть отрицательным.");
            }

            var random = new Random();
            var points = new List<DataPoint>(options.PointCount);
            double span = options.XMax - options.XMin;

            for (int i = 0; i < options.PointCount; i++)
            {
                double t = options.PointCount == 1 ? 0.5 : i / (double)(options.PointCount - 1);
                double x = options.XMin + span * t;

                double y;

                if (options.Trend == TrendType.Quadratic)
                {
                    y = 1.0 - 0.8 * x + 0.45 * x * x;
                }
                else
                {
                    y = 2.0 + 1.5 * x;
                }

                if (options.NoiseLevel > 0.0)
                {
                    y += (random.NextDouble() * 2.0 - 1.0) * options.NoiseLevel;
                }

                points.Add(new DataPoint(x, y));
            }

            return points;
        }

        private static bool IsFinite(double value)
        {
            return !double.IsNaN(value) && !double.IsInfinity(value);
        }
    }
}
