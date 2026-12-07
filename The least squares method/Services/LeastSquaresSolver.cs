using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using The_least_squares_method.Models;

namespace The_least_squares_method.Services
{
    /// <summary>
    /// Чистая математика МНК: построение нормальной системы уравнений,
    /// решение методом Гаусса с выбором главного элемента по столбцу,
    /// вычисление невязки и коэффициента детерминации.
    /// Не зависит от WinForms.
    /// </summary>
    public class LeastSquaresSolver
    {
        private const double SingularThreshold = 1e-12;

        /// <summary>
        /// Линейная аппроксимация f(x) = a0 + a1 * x.
        /// </summary>
        public ApproximationResult FitLinear(IReadOnlyList<DataPoint> points)
        {
            EnsurePoints(points, 2, 1, "линейной");

            double n = points.Count;
            double sumX = 0.0;
            double sumY = 0.0;
            double sumXX = 0.0;
            double sumXY = 0.0;

            for (int k = 0; k < points.Count; k++)
            {
                double x = points[k].X;
                double y = points[k].Y;

                sumX += x;
                sumY += y;
                sumXX += x * x;
                sumXY += x * y;
            }

            double[,] system =
            {
                { n, sumX, sumY },
                { sumX, sumXX, sumXY }
            };

            double[] coefficients = SolveGauss(system, 2);

            return CreateResult(1, coefficients, points);
        }

        /// <summary>
        /// Квадратичная аппроксимация f(x) = a0 + a1 * x + a2 * x^2.
        /// </summary>
        public ApproximationResult FitQuadratic(IReadOnlyList<DataPoint> points)
        {
            EnsurePoints(points, 3, 2, "квадратичной");

            double n = points.Count;
            double sumX = 0.0;
            double sumX2 = 0.0;
            double sumX3 = 0.0;
            double sumX4 = 0.0;
            double sumY = 0.0;
            double sumXY = 0.0;
            double sumX2Y = 0.0;

            for (int k = 0; k < points.Count; k++)
            {
                double x = points[k].X;
                double y = points[k].Y;
                double x2 = x * x;

                sumX += x;
                sumX2 += x2;
                sumX3 += x2 * x;
                sumX4 += x2 * x2;
                sumY += y;
                sumXY += x * y;
                sumX2Y += x2 * y;
            }

            double[,] system =
            {
                { n, sumX, sumX2, sumY },
                { sumX, sumX2, sumX3, sumXY },
                { sumX2, sumX3, sumX4, sumX2Y }
            };

            double[] coefficients = SolveGauss(system, 3);

            return CreateResult(2, coefficients, points);
        }

        /// <summary>
        /// Вычисление значения полинома по схеме Горнера.
        /// </summary>
        public double EvaluatePolynomial(double[] coefficients, double x)
        {
            if (coefficients == null)
            {
                throw new ArgumentNullException(nameof(coefficients));
            }

            double result = 0.0;

            for (int i = coefficients.Length - 1; i >= 0; i--)
            {
                result = result * x + coefficients[i];
            }

            return result;
        }

        /// <summary>
        /// Форматирование числа для вывода пользователю (без экспоненты и лишних нулей).
        /// </summary>
        public static string FormatNumber(double value)
        {
            if (Math.Abs(value) < 5e-13)
            {
                value = 0.0;
            }

            return value.ToString("0.######", CultureInfo.InvariantCulture);
        }

        private static void EnsurePoints(
            IReadOnlyList<DataPoint> points,
            int minimumCount,
            int minimumDistinctX,
            string modelName)
        {
            if (points == null)
            {
                throw new ArgumentNullException(nameof(points));
            }

            if (points.Count < minimumCount)
            {
                throw new InvalidOperationException(string.Format(
                    "Для {0} аппроксимации требуется не менее {1} точек. Сейчас задано: {2}.",
                    modelName,
                    minimumCount,
                    points.Count));
            }

            var distinctX = new HashSet<double>();

            for (int i = 0; i < points.Count; i++)
            {
                double x = points[i].X;

                if (double.IsNaN(x) || double.IsInfinity(x) ||
                    double.IsNaN(points[i].Y) || double.IsInfinity(points[i].Y))
                {
                    throw new InvalidOperationException(
                        "Среди исходных данных есть NaN или бесконечность. Исправьте значения и повторите расчёт.");
                }

                distinctX.Add(x);
            }

            if (distinctX.Count < minimumDistinctX)
            {
                throw new InvalidOperationException(string.Format(
                    "Для {0} аппроксимации требуется не менее {1} точек с различными значениями X. " +
                    "Постройка функции y(x) невозможна, если все X одинаковы.",
                    modelName,
                    minimumDistinctX));
            }
        }

        private ApproximationResult CreateResult(
            int degree,
            double[] coefficients,
            IReadOnlyList<DataPoint> points)
        {
            var result = new ApproximationResult
            {
                Degree = degree,
                Coefficients = coefficients,
                FormulaString = BuildFormula(coefficients),
                PointCount = points.Count
            };

            double rss = 0.0;
            double meanY = 0.0;

            for (int i = 0; i < points.Count; i++)
            {
                meanY += points[i].Y;
            }

            meanY /= points.Count;

            for (int i = 0; i < points.Count; i++)
            {
                double predicted = EvaluatePolynomial(coefficients, points[i].X);
                double deviation = points[i].Y - predicted;
                rss += deviation * deviation;
            }

            double totalSumSquares = 0.0;

            for (int i = 0; i < points.Count; i++)
            {
                double deviation = points[i].Y - meanY;
                totalSumSquares += deviation * deviation;
            }

            double rSquared;

            if (totalSumSquares < 1e-15)
            {
                rSquared = rss < 1e-15 ? 1.0 : 0.0;
            }
            else
            {
                rSquared = 1.0 - rss / totalSumSquares;
            }

            if (rSquared > 1.0)
            {
                rSquared = 1.0;
            }

            result.Rss = rss;
            result.RSquared = rSquared;

            return result;
        }

        private static string BuildFormula(double[] coefficients)
        {
            var builder = new StringBuilder("f(x) = ");
            bool hasTerm = false;

            for (int degree = 0; degree < coefficients.Length; degree++)
            {
                double coefficient = coefficients[degree];

                if (Math.Abs(coefficient) < 5e-13)
                {
                    continue;
                }

                bool negative = coefficient < 0.0;
                string magnitude = Math.Abs(coefficient).ToString("0.######", CultureInfo.InvariantCulture);

                if (!hasTerm)
                {
                    if (negative)
                    {
                        builder.Append("−");
                    }
                }
                else
                {
                    builder.Append(negative ? " − " : " + ");
                }

                builder.Append(magnitude);

                if (degree == 1)
                {
                    builder.Append("·x");
                }
                else if (degree > 1)
                {
                    builder.Append("·x^").Append(degree.ToString(CultureInfo.InvariantCulture));
                }

                hasTerm = true;
            }

            if (!hasTerm)
            {
                builder.Append("0");
            }

            return builder.ToString();
        }

        /// <summary>
        /// Метод Гаусса с выбором главного элемента по столбцу.
        /// Матрица передаётся расширенной: последний столбец — свободные члены.
        /// </summary>
        private static double[] SolveGauss(double[,] augmented, int size)
        {
            double scale = 0.0;

            for (int row = 0; row < size; row++)
            {
                for (int column = 0; column < size; column++)
                {
                    double magnitude = Math.Abs(augmented[row, column]);

                    if (magnitude > scale)
                    {
                        scale = magnitude;
                    }
                }
            }

            if (scale < 1e-15)
            {
                throw new InvalidOperationException(
                    "Система нормальных уравнений вырождена: все значения X одинаковы. " +
                    "Добавьте точки с различными X.");
            }

            for (int column = 0; column < size; column++)
            {
                int pivotRow = column;
                double pivotMagnitude = Math.Abs(augmented[column, column]);

                for (int row = column + 1; row < size; row++)
                {
                    double magnitude = Math.Abs(augmented[row, column]);

                    if (magnitude > pivotMagnitude)
                    {
                        pivotMagnitude = magnitude;
                        pivotRow = row;
                    }
                }

                if (pivotMagnitude <= SingularThreshold * scale)
                {
                    throw new InvalidOperationException(
                        "Матрица системы вырождена (значения X совпадают или данных недостаточно). " +
                        "Невозможно однозначно вычислить коэффициенты.");
                }

                if (pivotRow != column)
                {
                    for (int j = column; j <= size; j++)
                    {
                        double temporary = augmented[column, j];
                        augmented[column, j] = augmented[pivotRow, j];
                        augmented[pivotRow, j] = temporary;
                    }
                }

                double pivot = augmented[column, column];

                for (int j = column; j <= size; j++)
                {
                    augmented[column, j] /= pivot;
                }

                for (int row = 0; row < size; row++)
                {
                    if (row == column)
                    {
                        continue;
                    }

                    double factor = augmented[row, column];

                    if (Math.Abs(factor) < 1e-300)
                    {
                        continue;
                    }

                    for (int j = column; j <= size; j++)
                    {
                        augmented[row, j] -= factor * augmented[column, j];
                    }
                }
            }

            var solution = new double[size];

            for (int i = 0; i < size; i++)
            {
                solution[i] = augmented[i, size];

                if (double.IsNaN(solution[i]) || double.IsInfinity(solution[i]))
                {
                    throw new InvalidOperationException(
                        "Расчёт оказался численно неустойчивым. Проверьте исходные данные " +
                        "(возможно, значения X или Y слишком велики).");
                }
            }

            return solution;
        }
    }
}
