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
using MachinMatch.Core;

namespace MachinMatch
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

        ExampleGenerator? example;

        private void GenerateNewExample()
        {
            example = new ExampleGenerator();
            ExampleText.Content = example.ExempleText();
            Answer.Clear();
        }

        private void Start(object sender, RoutedEventArgs e)
        {
            GenerateNewExample();
        }

        private void Check(object sender, RoutedEventArgs e)
        {
            if (example == null)
            {
                ExampleText.Content = "Нажмите кнопку старт";
                return;
            }

            if (int.TryParse(Answer.Text, out int answer))
            {
                if (example.Equal(answer))
                    ExampleText.Content = "Верно ебать";
                else
                    ExampleText.Content = "Ебать ты тупой";
            }
            else
            {
                ExampleText.Content = "Не хуйня";
                GenerateNewExample();
            }  
        }
    }
}