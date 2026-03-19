using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace PELICULAS
{
    public partial class frmPeliculas : Form
    {
        
        System.Data.OleDb.OleDbConnection conBD = new System.Data.OleDb.OleDbConnection();
        String sAccion = "";

        public frmPeliculas()
        {
            InitializeComponent();
        }

    
        public void abrirConexion()
        {
            conBD.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\rodri\Desktop\3° DS A\Prof.Arcides\MODULO I\PRACTICA 3\Peliculas6376115.accdb; Persist Security Info=False;";
            try
            {
                if (conBD.State == ConnectionState.Closed)
                    conBD.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión " + ex);
            }
        }

        public void cerrarConexion()
        {
            if (conBD.State == ConnectionState.Open)
            {
                conBD.Close();
            }
        }


        private void desactivarAcciones()
        {
            butConsulta.Enabled = false;
            butAlta.Enabled = false;
            butBaja.Enabled = false;
            butModificacion.Enabled = false;
            butAceptar.Enabled = true;
            butCancelar.Enabled = true;
        }

        private void activarAcciones()
        {
            butConsulta.Enabled = true;
            butAlta.Enabled = true;
            butBaja.Enabled = true;
            butModificacion.Enabled = true;
            butAceptar.Enabled = false;
            butCancelar.Enabled = false;
            sAccion = "";
        }

        private void frmPeliculas_Load(object sender, EventArgs e)
        {
            abrirConexion();
        }

        private void butSalir_Click(object sender, EventArgs e)
        {
            cerrarConexion();
            this.Close();
        }

        private void butConsulta_Click(object sender, EventArgs e)
        {
            sAccion = "Consulta";
            desactivarAcciones();
        }

        private void butAlta_Click(object sender, EventArgs e)
        {
            sAccion = "Alta";
            desactivarAcciones();
        }

        private void butBaja_Click(object sender, EventArgs e)
        {
            sAccion = "Baja";
            desactivarAcciones();
        }

        private void butModificacion_Click(object sender, EventArgs e)
        {
            sAccion = "Modificacion";
            desactivarAcciones();
        }

        private void butCancelar_Click(object sender, EventArgs e)
        {
            activarAcciones();
        }

       
        private void butAceptar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(conBD.ConnectionString)) abrirConexion();
            if (conBD.State == ConnectionState.Closed) conBD.Open();

            if (sAccion == "Consulta")
            {
                try
                {
                    if (Convert.ToInt32(txtCodigo.Text) > 0)
                    {
                        
                        String sConsulta = "SELECT * FROM Peliculas WHERE [Codigo] = " + txtCodigo.Text;
                        OleDbCommand oleComando = new OleDbCommand(sConsulta, conBD);
                        OleDbDataReader oleReader = oleComando.ExecuteReader();

                        if (oleReader.Read())
                        {
                            txtTitulo.Text = Convert.ToString(oleReader["Titulo"]);
                            txtMinutos.Text = Convert.ToString(oleReader["Duracion"]);
                        }
                        else
                        {
                            MessageBox.Show("El código introducido no existe");
                        }
                        oleReader.Close();
                    }
                    else
                    {
                        MessageBox.Show("Introducir un código válido antes de consultar");
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Introducir un código antes de consultar");
                }
            }
            else
            {
                if (sAccion == "Alta")
                {
                    try
                    {
                      
                        String sConsulta = "INSERT INTO Peliculas ([Titulo], [Duracion]) "
                            + "VALUES ('" + txtTitulo.Text + "', " + txtMinutos.Text + ")";

                        OleDbCommand oleComando = new OleDbCommand(sConsulta, conBD);
                        oleComando.ExecuteNonQuery();

                        txtCodigo.Text = ""; txtTitulo.Text = ""; txtMinutos.Text = "";
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error en la inserción: " + ex.Message);
                    }
                }
                else
                {
                    if (sAccion == "Baja")
                    {
                        try
                        {
                            String sConsulta = "DELETE FROM Peliculas WHERE [Codigo] = " + txtCodigo.Text;
                            OleDbCommand oleComando = new OleDbCommand(sConsulta, conBD);
                            oleComando.ExecuteNonQuery();

                            txtCodigo.Text = ""; txtTitulo.Text = ""; txtMinutos.Text = "";
                        }
                        catch (Exception ex) { MessageBox.Show("Error en el borrado: " + ex.Message); }
                    }
                    else
                    {
                        if (sAccion == "Modificacion")
                        {
                            try
                            {
                                String sConsulta = "UPDATE Peliculas SET [Titulo]='" + txtTitulo.Text + "', [Duracion]=" + txtMinutos.Text + " WHERE [Codigo]=" + txtCodigo.Text;
                                OleDbCommand oleComando = new OleDbCommand(sConsulta, conBD);
                                oleComando.ExecuteNonQuery();

                                txtCodigo.Text = ""; txtTitulo.Text = ""; txtMinutos.Text = "";
                            }
                            catch (Exception ex) { MessageBox.Show("Error al modificar: " + ex.Message); }
                        }
                    }
                }
            }
            sAccion = "";
            activarAcciones();
        }
    }
}