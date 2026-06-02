using Capa.Datos;
using Capa.Entidades;
using Capa.Negocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace Capa.Presentacion
{

    public partial class FrmLectores : Form
    {
        LectoresBL bl = new LectoresBL();
        int idSeleccionado = 0;


        public FrmLectores()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen; 
            EstiloDgvLectores(); 

        }

        private void FrmLectores_Load(object sender, EventArgs e)
        {
            Listar();

            if (Sesion.Rol == "3")
            {
                btnEliminar.Visible = false;
                btnEditar.Visible = false;
            }


            
        }

        private void EstiloDgvLectores()
        {
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.BackgroundColor = Color.FromArgb(245, 255, 245);
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.EnableHeadersVisualStyles = false;

            // 🟢 HEADER
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 100, 50);
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView1.ColumnHeadersHeight = 35;

            // ⚪ FILAS
            dataGridView1.DefaultCellStyle.BackColor = Color.White;
            dataGridView1.DefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30);
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            // 🟢 FILAS ALTERNAS
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(220, 245, 220);

            // 🟡 SELECCIÓN — dorado
            dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 120, 40);
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

            // 📏 AJUSTES
            dataGridView1.RowTemplate.Height = 28;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.GridColor = Color.FromArgb(180, 220, 180);
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.RowHeadersVisible = false;
        }

        private void Lectores_Load(object sender, EventArgs e)
        {
            Listar();
            EstiloDgvLectores(); 

        }

        private void Listar()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = bl.Listar();

            dataGridView1.Columns["IdLector"].Visible = false;
            dataGridView1.Columns["Nombre"].HeaderText = "Nombre";
            dataGridView1.Columns["Direccion"].HeaderText = "Dirección";
            dataGridView1.Columns["Telefono"].HeaderText = "Teléfono";
            dataGridView1.Columns["Email"].HeaderText = "Email";

         }
        private void Limpiar()
        {
            txtNombre.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            idSeleccionado = 0;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Capa.Entidades.Lectores l = new Capa.Entidades.Lectores()
            {
                nombre_lector = txtNombre.Text,
                DireccionLector = txtDireccion.Text,
                TelefonoLector = txtTelefono.Text,
                EmailLector = txtEmail.Text,
                Estado = true
            };

            bl.Insertar(l);

            MessageBox.Show("Lector guardado correctamente");

            Listar();
            Limpiar();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Capa.Entidades.Lectores l = new Capa.Entidades.Lectores()
            {
                IdLector = idSeleccionado,
                nombre_lector = txtNombre.Text,
                DireccionLector = txtDireccion.Text,
                TelefonoLector = txtTelefono.Text,
                EmailLector = txtEmail.Text
            };

            bl.Actualizar(l);

            MessageBox.Show("Lector actualizado");

            Listar();
            Limpiar();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                idSeleccionado = Convert.ToInt32(dataGridView1.CurrentRow.Cells["IdLector"].Value);

                txtNombre.Text = dataGridView1.CurrentRow.Cells["Nombre"].Value.ToString();
                txtDireccion.Text = dataGridView1.CurrentRow.Cells["Direccion"].Value.ToString();
                txtTelefono.Text = dataGridView1.CurrentRow.Cells["Telefono"].Value.ToString();
                txtEmail.Text = dataGridView1.CurrentRow.Cells["Email"].Value.ToString();
            }
        }


        LectoresBL Bl = new LectoresBL();

        public void CargarLectores()
        {
            dataGridView1.DataSource = bl.Listar();
        }

        public void Eliminar(int id)
        {
            string conexion = ConfigurationManager.ConnectionStrings["cn"].ConnectionString;
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                SqlCommand cmd = new SqlCommand("sp_eliminar_lector", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@id", id); // 🔥 CLAVE

                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormPrestamos login = new FormPrestamos();
            login.Show();
            this.Hide();
        }

        private void btnVolver_Click_1(object sender, EventArgs e)
        {
            FormPrestamos frm = new FormPrestamos();
            frm.Show();
            this.Hide();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un lector");
                return;
            }

            if (dataGridView1.CurrentRow.Cells["IdLector"].Value == null)
            {
                MessageBox.Show("No se pudo obtener el ID");
                return;
            }

            DialogResult result = MessageBox.Show(
                "¿Seguro que deseas eliminar este lector?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No)
                return;

            try
            {
                int id = Convert.ToInt32(
                    dataGridView1.CurrentRow.Cells["IdLector"].Value
                );

                LectoresBL bl = new LectoresBL();
                bl.Eliminar(id);

                Listar(); // recarga el DataGrid

                MessageBox.Show("Lector eliminado correctamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
