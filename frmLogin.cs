using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Logica_Negocio;

namespace Pantallas_Sistema_Facturacion
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void materialRaisedButton1_Click(object sender, EventArgs e)
        {
            if (TxtUsuario.Text != "" && TxtPasword.Text != string.Empty) //validamos que usuario y la clave no están vacíos
            {
                // Creamos el objeto a partir de la clase Cls_Validar_Usuario
                Cls_Validar_Usuario Obj_validar = new Cls_Validar_Usuario();

                // asignamos valores a los atributos
                Obj_validar.C_StrClave = TxtPasword.Text;
                Obj_validar.C_StrUsuario = TxtUsuario.Text;

                Obj_validar.ValidarUsuario(); // ejecutamos el metodo de validacion

                if (Obj_validar.C_IdEmpleado != 0)
                {
                    MessageBox.Show("Datos de verificacion Validos "); // mostramos mensaje
                    FrmPrincipal frmpal = new FrmPrincipal(); // Creamos el objeto del formulario frmPrincipal
                    this.Hide(); // ocultamos el formulario login
                    frmpal.Show(); // mostramos el formulario principal
                }
                else
                {
                    MessageBox.Show("USUARIOS Y CLAVE NO ENCONTRADOS");
                    TxtUsuario.Text = "";
                    TxtUsuario.Focus();
                    TxtPasword.Text = "";
                }
            }
            else
            {
                MessageBox.Show("Debes ingresar un usuario y una clave");
            }


        }

        private void materialRaisedButton3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
