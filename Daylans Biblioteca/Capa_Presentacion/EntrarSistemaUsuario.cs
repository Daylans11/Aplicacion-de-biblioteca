using Capa.Entidades;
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
    public partial class EntrarSistemaUsuario : Form
    {
        LoginBL bl = new LoginBL();

        public EntrarSistemaUsuario()
        {
            InitializeComponent();
            this.AutoSize = true;
            this.StartPosition = FormStartPosition.CenterScreen;

            // 🔥 OCULTAR CONTRASEÑA CON ASTERISCOS
            txtClave.PasswordChar = '*';
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void EntrarSistemaUsuario_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Ingresa tu usuario", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtClave.Text))
            {
                MessageBox.Show("Ingresa tu contraseña", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var user = bl.Validar(txtUsuario.Text, txtClave.Text);

            if (user != null)
            {
                Sesion.IdUsuario = user.IdUsuario;
                Sesion.Usuario = user.NombreUsuario;
                Sesion.Rol = user.IdRol.ToString();

                if (Sesion.Rol == "1") // Administrador
                {
                    // puede hacer todo
                }
                else if (Sesion.Rol == "3") // Empleado
                {
                    // restringir cosas
                }

                FormPrestamos frm = new FormPrestamos();
                frm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos", "Acceso denegado",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            Inicio login = new Inicio();
            login.Show();
            this.Hide();
        }
    }
}