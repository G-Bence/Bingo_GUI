using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Bingo_GUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private static string[,] matrixNums = new string[5, 5];
        public MainWindow()
        {
            InitializeComponent();
        }

        private void GenerateBtn_Click(object sender, RoutedEventArgs e)
        {
            BingoField.Children.Clear();
            BingoField.ColumnDefinitions.Clear();
            BingoField.RowDefinitions.Clear();

            List<int> usedNumbers = new List<int>();

            for (int i = 0; i < 5; i++)
            {
                ColumnDefinition columnDefinition = new ColumnDefinition();
                BingoField.ColumnDefinitions.Add(columnDefinition);

                RowDefinition rowDefinition = new RowDefinition();
                BingoField.RowDefinitions.Add(rowDefinition);

                for (int j = 0; j < 5; j++)
                {

                    int number;
                    do
                    {
                        switch (j)
                        {
                            case 0:
                                number = new Random().Next(1, 16);
                                break;
                            case 1:
                                number = new Random().Next(16, 31);
                                break;
                            case 2:
                                number = new Random().Next(31, 46);
                                break;
                            case 3:
                                number = new Random().Next(46, 61);
                                break;
                            case 4:
                                number = new Random().Next(61, 76);
                                break;
                            default:
                                number = 0;
                                break;
                        }
                    } while (usedNumbers.Contains(number));

                    usedNumbers.Add(number);
                    string TextContent = (i == 2 && j == 2) ? "X" : number.ToString();
                    matrixNums[i, j] = TextContent;

                    TextBox textBox = new TextBox
                    {
                        FontSize = 16,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        TextAlignment = TextAlignment.Center,
                        VerticalContentAlignment = VerticalAlignment.Center,
                        Width = 30,
                        Height = 30,
                        Text = TextContent,
                        IsEnabled = (i == 2 && j == 2) ? false : true
                    };

                    Grid.SetRow(textBox, i);
                    Grid.SetColumn(textBox, j);
                    BingoField.Children.Add(textBox);
                }
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder matrixBuilder = new StringBuilder();

            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    string cellText = string.Empty;
                    bool found = false;

                    foreach (UIElement child in BingoField.Children)
                    {
                        if (Grid.GetRow(child) == i && Grid.GetColumn(child) == j && child is TextBox tb)
                        {
                            cellText = tb.Text ?? string.Empty;
                            found = true;
                            break;
                        }
                    }

                    if (!found || string.IsNullOrWhiteSpace(cellText))
                    {
                        MessageBox.Show("None of the fields should be empty!", "Alert", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    matrixBuilder.Append($"{cellText}; ");
                }

                matrixBuilder.AppendLine();
            }

            string matrixString = matrixBuilder.ToString();

            string fileName = string.IsNullOrWhiteSpace(FileName.Text) ? "bingo.txt" : FileName.Text.Trim();
            if (!fileName.EndsWith(".txt", System.StringComparison.OrdinalIgnoreCase))
            {
                fileName += ".txt";
            }

            string directory = System.IO.Path.Combine(".", "data");
            Directory.CreateDirectory(directory);
            string fullPath = System.IO.Path.Combine(directory, fileName);

            try
            {
                File.WriteAllText(fullPath, matrixString, Encoding.UTF8);
                MessageBox.Show("File write is successful", "Successful file writing", MessageBoxButton.OK, MessageBoxImage.Asterisk);
            }
            catch (Exception)
            {
                MessageBox.Show("Something went wrong", "File write error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}