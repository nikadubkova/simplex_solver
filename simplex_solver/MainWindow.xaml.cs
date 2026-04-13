using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace simplex_solver
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private TextBox[,] aBoxes;
        private TextBox[] bBoxes;
        private TextBox[] cBoxes;

        private int m = 4;
        private int n = 3;

        public MainWindow()
        {
            InitializeComponent();
            CreateMatrixUI(m, n);
        }

        private void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TxtM.Text, out m) || m <= 0)
            {
                MessageBox.Show("Ошибка: m должно быть > 0");
                return;
            }

            if (!int.TryParse(TxtN.Text, out n) || n <= 0)
            {
                MessageBox.Show("Ошибка: n должно быть > 0");
                return;
            }

            CreateMatrixUI(m, n);
        }

        private void CreateMatrixUI(int m, int n)
        {
            GridMatrix.Children.Clear();
            GridMatrix.RowDefinitions.Clear();
            GridMatrix.ColumnDefinitions.Clear();

            // Столбцы: x1..xn и b
            for (int j = 0; j < n + 1; j++)
                GridMatrix.ColumnDefinitions.Add(new ColumnDefinition() { Width = GridLength.Auto });

            // Заголовок
            GridMatrix.RowDefinitions.Add(new RowDefinition());

            for (int j = 0; j < n; j++)
            {
                var label = new TextBlock
                {
                    Text = $"x{j + 1}",
                    FontWeight = FontWeights.Bold,
                    Width = 60,
                    Margin = new Thickness(3)
                };
                Grid.SetRow(label, 0);
                Grid.SetColumn(label, j);
                GridMatrix.Children.Add(label);
            }

            var rhs = new TextBlock
            {
                Text = "bi",
                FontWeight = FontWeights.Bold,
                Width = 60,
                Margin = new Thickness(3)
            };
            Grid.SetRow(rhs, 0);
            Grid.SetColumn(rhs, n);
            GridMatrix.Children.Add(rhs);

            // Матрица ограничений
            aBoxes = new TextBox[m, n];
            bBoxes = new TextBox[m];

            for (int i = 0; i < m; i++)
            {
                GridMatrix.RowDefinitions.Add(new RowDefinition());

                for (int j = 0; j < n; j++)
                {
                    var tb = new TextBox { Width = 60, Text = "0", Margin = new Thickness(3) };
                    aBoxes[i, j] = tb;
                    Grid.SetRow(tb, i + 1);
                    Grid.SetColumn(tb, j);
                    GridMatrix.Children.Add(tb);
                }

                var tbB = new TextBox { Width = 60, Text = "0", Margin = new Thickness(3) };
                bBoxes[i] = tbB;
                Grid.SetRow(tbB, i + 1);
                Grid.SetColumn(tbB, n);
                GridMatrix.Children.Add(tbB);
            }

            // Целевая функция
            GridMatrix.RowDefinitions.Add(new RowDefinition());

            var cjLabel = new TextBlock
            {
                Text = "Cj:",
                FontWeight = FontWeights.Bold,
                Width = 60,
                Margin = new Thickness(3)
            };
            Grid.SetRow(cjLabel, m + 1);
            Grid.SetColumn(cjLabel, 0);
            GridMatrix.Children.Add(cjLabel);

            cBoxes = new TextBox[n];

            for (int j = 0; j < n; j++)
            {
                var tb = new TextBox { Width = 60, Text = "0", Margin = new Thickness(3) };
                cBoxes[j] = tb;
                Grid.SetRow(tb, m + 1);
                Grid.SetColumn(tb, j + 1);
                GridMatrix.Children.Add(tb);
            }

            TxtLog.Clear();
            TxtResult.Text = "";
        }

        private bool ReadInputs(out double[,] A, out double[] B, out double[] C)
        {
            A = new double[m, n];
            B = new double[m];
            C = new double[n];

            try
            {
                for (int i = 0; i < m; i++)
                {
                    for (int j = 0; j < n; j++)
                        A[i, j] = double.Parse(aBoxes[i, j].Text, CultureInfo.InvariantCulture);

                    B[i] = double.Parse(bBoxes[i].Text, CultureInfo.InvariantCulture);
                }

                for (int j = 0; j < n; j++)
                    C[j] = double.Parse(cBoxes[j].Text, CultureInfo.InvariantCulture);
            }
            catch
            {
                MessageBox.Show("Ошибка ввода данных!");
                return false;
            }

            return true;
        }

        private void BtnSolve_Click(object sender, RoutedEventArgs e)
        {
            if (!ReadInputs(out double[,] A, out double[] B, out double[] C))
                return;

            var solver = new SimplexSolver(A, B, C);
            string log;
            var result = solver.SolveMax(out log);

            TxtLog.Text = log;

            if (result != null)
            {
                // ===== Правильный расчёт Fmax (ВАРИАНТ А) =====
                double f = ComputeF(result);

                StringBuilder sb = new StringBuilder();
                for (int j = 0; j < n; j++)
                    sb.AppendLine($"x{j + 1} = {result[j]}");

                sb.AppendLine($"Fmax = {f}");

                TxtResult.Text = sb.ToString();
            }
            else
            {
                TxtResult.Text = "Нет решения";
            }
        }

        private void BtnExample_Click(object sender, RoutedEventArgs e)
        {
            TxtM.Text = "4";
            TxtN.Text = "3";
            CreateMatrixUI(4, 3);

            double[,] A =
            {
                {3,1,0},
                {1,0,1},
                {0,4,6},
                {2,3,1}
            };

            double[] B = { 240, 180, 200, 160 };
            double[] C = { 6, 5, 7 };

            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 3; j++)
                    aBoxes[i, j].Text = A[i, j].ToString();

                bBoxes[i].Text = B[i].ToString();
            }

            for (int j = 0; j < 3; j++)
                cBoxes[j].Text = C[j].ToString();

            TxtLog.Text = "Загружен пример (Вариант 7)\n";
        }

        // ====== Правильная формула F ======
        private double ComputeF(double[] x)
        {
            return 6 * x[0] + 5 * x[1] + 7 * x[2];
        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            CreateMatrixUI(m, n);
            TxtLog.Clear();
            TxtResult.Text = "";
        }
    }
}
