using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace esanchezT1.Views;

public partial class Registro : ContentPage
{
    public string Identificacion { get; set; }
    public string NumeroIdentificacion { get; set; }
    public string ApellidoPaterno { get; set; }
    public string ApellidoMaterno { get; set; }
    public string Nombres { get; set; }
    public string Telefono { get; set; }
    public string Correo { get; set; }
    public string Carrera { get; set; }
    public string Modalidad { get; set; }
    public string Campus { get; set; }
    public Registro()
	{
		InitializeComponent();
	}

    public override string ToString()
    {
        return $"Identificación: {NumeroIdentificacion}\n" +
               $"Apellidos: {ApellidoPaterno} {ApellidoMaterno}\n" +
               $"Nombres: {Nombres}\n" +
               $"Teléfono: {Telefono}\n" +
               $"Correo: {Correo}\n" +
               $"Carrera: {Carrera}\n" +
               $"Modalidad: {Modalidad}\n" +
               $"Campus: {Campus}\n\n";
    }

    private void btnInscripcion_Clicked(object sender, EventArgs e)
    {
		try
		{
            //si no elige el tipo de identificación, no pasa
            if (pkIdentificacion.SelectedIndex < 0)
            {
                DisplayAlert("Error", "Seleccione un tipo de identificación", "OK");           
                return;
            }

            string id = txtId.Text;
            string paterno = txtApellido1.Text;
            string materno = txtApellido2.Text;
            string nombre = txtNombre.Text;
            string telefono = txtTelefono.Text;
            string mail = txtCorreo.Text;

            //si no ingresa numeros de identificación, no pasa
            if (string.IsNullOrEmpty(id))
            {
                DisplayAlert("Error", "Ingrese el número de identificación", "OK");
                txtId.Focus();
                return;
            }

            //si no ingresa los apellidos, no pasa
            if (string.IsNullOrEmpty(paterno))
            {
                DisplayAlert("Error", "Ingrese sus Apellido Paterno", "OK");
                txtApellido1.Focus();
                return;
            }

            if (string.IsNullOrEmpty(materno))
            {
                DisplayAlert("Error", "Ingrese sus Apellido Materno", "OK");
                txtApellido2.Focus();
                return;
            }

            //si no ingresa los nombres, no pasa
            if (string.IsNullOrEmpty(nombre))
            {
                DisplayAlert("Error", "Ingrese sus Nombres", "OK");
                txtNombre.Focus();
                return;
            }

            if (!txtApellido1.Text.All(char.IsLetter) || !txtApellido2.Text.All(char.IsLetter) || !txtNombre.Text.All(c => char.IsLetter(c) || c == ' '))
            {
                DisplayAlert("Error", "Los Nombres y Apellidos deben contener solo letras", "OK");
                return;
            }

            //si no ingresa el telefono, no pasa
            if (string.IsNullOrEmpty(telefono))
            {
                DisplayAlert("Error", "Ingrese su Númerode Teléfono", "OK");
                txtTelefono.Focus();
                return;
            }

            if (string.IsNullOrEmpty(mail))
            {
                DisplayAlert("Error", "Debe ingresar su Correo Electrónico", "OK");
                txtCorreo.Focus();
                return;
            }

            //si no ingresa correo valido, no pasa
            if (string.IsNullOrEmpty(mail) || !mail.Contains("@"))
            {
                DisplayAlert("Error", "Ingrese un Correo Válido.", "OK");
                return;
            }

            if (txtCorreo.Text != txtConfirmarCorreo.Text)
            {
                DisplayAlert("Error", "Los correos no coinciden", "OK");
                return;
            }

            if (pkCarrera.SelectedIndex < 0)
            {
                DisplayAlert("Error", "Seleccione su Carrera", "OK");
                return;
            }

            if (pkModalidad.SelectedIndex < 0)
            {
                DisplayAlert("Error", "Seleccione su Modalidad de Estudio", "OK");
                return;
            }

            if (pkCampus.SelectedIndex < 0)
            {
                DisplayAlert("Error", "Seleccionar Campus", "OK");
                return;
            }

            // Crear objeto
            var inscripcion = new Registro
            {
                NumeroIdentificacion = txtId.Text,
                ApellidoPaterno = txtApellido1.Text,
                ApellidoMaterno = txtApellido2.Text,
                Nombres = txtNombre.Text,
                Telefono = txtTelefono.Text,
                Correo = txtCorreo.Text,
                Carrera = pkCarrera.SelectedItem?.ToString(),
                Modalidad = pkModalidad.SelectedItem?.ToString(),
                Campus = pkCampus.SelectedItem?.ToString()
            };

            // Guardar en un archivo de texto
            string ruta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "inscripcion.txt");
            string datos = inscripcion.ToString();
            File.WriteAllText(ruta, datos);

            DisplayAlert("Éxito", $"Inscripción guardada en:\n{ruta}", "OK");

        }
		catch (Exception ex)
		{
            DisplayAlert("Error", $"Ocurrió un error: {ex.Message}", "OK");
        }

    }

    private void pkIdentificacion_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (pkIdentificacion.SelectedIndex == 0)
        {
            txtId.Placeholder = "Ingrese CI (10 números)";
            txtId.MaxLength = 10;
        }
        else
        {
            txtId.Placeholder = "Ingrese Pasaporte"; //si es pasaporte
        }

        txtId.Text = string.Empty; // limpia al cambiar tipo

    }

    private void txtId_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (string.IsNullOrEmpty(e.NewTextValue))
            return;

        string nuevoTexto = e.NewTextValue;

        //dependiendo del tipo de identificación
        if (pkIdentificacion.SelectedItem != null)
        {
            string tipo = pkIdentificacion.SelectedItem.ToString().ToUpper();

            if (tipo == "CEDULA")
            {
                //solo números
                nuevoTexto = new string(nuevoTexto.Where(char.IsDigit).ToArray());
            }
            else if (tipo == "PASAPORTE")
            {
                //permitir números y letras
                nuevoTexto = new string(nuevoTexto.Where(c => char.IsLetterOrDigit(c)).ToArray());
            }
        }

        // Actualizar solo si se modificó el texto
        if (nuevoTexto != e.NewTextValue)
            txtId.Text = nuevoTexto;

    }
}