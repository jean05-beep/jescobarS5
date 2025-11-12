using jescobarS5.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace jescobarS5.Clases
{
    public class PersonRepository
    {
        string? ruta;
        SQLite.SQLiteConnection? conn;

        public string? mensaje { get; set; }

        private void init()
        {
            if (conn is not null)
                return;
            conn = new(ruta);
            conn.CreateTable<Persona>();
            conn.DeleteAll<Persona>();
            try
            {
                conn.Execute("DELETE FROM sqlite_sequence WHERE name='Persona';");
            }
            catch
            {


            }
        }
        public PersonRepository(string Path)
        {
            ruta = Path;

        }
        public void AddNewPerson(string nombre)
        {
            int result = 0;
            try
            {
                init();
                if (string.IsNullOrEmpty(nombre))
                    throw new Exception("Nombre Requerido");
                Persona persona = new() { Name = nombre };
                result = conn.Insert(persona);
                mensaje = string.Format("Dato Ingresado");
            }
            catch (Exception ex)
            {
                mensaje = string.Format("Error" + ex.Message);
            }
        }
        public List<Persona> GetAllPeople()
        {
            try
            {
                init();
                return conn.Table<Persona>().ToList();
            }
            catch (Exception ex)
            {
                mensaje = string.Format("Error" + ex.Message);
                return new List<Persona>();
            }
        }
        //UPDATE
        public void UpdatePerson(int id, string nombre)
        {
            int result = 0;
            try
            {
                init();
                if (string.IsNullOrEmpty(nombre))
                    throw new Exception("Nombre Requerido");
                Persona persona = new() { Id = id, Name = nombre };
                result = conn.Update(persona);
                mensaje = string.Format("Dato Actualizado");
            }
            catch (Exception ex)
            {
                mensaje = string.Format("Error" + ex.Message);
            }
        }

        //DELETE
         public void DeletePerson(int id)
        {
            try
            {
                init();
                conn.Delete<Persona>(id);
                mensaje = string.Format("Dato Eliminado");
            }
            catch (Exception)
            {

                mensaje = string.Format("Error al eliminar el dato");
            }
        }

    }
}