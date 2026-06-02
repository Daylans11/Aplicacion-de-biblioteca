using Capa.Entidades;
using Capa.Negocios;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static Capa.Entidades.Libros;

namespace Capa.Presentacion
{
    public partial class FrmLibros : Form
    {
        int idSeleccionado = 0;
        LibrosBL bl = new LibrosBL();

        public FrmLibros()
        {
            InitializeComponent();
            this.AutoSize = true;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void FrmLibros_Load(object sender, EventArgs e)
        {
            txtUsuario.Text = Sesion.Usuario;
            txtUsuario.Enabled = false;

            EstiloDgvLibros();
            CargarCombos();
            Listar();

            if (Sesion.Rol == "3")
            {
                btnEliminar.Visible = false;
                btnEditar.Visible = false;
            }
        }

        private void Listar()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = bl.Listar();

            if (dataGridView1.Columns.Count == 0) return;

            // 🔒 Ocultar
            dataGridView1.Columns["id_libro"].Visible = false;
            dataGridView1.Columns["estado"].Visible = false;

            // 📝 Renombrar
            dataGridView1.Columns["titulo_libro"].HeaderText = "Título";
            dataGridView1.Columns["nombre_genero"].HeaderText = "Género";
            dataGridView1.Columns["nombre_autor"].HeaderText = "Autor";
            dataGridView1.Columns["isbn"].HeaderText = "ISBN";
            dataGridView1.Columns["cant_paginas"].HeaderText = "Páginas";
            dataGridView1.Columns["ubicacion"].HeaderText = "Ubicación";
            dataGridView1.Columns["stock"].HeaderText = "Stock";
            dataGridView1.Columns["usuario_registro"].HeaderText = "Usuario";
            dataGridView1.Columns["fecha_creacion"].HeaderText = "Fecha";

            // 🔥 TÍTULO en negrita
            dataGridView1.Columns["titulo_libro"].DefaultCellStyle.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);

            // 🎯 CENTRAR numéricos
            dataGridView1.Columns["stock"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            dataGridView1.Columns["cant_paginas"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // 📅 FORMATO fecha
            dataGridView1.Columns["fecha_creacion"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridView1.Columns["fecha_creacion"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // 📏 TAMAÑO columnas
            dataGridView1.Columns["titulo_libro"].FillWeight = 180;
            dataGridView1.Columns["nombre_genero"].FillWeight = 90;
            dataGridView1.Columns["nombre_autor"].FillWeight = 110;
            dataGridView1.Columns["isbn"].FillWeight = 100;
            dataGridView1.Columns["cant_paginas"].FillWeight = 60;
            dataGridView1.Columns["ubicacion"].FillWeight = 80;
            dataGridView1.Columns["stock"].FillWeight = 50;
            dataGridView1.Columns["usuario_registro"].FillWeight = 80;
            dataGridView1.Columns["fecha_creacion"].FillWeight = 80;

            // 🔥 COLOR stock
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["stock"].Value != null)
                {
                    int stock = Convert.ToInt32(row.Cells["stock"].Value);
                    row.Cells["stock"].Style.ForeColor =
                        stock <= 3 ? Color.Red : Color.Green;
                }
            }
        }

        private void EstiloDgvLibros()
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

            // 🟡 SELECCIÓN dorado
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

        private void CargarCombos()
        {
            cboGenero.DataSource = new GenerosBL().Listar();
            cboGenero.DisplayMember = "NombreGenero";
            cboGenero.ValueMember = "IdGenero";

            cboAutor.DataSource = new AutorBL().ListarAutores();
            cboAutor.DisplayMember = "nombre_autor";
            cboAutor.ValueMember = "id_autor";

            cboUbicacion.DataSource = new UbicacionBL().ListarUbicaciones();
            cboUbicacion.DisplayMember = "id_ubicacion";
            cboUbicacion.ValueMember = "id_ubicacion";
        }

        private void Limpiar()
        {
            idSeleccionado = 0;

            txtTitulo.Clear();
            txtISBN.Clear();
            txtPaginas.Clear();
            txtStock.Clear();

            if (cboGenero.Items.Count > 0) cboGenero.SelectedIndex = 0;
            if (cboAutor.Items.Count > 0) cboAutor.SelectedIndex = 0;
            if (cboUbicacion.Items.Count > 0) cboUbicacion.SelectedIndex = 0;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

            if (fila.Cells["id_libro"].Value == null) return;

            idSeleccionado = Convert.ToInt32(fila.Cells["id_libro"].Value);

            txtTitulo.Text = fila.Cells["titulo_libro"].Value?.ToString();
            txtISBN.Text = fila.Cells["isbn"].Value?.ToString();
            txtPaginas.Text = fila.Cells["cant_paginas"].Value?.ToString();
            txtStock.Text = fila.Cells["stock"].Value?.ToString();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show("Ingresa el título del libro", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Libro l = new Libro()
                {
                    titulo_libro = txtTitulo.Text,
                    id_genero = Convert.ToInt32(cboGenero.SelectedValue),
                    id_autor = Convert.ToInt32(cboAutor.SelectedValue),
                    isbn = txtISBN.Text,
                    cant_paginas = Convert.ToInt32(txtPaginas.Text == "" ? "0" : txtPaginas.Text),
                    id_ubicacion = Convert.ToInt32(cboUbicacion.SelectedValue),
                    stock = Convert.ToInt32(txtStock.Text == "" ? "0" : txtStock.Text),
                    id_usuario = Sesion.IdUsuario,
                    estado = true
                };

                bl.Insertar(l);

                MessageBox.Show("Libro guardado correctamente ✅", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Limpiar();
                Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado <= 0)
            {
                MessageBox.Show("Selecciona un libro primero", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Libro l = new Libro()
                {
                    id_libro = idSeleccionado,
                    titulo_libro = txtTitulo.Text,
                    id_genero = Convert.ToInt32(cboGenero.SelectedValue),
                    id_autor = Convert.ToInt32(cboAutor.SelectedValue),
                    isbn = txtISBN.Text,
                    cant_paginas = Convert.ToInt32(txtPaginas.Text == "" ? "0" : txtPaginas.Text),
                    id_ubicacion = Convert.ToInt32(cboUbicacion.SelectedValue),
                    stock = Convert.ToInt32(txtStock.Text == "" ? "0" : txtStock.Text),
                    estado = true
                };

                bl.Actualizar(l);

                MessageBox.Show("Libro actualizado correctamente ✅", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Limpiar();
                Listar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado <= 0)
            {
                MessageBox.Show("Selecciona un libro primero", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resultado = MessageBox.Show(
                "¿Estás seguro de eliminar este libro?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                try
                {
                    bl.Eliminar(idSeleccionado);

                    MessageBox.Show("Libro eliminado correctamente ✅", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Limpiar();
                    Listar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormPrestamos frm = new FormPrestamos();
            frm.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void txtBuscar_TextChanged(object sender, EventArgs e) { }
        private void cboOrdenar_SelectedIndexChanged_1(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void cboFiltroGenero_SelectedIndexChanged(object sender, EventArgs e) { }

        private void button5_Click(object sender, EventArgs e)
        {
            Limpiar();
        }
    }
}