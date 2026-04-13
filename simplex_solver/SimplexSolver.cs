using System;
using System.Text;

namespace simplex_solver
{
    public class SimplexSolver
    {
        private double[,] A;
        private double[] B;
        private double[] C;
        private int m, n;

        private int[] basis;

        public SimplexSolver(double[,] A, double[] B, double[] C)
        {
            this.A = A;
            this.B = B;
            this.C = C;

            m = B.Length;
            n = C.Length;

            basis = new int[m];
            for (int i = 0; i < m; i++)
                basis[i] = n + i;
        }

        public double[] SolveMax(out string log)
        {
            StringBuilder sb = new StringBuilder();

            int cols = n + m + 1;
            double[,] table = new double[m + 1, cols];

            // -----------------------------
            // ИНИЦИАЛИЗАЦИЯ ТАБЛИЦЫ
            // -----------------------------
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                    table[i, j] = A[i, j];

                table[i, n + i] = 1;
                table[i, cols - 1] = B[i];
            }

            // Cj положительные
            for (int j = 0; j < n; j++)
                table[m, j] = C[j];

            // slack-переменные → 0
            for (int j = n; j < cols; j++)
                table[m, j] = 0;

            sb.AppendLine("Начальная таблица:");
            sb.Append(PrintTable(table));

            // =============================
            //     СИМПЛЕКС-ИТЕРАЦИИ
            // =============================
            while (true)
            {
                // -----------------------------
                // 1. ВЫБОР ВХОДЯЩЕГО СТОЛБЦА
                // -----------------------------
                int pivotCol = -1;
                double best = 0;

                for (int j = 0; j < cols - 1; j++)
                {
                    if (table[m, j] > best)
                    {
                        best = table[m, j];
                        pivotCol = j;
                    }
                }

                if (pivotCol == -1)
                {
                    sb.AppendLine("Оптимум достигнут.");
                    log = sb.ToString();
                    return ExtractSolution(table);
                }

                // -----------------------------
                // 2. ВЫБОР ВЫХОДЯЩЕЙ СТРОКИ
                // -----------------------------
                int pivotRow = -1;
                double minRatio = double.PositiveInfinity;

                for (int i = 0; i < m; i++)
                {
                    if (table[i, pivotCol] > 1e-12)
                    {
                        double ratio = table[i, cols - 1] / table[i, pivotCol];
                        if (ratio < minRatio)
                        {
                            minRatio = ratio;
                            pivotRow = i;
                        }
                    }
                }

                if (pivotRow == -1)
                {
                    sb.AppendLine("Задача неограничена.");
                    log = sb.ToString();
                    return null;
                }

                sb.AppendLine($"Ведущий столбец: x{pivotCol + 1}");
                sb.AppendLine($"Ведущий элемент: {table[pivotRow, pivotCol]}");
                sb.AppendLine($"");


                sb.AppendLine("Таблица перед преобразованием:");
                sb.Append(PrintTable(table, pivotRow, pivotCol));

                basis[pivotRow] = pivotCol;

                // -----------------------------
                // 3. ПИВОТ-ПРЕОБРАЗОВАНИЕ
                // -----------------------------
                double pivot = table[pivotRow, pivotCol];

                for (int j = 0; j < cols; j++)
                    table[pivotRow, j] /= pivot;

                for (int i = 0; i < m + 1; i++)
                {
                    if (i == pivotRow) continue;

                    double factor = table[i, pivotCol];
                    for (int j = 0; j < cols; j++)
                        table[i, j] -= factor * table[pivotRow, j];
                }

                sb.AppendLine("Таблица после преобразования:");
                sb.Append(PrintTable(table));
                sb.AppendLine("\n---------------------------------------------\n");
            }
        }

        // ======================================
        //       ПЕЧАТЬ ТАБЛИЦЫ С ВЫДЕЛЕНИЕМ
        // ======================================
        private string PrintTable(double[,] T, int pivotRow = -1, int pivotCol = -1)
        {
            StringBuilder sb = new StringBuilder();
            int rows = T.GetLength(0);
            int cols = T.GetLength(1);

            sb.AppendLine("-----------------------------------------");

            for (int i = 0; i < rows; i++)
            {
                sb.Append("| ");
                for (int j = 0; j < cols; j++)
                {
                    string cell = T[i, j].ToString("0.##");

                    if (i == pivotRow && j == pivotCol)
                        cell = "[" + cell + "]";

                    sb.Append($"{cell,10} ");
                }
                sb.AppendLine("|");
            }

            sb.AppendLine("-----------------------------------------\n");
            return sb.ToString();
        }

        // ======================================
        //          ИЗВЛЕЧЕНИЕ РЕШЕНИЯ
        // ======================================
        private double[] ExtractSolution(double[,] table)
        {
            double[] res = new double[n];
            int rhs = table.GetLength(1) - 1;

            for (int i = 0; i < m; i++)
            {
                if (basis[i] < n)
                    res[basis[i]] = table[i, rhs];
            }

            return res;
        }
    }
}
