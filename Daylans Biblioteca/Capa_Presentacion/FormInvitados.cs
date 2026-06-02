using Capa.Datos;
using Capa.Negocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Capa.Presentacion
{
    public partial class FormInvitados : Form
    {
        LibrosBL bl = new LibrosBL();
        public FormInvitados()
        {
            InitializeComponent();
        }

        private void LibrosInvitados_Load(object sender, EventArgs e)
        {
            CargarLibros();
            EstiloDgv();
        }

        void CargarLibros()
        {
            dgvLibros.DataSource = bl.Listar();
            FormatoDgv();
        }

        private void FormInvitados_Load(object sender, EventArgs e)
        {
            try
            {
                CargarLibros();
                EstiloDgv();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {

        }

        void FormatoDgv()
        {
            if (dgvLibros.Columns.Count == 0) return;

            if (dgvLibros.Columns.Contains("id_libro"))
                dgvLibros.Columns["id_libro"].Visible = false;

            if (dgvLibros.Columns.Contains("estado"))
                dgvLibros.Columns["estado"].Visible = false;

            if (dgvLibros.Columns.Contains("titulo_libro"))
                dgvLibros.Columns["titulo_libro"].HeaderText = "Título";

            if (dgvLibros.Columns.Contains("nombre_autor"))
                dgvLibros.Columns["nombre_autor"].HeaderText = "Autor";

            if (dgvLibros.Columns.Contains("nombre_genero"))
                dgvLibros.Columns["nombre_genero"].HeaderText = "Género";
        }

        void EstiloDgv()
        {
            dgvLibros.BorderStyle = BorderStyle.None;
            dgvLibros.BackgroundColor = Color.White;
            dgvLibros.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvLibros.EnableHeadersVisualStyles = false;

            dgvLibros.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 30, 30);
            dgvLibros.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLibros.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgvLibros.ColumnHeadersHeight = 35;

            dgvLibros.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvLibros.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);

            dgvLibros.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvLibros.DefaultCellStyle.SelectionForeColor = Color.White;

            dgvLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLibros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvLibros.MultiSelect = false;
            dgvLibros.ReadOnly = true;

            dgvLibros.RowHeadersVisible = false;
            dgvLibros.AllowUserToAddRows = false;
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Inicio login = new Inicio();
            login.Show();
            this.Hide();
        }
    }
}
