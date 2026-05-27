namespace MauiAppMeuCombustivel
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(System.Object sender, System.EventArgs e)
        {
            try
            {
                // Captura dos textos dos campos Marca e Modelo
                string marca = txt_marca.Text;
                string modelo = txt_modelo.Text;

                double etanol = Convert.ToDouble(txt_etanol.Text);
                double gasolina = Convert.ToDouble(txt_gasolina.Text);

                string msg = "";

                if(etanol <= (gasolina * 0.7) )
                {
                    msg = $"O etanol está compensando para o seu {marca} {modelo}.";
                } else
                {
                    msg = $"A gasolina está compensando para o seu {marca} {modelo}.";
                }

                DisplayAlert("Calculado", msg, "OK");

            } catch(Exception ex)
            {
                DisplayAlert("Ops", ex.Message, "Fechar");
            }

        } // Fecha método
    } //Fecha Class
} // Fecha namespace
