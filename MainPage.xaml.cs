namespace MauiApp1
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try
            {

                double etanol = double.Parse(txt_etanol.Text);
                double gasolina = double.Parse(txt_gasolina.Text);
                string msg = "";

                if (etanol <= gasolina * 0.7) {

                    msg = "o etanol está compensando";

                }
                else
                {
                    msg = "a gasolina está compensando";
                }

                DisplayAlert("Calculado", msg, "ok");




            }
            catch (Exception ex) {

                DisplayAlert("ops", ex.Message, "fechar");

            }

        }
    }

}
