namespace esanchezT1.Views;

public partial class Login : ContentPage
{
	public Login()
	{
		InitializeComponent();
	}

    private void btnIngresar_Clicked(object sender, EventArgs e)
    {
		try
        {
            if (txtUsuario.Text == "admin" && txtClave.Text == "1234")
            {
                Navigation.PushAsync(new Registro());
            }
            else
            {
               DisplayAlert("Error", "Usuario o contraseña incorrectos", "OK");
            }
        }
		catch (Exception ex)
        {
            DisplayAlert("Error", $"Ocurrió un error: {ex.Message}", "OK");
        }

    }
}