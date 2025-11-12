using jescobarS5.Models;
using System;
using System.Collections.Generic;

namespace jescobarS5.Views
{
    public partial class vPersona : ContentPage
    {
        // Variable para guardar la persona que se está editando
        private Persona personaEditando = null;

        public vPersona()
        {
            InitializeComponent();
        }

        // ➕ Agregar o actualizar persona
        private void btnAgregar_Clicked(object sender, EventArgs e)
        {
            lblMensaje.Text = "";

            string nombre = txtPersona.Text;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                lblMensaje.Text = "Ingrese un nombre válido.";
                return;
            }

            // Si no hay persona en edición, se agrega una nueva
            if (personaEditando == null)
            {
                App.personRepo.AddNewPerson(nombre);
                lblMensaje.Text = App.personRepo.mensaje;
            }
            else
            {
                // Si hay persona en edición, se actualiza
                personaEditando.Name = nombre;
                App.personRepo.UpdatePerson(personaEditando.Id, nombre);
                lblMensaje.Text = App.personRepo.mensaje;

                // Resetear el estado
                personaEditando = null;
                btnAgregar.Text = "Agregar Persona";
                btnAgregar.BackgroundColor = Color.FromArgb("#512DA8");
            }

            txtPersona.Text = string.Empty;
            
        }

        // 📋 Listar personas
        private void btnListar_Clicked(object sender, EventArgs e)
        {
            lblMensaje.Text = "";
            RefrescarLista();
        }

        // ✏️ Editar persona (desde botón en la lista)
        private void btnEditar_Clicked(object sender, EventArgs e)
        {
            var boton = sender as Button;
            var persona = boton?.CommandParameter as Persona;

            if (persona != null)
            {
                personaEditando = persona;
                txtPersona.Text = persona.Name;

                btnAgregar.Text = "Actualizar Persona";
                btnAgregar.BackgroundColor = Color.FromArgb("#FFA000");
                lblMensaje.Text = $" Editando ID {persona.Id}";
            }
        }

        // 🗑 Eliminar persona (desde botón en la lista)
        private async void btnEliminar_Clicked(object sender, EventArgs e)
        {
            var boton = sender as Button;
            int id = (int)boton.CommandParameter;

            bool confirmar = await DisplayAlert("Confirmar", "¿Deseas eliminar esta persona?", "Sí", "No");

            if (confirmar)
            {
                App.personRepo.DeletePerson(id);
                lblMensaje.Text = App.personRepo.mensaje;
                RefrescarLista();
            }
        }

        // 🔄 Refrescar la lista
        private void RefrescarLista()
        {
            List<Persona> personas = App.personRepo.GetAllPeople();
            listarPersonas.ItemsSource = personas;
            lblMensaje.Text = $"Personas registradas: {personas.Count}";
        }
    }
}

