using jescobarS5.Models;

namespace jescobarS5.Views;

public partial class vPersona : ContentPage
{
	public vPersona()
	{
		InitializeComponent();
	}

    private void btnAgregar_Clicked(object sender, EventArgs e)
    {
        lblMensaje.Text = "";
        App.personRepo.AddNewPerson(txtPersona.Text);
        lblMensaje.Text = App.personRepo.mensaje;
    }

    private void btnListar_Clicked(object sender, EventArgs e)
    {

        lblMensaje.Text = "";
        List<Persona> person=App.personRepo.GetAllPeople();
        listarPersonas.ItemsSource = person;
    }
}