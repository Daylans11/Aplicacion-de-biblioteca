using Capa.Datos;
using Capa.Negocios;
using Microsoft.Reporting.WinForms;
using System;
using System.Data;
using System.Windows.Forms;

namespace Capa.Presentacion
{
    public partial class ReporteFactura : Form
    {
        public string Estado { get; set; }
        public int id_prestamo { get; set; }

        public ReporteFactura()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

        }

        private void ReporteFactura_Load(object sender, EventArgs e)
        {
            try
            {
                // 1️⃣ Obtener datos
                Detalle_PrestamosBL bl = new Detalle_PrestamosBL();
                var data = bl.ReportePorPrestamo(id_prestamo);

                // 2️⃣ Asignar DataSource
                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(
                    new ReportDataSource("DataSet1", data)
                );

                // 3️⃣ Parámetros en un solo llamado
                reportViewer1.LocalReport.SetParameters(new ReportParameter[]
                {
                    new ReportParameter("Estado",  Estado),
                    new ReportParameter("Usuario", Sesion.Usuario)

                });

                // 4️⃣ Refrescar una sola vez
                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el reporte: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void btnCerrar_Click(object sender, EventArgs e)
        {
            FormPrestamos frm = new FormPrestamos();
            frm.Show();
            this.Hide();
        }
    }
}