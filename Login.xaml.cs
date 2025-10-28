namespace kvalladaresS2;

public partial class Login : ContentPage
{
	public Login()
    {
        InitializeComponent();
    }
    string usuariof = "uisrael";
    string contrasenaf = "2025";
    public Login(string usuario, string contrasena)
    {
        InitializeComponent();
        this.usuariof = usuario;
        this.contrasenaf = contrasena;
    }

    private void btniniciar_Clicked(object sender, EventArgs e)
    {
        if (txtusuario.Text == usuariof && txtcontrasena.Text == contrasenaf)
        {
            using Task _ = Navigation.PushAsync(new MainPage(usuariof));
        }
        else
        {
            DisplayAlert("Alerta", "USUARIO INCORRECTO", "OK");
        }
    }

    private async void btnregistro_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert("Acerca De", "Esta aplicación fue desarrollada por Valladares Katya en 7MO B.", "OK");
    }
}