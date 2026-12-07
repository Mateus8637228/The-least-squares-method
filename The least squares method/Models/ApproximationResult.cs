namespace The_least_squares_method.Models
{
    /// <summary>
    /// Результат аппроксимации методом наименьших квадратов.
    /// </summary>
    public class ApproximationResult
    {
        /// <summary>
        /// Степень полинома (1 — линейная, 2 — квадратичная аппроксимация).
        /// </summary>
        public int Degree { get; set; }

        /// <summary>
        /// Коэффициенты полинома: индекс массива соответствует степени при x.
        /// </summary>
        public double[] Coefficients { get; set; }

        /// <summary>
        /// Текстовое представление формулы, например "f(x) = 1.5 + 2.1·x".
        /// </summary>
        public string FormulaString { get; set; }

        /// <summary>
        /// Сумма квадратов отклонений S = sum (y_k - f(x_k))^2.
        /// </summary>
        public double Rss { get; set; }

        /// <summary>
        /// Коэффициент детерминации R^2.
        /// </summary>
        public double RSquared { get; set; }

        /// <summary>
        /// Количество точек, участвовавших в расчёте.
        /// </summary>
        public int PointCount { get; set; }
    }
}
