using Capa.Negocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Capa.Presentacion
{
    public partial class FrmBuscarLibro : Form
    {
        public int IdLibro { get; set; }
        public string TituloLibro { get; set; }

        LibrosBL librosBL = new LibrosBL();


        public FrmBuscarLibro()
        {
            InitializeComponent();
            this.AutoSize = true;
            this.StartPosition = FormStartPosition.CenterScreen;

            EstiloDgv();
            FormatoDgv();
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

            dgvLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvLibros.Columns.Contains("titulo_libro"))
                dgvLibros.Columns["titulo_libro"].FillWeight = 40;

            if (dgvLibros.Columns.Contains("nombre_autor"))
                dgvLibros.Columns["nombre_autor"].FillWeight = 25;

            if (dgvLibros.Columns.Contains("nombre_genero"))
                dgvLibros.Columns["nombre_genero"].FillWeight = 25;

            foreach (DataGridViewColumn col in dgvLibros.Columns)
            {
                if (col.Name != "titulo_libro" &&
                    col.Name != "nombre_autor" &&
                    col.Name != "nombre_genero" &&
                    col.Visible)
                {
                    col.FillWeight = 10;
                }
            }
        }

        void EstiloDgv()
        {        
            dgvLibros.BorderStyle = BorderStyle.None;
            dgvLibros.BackgroundColor = Color.FromArgb(245, 255, 245);
            dgvLibros.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvLibros.EnableHeadersVisualStyles = false;

            dgvLibros.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 100, 50);
            dgvLibros.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLibros.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgvLibros.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvLibros.ColumnHeadersHeight = 35;

            dgvLibros.DefaultCellStyle.BackColor = Color.White;
            dgvLibros.DefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30);
            dgvLibros.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            dgvLibros.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(220, 245, 220);

            // 🟡 SELECCIÓN dorado
            dgvLibros.DefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 120, 40);
            dgvLibros.DefaultCellStyle.SelectionForeColor = Color.White;

            // 📏 AJUSTES
            dgvLibros.RowTemplate.Height = 28;
            dgvLibros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLibros.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLibros.MultiSelect = false;
            dgvLibros.ReadOnly = true;
            dgvLibros.GridColor = Color.FromArgb(180, 220, 180);
            dgvLibros.AllowUserToAddRows = false;
            dgvLibros.RowHeadersVisible = false;
        }
        

        private void FrmBuscarLibro_Load(object sender, EventArgs e)
        {
            dgvLibros.DataSource = librosBL.Listar();

        }

        private void btnSeleccionar_Click(object sender, EventArgs e)
        {
            if (dgvLibros.CurrentRow != null)
            {
                TituloLibro = dgvLibros.CurrentRow.Cells["titulo_libro"].Value.ToString();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void dgvLibros_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            IdLibro = Convert.ToInt32(dgvLibros.CurrentRow.Cells["id_libro"].Value);
            TituloLibro = dgvLibros.CurrentRow.Cells["titulo_libro"].Value.ToString();

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
           FormPrestamos login = new FormPrestamos();
            login.Show();
            this.Hide();


        }
    }
}
