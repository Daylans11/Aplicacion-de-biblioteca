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
    public partial class Inicio : Form
    {
        LoginBL bl = new LoginBL();

        public class FormBase : Form
        {
            public FormBase()
            {
                this.StartPosition = FormStartPosition.CenterScreen;
            }
        }

        public Inicio()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;

        }

        private void Inicio_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnSistema_Click(object sender, EventArgs e)
        {
            EntrarSistemaUsuario login = new EntrarSistemaUsuario();
            login.Show();
            this.Hide();
        }

        private void tbnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnVisitante_Click(object sender, EventArgs e)
        {
            FormInvitados login = new FormInvitados();
            login.Show();
            this.Hide();

            // FrmLectores login = new FrmLectores();
            // login.Show();
            // this.Hide();

           /* FrmLibros login  = new FrmLibros();
            login.Show();
            this.Hide();*/

           /* FormPrincipal login = new FormPrincipal();
            login.Show();
                this.Hide();*/
        }
    }
}
