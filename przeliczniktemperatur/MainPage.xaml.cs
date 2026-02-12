namespace przeliczniktemperatur
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }



        void OnCounterClicked(object? sender, EventArgs e)
        {

            if (int.TryParse(TemperaturaEntry.Text, out int number))
            {
                WyswietlanieKomunikatow.Text = ($"poprawna liczba {number}");
            }
            else
            {
                WyswietlanieKomunikatow.Text = ($"Blad, niepoprawna liczba {number}");
            }


            if (TemperaturaEntry != null)
            {
                WyswietlanieKomunikatow.Text = " ";
            }
            else
            {
                WyswietlanieKomunikatow.Text = $" ";
            }

        }


        /*
         nazwa funkcji: OnCounterClicked 
        opis funkcji: sprawdza czy to co wpisujemy w entry jest liczbą oraz
        sprawdza czy entry nie jest puste
        parametry: brak
        zwracany typ i opis: brak
        autor: 31 Kacper Wandzak
         */

    }
}
