namespace Ejercicio4_IC_6932084
{
    public partial class MainPage : ContentPage
    {
        
        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
          
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            try

            {
                //convierte el texto en el enrty a un numero entero 
                int numero = int.Parse(numeroEntry.Text);

                if (numero < 0)
                {
                    // si es negativo muestra un mensaje de advertencia y termina el metodo
                    resultadoLabel.Text = "Por favor, ingrese un número entero positivo.";
                    return;
                }

                //calcula el cuadrado del numero
                int cuadrado = numero * numero;

                //calcula el cubo del numero
                int cubo = numero * numero * numero;

                resultadoLabel.Text = $"Cuadrado: {cuadrado}\nCubo: {cubo}";
            }
            catch
            {
                resultadoLabel.Text = "Ingrese un número entero válido.";
            }
        }
    }
}
