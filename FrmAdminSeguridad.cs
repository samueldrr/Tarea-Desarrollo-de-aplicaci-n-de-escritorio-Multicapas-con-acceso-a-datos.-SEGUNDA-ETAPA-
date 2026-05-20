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
    public partial class FrmAdminSeguridad : Form
    {
        public FrmAdminSeguridad()
        {
            InitializeComponent();
        }

        DataTable dt = new DataTable();
        ClsSegurida SeguridadEmpleado = new ClsSegurida();

        private void FrmAdminSeguridad_Load(object sender, EventArgs e)
        {
            Llenar_Combo_Empleados();
        }

        private void Llenar_Combo_Empleados()
        {
            CboEmpleado.DataSource = SeguridadEmpleado.ConsultarEmpleados(); // invocamos metodo de consulta de los empleados
            CboEmpleado.DisplayMember = "StrNombre"; // Informacion del nombre del empleado
            CboEmpleado.ValueMember = "IdEmpleado"; // codigo interno que identifica idempleado
        }
        private void BtnConsultar_Click(object sender, EventArgs e)
        {
            Consultar();

        }

        // función que permite consultar los datos de ingreso de un usuario
        public void Consultar()
        {
            int IdEmpleado = int.Parse(CboEmpleado.SelectedValue.ToString());
            dt = SeguridadEmpleado.Consulta_SeguridadEmpleado(IdEmpleado); // consultamos el empleado con un IdEmpleado especifico

            if (dt.Rows.Count > 0) // si retorna valores de consulta, asignamos los valores a los campos
            {
                foreach (DataRow row in dt.Rows)
                {
                    TxtUsuario.Text = row[0].ToString();
                    TxtClave.Text = row[1].ToString();
                }
            }
            else
            {
                TxtClave.Text = "";
                TxtUsuario.Text = "";
                MessageBox.Show("No se le ha asignado usuario y clave a este Empleado");
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            Guardar();
        }


        // función que permite guardar los datos de ingreso a un usuario
        public void Guardar()
        {
            string mensaje = "";
            if (Validar()) // funcion que Valida la informacion de los campos
            {
                SeguridadEmpleado.C_IdEmpleado = int.Parse(CboEmpleado.SelectedValue.ToString());
                SeguridadEmpleado.C_StrUsuario = TxtUsuario.Text;
                SeguridadEmpleado.C_StrClave = TxtClave.Text;
                SeguridadEmpleado.C_StrUsuarioModifico = "javier";
                mensaje = SeguridadEmpleado.ActualizarSeguridadEmpleado(); // invocamos el metodo de actualizar
                MessageBox.Show(mensaje);
            }
            TxtClave.Text = "";
            TxtUsuario.Text = "";
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            Eliminar();
        }

        // función que permite eliminar los datos de ingreso de un usuario
        public void Eliminar()
        {
            // Preguntamos si esta seguro de borrar el registro
            if (MessageBox.Show($"ESTA SEGURO DE BORRAR EL REGISTRO DE: \n {CboEmpleado.Text}", "CONFIRMACION",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // pasamos el parametro del idEmpleado que vamos a modificar
                SeguridadEmpleado.C_IdEmpleado = int.Parse(CboEmpleado.SelectedValue.ToString());
                string mensaje = SeguridadEmpleado.EliminarSeguridadEmpleado(); // ejecutamos el borrado
                if (mensaje != "")
                    MessageBox.Show(mensaje);
                else
                    MessageBox.Show($"BORRANDO EL REGISTRO");

                TxtClave.Text = "";
                TxtUsuario.Text = "";
            }
        }

        private Boolean Validar()
        {
            if (TxtUsuario.Text == "")
            {
                MessageBox.Show("Debe ingresar un Usuario");
                return false;
            }
            if (TxtClave.Text == "")
            {
                MessageBox.Show("Debe ingresar una Clave");
                return false;
            }
            return true;
        }

        private void materialRaisedButton4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
