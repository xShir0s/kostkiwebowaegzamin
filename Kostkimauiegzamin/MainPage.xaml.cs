using Microsoft.Maui.Controls;

namespace Kostkimauiegzamin
{
    public partial class MainPage : ContentPage
    {
        Random random = new Random();

        string[] Tab = new string[6] { "one.png", "two.png", "three.png", "four.png", "five.png", "six.png" };
        int suma;
        int Wynik = 0;
        public MainPage()
        {
            InitializeComponent();
        }

        private void roll(object? sender, EventArgs e)
        {
            int one = random.Next(1, 7), two = random.Next(1, 7), three = random.Next(1, 7), four = random.Next(1, 7), five = random.Next(1, 7), six = random.Next(1, 7);
            One.Source = Tab[one - 1];
            Two.Source = Tab[two - 1];
            Three.Source = Tab[three - 1];
            Four.Source = Tab[four - 1];
            Five.Source = Tab[five - 1];
            Six.Source = Tab[six - 1];
            suma = one + two + three + four + five + six;
            Current.Text = $"Wynik Tego losowania: {suma}";
          
            Wynik = Wynik + suma;
            Total.Text = $"Wynik Gry: {Wynik}";

        }
        private void Reset(object? sender, EventArgs e)
        {
            Total.Text = "Wynik Gry: 0";
            Wynik = 0;
            One.Source = "questionmark.png";
            Two.Source = "questionmark.png";
            Three.Source = "questionmark.png";
            Four.Source = "questionmark.png";
            Five.Source = "questionmark.png";
            Six.Source = "questionmark.png";

        }

    }
}
