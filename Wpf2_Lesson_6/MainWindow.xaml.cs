using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Wpf2_Lesson_6
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Button btn = (Button)sender;
            mainLabel.Content += btn.Content.ToString();
        }

        private void AC_Click(object sender, RoutedEventArgs e)
        {
            mainLabel.Content = "";
            answerLabel.Content = "";
        }

        private void erase_Click(object sender, RoutedEventArgs e)
        {
            string currentText = mainLabel.Content.ToString();

            if (currentText.Length > 0)
            {
                currentText = currentText.Remove(currentText.Length - 1);
                mainLabel.Content = currentText;
            }
        }

        private void calculate_Click(object sender, RoutedEventArgs e)
        {
            string text = mainLabel.Content.ToString();

            if (string.IsNullOrWhiteSpace(text)) return;

            try
            {
                text = Regex.Replace(text, @"(\d+(?:\.\d+)?)\s*([\+\-])\s*(\d+(?:\.\d+)?)\%", match =>
                {
                    double a = double.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
                    double b = double.Parse(match.Groups[3].Value, System.Globalization.CultureInfo.InvariantCulture);
                    string op = match.Groups[2].Value;

                    double percent = a * b / 100.0;

                    if (op == "+")
                        return (a + percent).ToString(System.Globalization.CultureInfo.InvariantCulture);
                    else
                        return (a - percent).ToString(System.Globalization.CultureInfo.InvariantCulture);
                });

                text = Regex.Replace(text, @"(\d+(?:\.\d+)?)\s*\%", "($1/100.0)");


                string power = @"(\d+(?:\.\d+)?)\s*\^\s*(\d+(?:\.\d+)?)";
                while (Regex.IsMatch(text, power))
                {
                    text = Regex.Replace(text, power, match =>
                    {
                        double b = double.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
                        double p = double.Parse(match.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture);
                        return Math.Pow(b, p).ToString(System.Globalization.CultureInfo.InvariantCulture);
                    });
                }

                string sin = @"sin\(([^)]+)\)";
                while (Regex.IsMatch(text, sin))
                {
                    text = Regex.Replace(text, sin, match =>
                    {
                        double val = Convert.ToDouble(new DataTable().Compute(match.Groups[1].Value, null));
                        return Math.Sin(val * Math.PI / 180.0).ToString(System.Globalization.CultureInfo.InvariantCulture);
                    });
                }

                string cos = @"cos\(([^)]+)\)";
                while (Regex.IsMatch(text, cos))
                {
                    text = Regex.Replace(text, cos, match =>
                    {
                        double val = Convert.ToDouble(new DataTable().Compute(match.Groups[1].Value, null));
                        return Math.Cos(val * Math.PI / 180.0).ToString(System.Globalization.CultureInfo.InvariantCulture);
                    });
                }

                var res = new DataTable().Compute(text, null);
                answerLabel.Content = res.ToString();
            }
            catch (Exception)
            {
                answerLabel.Content = "Error";
            }
        }

    }
}