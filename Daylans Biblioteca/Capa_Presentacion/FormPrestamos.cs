using Capa.Entidades;
using Capa.Negocios;
using CapaNegocios;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Capa.Presentacion
{
    public partial class FormPrestamos : Form
    {
        int idLibro = 0;
        int idPrestamoSeleccionado = 0;
        List<DetallePrestamo> listaDetalle = new List<DetallePrestamo>();

        public FormPrestamos()
        {
            InitializeComponent();
            this.AutoSize = true;
            this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void FormPrestamos_Load(object sender, EventArgs e)
        {
            ConfigurarDetalle();
            CargarPrestamos();
            CargarLectores();

            cboLector.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboLector.AutoCompleteSource = AutoCompleteSource.ListItems;

            txtUsuario.Text = Sesion.Usuario;
            txtUsuario.Enabled = false;

            EstiloDataGrid(dgvPrestamos);
            EstiloDataGrid(dgvDetalle);
            FormatoPrestamos();
        }

        private void CargarLectores()
        {
            LectoresBL bl = new LectoresBL();
            cboLector.DataSource = bl.Listar();
            cboLector.DisplayMember = "Nombre";   
            cboLector.ValueMember = "IdLector";
        }

        private void CargarPrestamos()
        {
            PrestamoBL bl = new PrestamoBL();
            dgvPrestamos.DataSource = bl.MostrarPrestamos();
            FormatoPrestamos();
        }

        private void ConfigurarDetalle()
        {
            dgvDetalle.Columns.Clear();
            dgvDetalle.Columns.Add("id_libro", "id_libro");
            dgvDetalle.Columns.Add("libro", "Libro");
            dgvDetalle.Columns["id_libro"].Visible = false;
        }

        private void FormatoPrestamos()
        {
            if (dgvPrestamos.Columns.Count == 0) return;

            if (dgvPrestamos.Columns.Contains("id_prestamo"))
                dgvPrestamos.Columns["id_prestamo"].Visible = false;

            if (dgvPrestamos.Columns.Contains("fecha_prestamo"))
                dgvPrestamos.Columns["fecha_prestamo"].HeaderText = "Fecha Préstamo";

            if (dgvPrestamos.Columns.Contains("fecha_entrega"))
                dgvPrestamos.Columns["fecha_entrega"].HeaderText = "Entrega";

            if (dgvPrestamos.Columns.Contains("fecha_devolucion"))
                dgvPrestamos.Columns["fecha_devolucion"].HeaderText = "Devolución";

            if (dgvPrestamos.Columns.Contains("nombre_lector"))
                dgvPrestamos.Columns["nombre_lector"].HeaderText = "Lector";

            if (dgvPrestamos.Columns.Contains("usuario"))
                dgvPrestamos.Columns["usuario"].HeaderText = "Usuario";

            if (dgvPrestamos.Columns.Contains("estado"))
                dgvPrestamos.Columns["estado"].HeaderText = "Estado";
        }

        private void EstiloDataGrid(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.FromArgb(245, 255, 245);
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.EnableHeadersVisualStyles = false;

            // 🟢 HEADER
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 100, 50);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersHeight = 35;

            // ⚪ FILAS
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);

            // 🟢 FILAS ALTERNAS
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(220, 245, 220);

            // 🟡 SELECCIÓN dorado
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(180, 120, 40);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;

            // 📏 AJUSTES
            dgv.RowTemplate.Height = 28;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.GridColor = Color.FromArgb(180, 220, 180);
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
        }

        private void Limpiar()
        {
            listaDetalle.Clear();

            if (dgvDetalle.DataSource != null)
                dgvDetalle.DataSource = null;
            else
                dgvDetalle.Rows.Clear();

            ConfigurarDetalle();

            txtLibro.Clear();
            txtUsuario.Text = Sesion.Usuario;
            cboLector.SelectedIndex = -1;
            dtpFechaPrestamo.Value = DateTime.Now;
            dtpFechaEntrega.Value = DateTime.Now;
            idLibro = 0;
        }

        private void btnBuscarLibro_Click(object sender, EventArgs e)
        {
            FrmBuscarLibro frm = new FrmBuscarLibro();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtLibro.Text = frm.TituloLibro;
                idLibro = frm.IdLibro;
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (idLibro == 0)
            {
                MessageBox.Show("Seleccione un libro", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvDetalle.DataSource = null;

            if (dgvDetalle.Columns.Count == 0)
                ConfigurarDetalle();

            listaDetalle.Add(new DetallePrestamo { id_libro = idLibro });
            dgvDetalle.Rows.Add(idLibro, txtLibro.Text);

            idLibro = 0;
            txtLibro.Clear();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cboLector.SelectedValue == null)
            {
                MessageBox.Show("Selecciona un lector", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (listaDetalle.Count == 0)
            {
                MessageBox.Show("Agrega al menos un libro", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Prestamo p = new Prestamo()
                {
                    fecha_prestamo = dtpFechaPrestamo.Value.Date,
                    id_lector = Convert.ToInt32(cboLector.SelectedValue),
                    fecha_entrega = dtpFechaEntrega.Value.Date,
                    fecha_devolucion = dtpFechaEntrega.Value.Date,
                    id_usuario = Sesion.IdUsuario,
                    estado = "Prestado"
                };

                PrestamoBL bl = new PrestamoBL();
                bl.InsertarPrestamo(p, listaDetalle);

                MessageBox.Show("Préstamo guardado correctamente ✅", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Limpiar();
                CargarPrestamos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnDevolucion_Click(object sender, EventArgs e)
        {
            if (dgvPrestamos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un préstamo primero", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string estado = dgvPrestamos.CurrentRow.Cells["estado"].Value.ToString();

            if (estado.ToLower() == "devuelto")
            {
                MessageBox.Show("Este préstamo ya fue devuelto", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idPrestamo = Convert.ToInt32(
                dgvPrestamos.CurrentRow.Cells["id_prestamo"].Value);

            DialogResult resultado = MessageBox.Show(
                "¿El usuario ha devuelto el libro?",
                "Confirmar devolución",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    PrestamoBL bl = new PrestamoBL();
                    bl.RegistrarDevolucion(idPrestamo);

                    MessageBox.Show("Libro devuelto correctamente ✅", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    CargarPrestamos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al registrar devolución: " + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnFactura_Click(object sender, EventArgs e)
        {
            if (dgvPrestamos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un préstamo", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idPrestamo = Convert.ToInt32(
                dgvPrestamos.CurrentRow.Cells["id_prestamo"].Value);

            string estado = dgvPrestamos.CurrentRow.Cells["estado"].Value.ToString();

            ReporteFactura frm = new ReporteFactura();
            frm.id_prestamo = idPrestamo;
            frm.Estado = estado;
            frm.ShowDialog();
        }

        private void btnLectores_Click(object sender, EventArgs e)
        {
            FrmLectores frm = new FrmLectores();
            frm.ShowDialog();
        }

        private void btnLibros_Click(object sender, EventArgs e)
        {
            FrmLibros frm = new FrmLibros();
            frm.ShowDialog();
        }

        private void dgvPrestamos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dgvPrestamos.Rows[e.RowIndex];

            if (fila.Cells["id_prestamo"].Value == null)
            {
                MessageBox.Show("No se pudo obtener el préstamo");
                return;
            }

            int idPrestamo = Convert.ToInt32(fila.Cells["id_prestamo"].Value);

            PrestamoBL bl = new PrestamoBL();
            dgvDetalle.DataSource = bl.MostrarDetalle(idPrestamo);

            idPrestamoSeleccionado = idPrestamo;
            listaDetalle.Clear();
        }

        private void dgvDetalle_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}