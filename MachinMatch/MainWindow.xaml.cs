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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            example = new ExampleGenerator();
            ExampleText.Content = example.ExempleText();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (example == null)
                ExampleText.Content = "Нажмите кнопку старт";
            int answer = int.Parse(Answer.Text);
            bool? checkAnswer = example?.Equal(answer);
            if (checkAnswer == true)
                ExampleText.Content = "Верно ебать";
            else
                ExampleText.Content = "Ебать ты тупой";
        }
    }
}