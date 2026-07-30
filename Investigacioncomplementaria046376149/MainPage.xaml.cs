namespace Investigacioncomplementaria046376149
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            if (int.TryParse(txtNumero.Text, out int numero) && numero > 0)
            {
                int cuadrado = numero * numero;
                int cubo = numero * numero * numero;

                lblResultado.Text = $"Cuadrado: {cuadrado}\nCubo: {cubo}";
            }
            else
            {
                lblResultado.Text = "Ingrese un número entero positivo válido.";
            }
        }
    }
}