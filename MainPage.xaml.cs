namespace kvalladaresS2
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        private string usuarioRecibido;
        private object pickerEstudiante;

        // Constructor que recibe el usuario
        public MainPage(string usuario)
        {
            InitializeComponent();
            usuarioRecibido = usuario;
            Title = $"Bienvenido, {usuarioRecibido}"; // Puedes usarlo en el título de la página
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }

        public MainPage()
        {
            InitializeComponent();

        }

        private async void OnCalcularclicked(object sender, EventArgs e)
        {
            try
            {
                if (pickerEstudiante.SelectedIndex == -1)
                {
                    await DisplayAlert("Error", "Selecciona un estudiante", "ok");
                    return;
                }

                double s1 = Convert.ToDouble(seguimiento1.Text);
                double e1 = Convert.ToDouble(examen1.Text);
                double s2 = Convert.ToDouble(seguimiento2.Text);
                double e2 = Convert.ToDouble(examen2.Text);

                if (s1 < 0 || s1 > 10 || e1 < 0 || e1 > 10 || s2 < 0 || s2 > 10 || e2 < 0 || e2 > 10)
                {
                    await DisplayAlert("Error", "las notas deben ser entre 0 y 10 ", "ok");
                    return;
                }

                double parcial1 = (s1 * 0.3) + (e1 * 0.2);
                double parcial2 = (s2 * 0.3) + (e2 * 0.2);
                double notafinal = parcial1 + parcial2;

                string estado;

                if (notafinal >= 7)
                    estado = "Aprobado";
                else if (notafinal >= 5 && notafinal <= 6.9)
                    estado = "Complementario";
                else
                    estado = "Reprobado";

                string mensaje = $"Nombre: {pickerEstudiante.SelectedItem}\n" +
                                 $"Fecha: {fechapicker.Date.ToString("dd/MM/yyyy")}\n" +
                                 $"Nota Parcial 1: {parcial1:F2}\n" +
                                 $"Nota Parcial 2: {parcial2:F2}\n" +
                                 $"Nota Final: {notafinal:F2}\n" +
                                 $"Estado: {estado}";
                await DisplayAlert("Resultados ", mensaje, "OK");
            }
            catch
            {
                await DisplayAlert("Error", "Debe completar todo los campos correctamente", "OK");
            }
        }

    }

}
