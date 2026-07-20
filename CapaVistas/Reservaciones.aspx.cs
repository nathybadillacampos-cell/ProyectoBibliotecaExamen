using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace AppBiblioteca.CapaVistas
{
    public partial class Reservaciones : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LlenarGrid();
        }

        protected void LlenarGrid()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Reservacion", con))
            {
                con.Open();

                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    GridView1.DataSource = rdr;
                    GridView1.DataBind();
                }
            }
        }

        protected void IngresarReservacion()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO Reservacion(IdLibro, cedulaUsuario, fecha_reserva) VALUES(@libro,@cedula,@fecha)", con))
            {
                cmd.Parameters.AddWithValue("@libro", Convert.ToInt32(txtLibro.Text));
                cmd.Parameters.AddWithValue("@cedula", txtCedula.Text);
                cmd.Parameters.AddWithValue("@fecha", Convert.ToDateTime(txtFecha.Text));

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LlenarGrid();
        }

        protected void ConsultarReservacion()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT * FROM Reservacion WHERE IdLibro = @libro", con))
            {
                cmd.Parameters.AddWithValue("@libro", Convert.ToInt32(txtLibro.Text));

                con.Open();

                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    GridView1.DataSource = rdr;
                    GridView1.DataBind();
                }
            }
        }

        protected void ActualizarReservacion()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE Reservacion SET cedulaUsuario=@cedula, fecha_reserva=@fecha WHERE IdLibro=@libro", con))
            {
                cmd.Parameters.AddWithValue("@libro", Convert.ToInt32(txtLibro.Text));
                cmd.Parameters.AddWithValue("@cedula", txtCedula.Text);
                cmd.Parameters.AddWithValue("@fecha", Convert.ToDateTime(txtFecha.Text));

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LlenarGrid();
        }

        protected void EliminarReservacion()
        {
            string bd = ConfigurationManager.ConnectionStrings["conexion"].ConnectionString;

            using (SqlConnection con = new SqlConnection(bd))
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM Reservacion WHERE IdLibro=@libro", con))
            {
                cmd.Parameters.AddWithValue("@libro", Convert.ToInt32(txtLibro.Text));

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LlenarGrid();
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            IngresarReservacion();
        }

        protected void btnActualizar_Click(object sender, EventArgs e)
        {
            ActualizarReservacion();
        }

        protected void btnEliminar_Click(object sender, EventArgs e)
        {
            EliminarReservacion();
        }

        protected void btnConsultar_Click(object sender, EventArgs e)
        {
            ConsultarReservacion();
        }
    }
}