using Logica_Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pantallas_Sistema_Facturacion
{
    public partial class FrmEditarEmpleado : Form
    {
        public FrmEditarEmpleado()
        {
            InitializeComponent();
        }

        public int IdEmpleado { get; set; }

        DataTable dt = new DataTable();
        Cls_Empleados empleado = new Cls_Empleados();

        private void FrmEditarEmpleado_Load(object sender, EventArgs e)
        {
            llenar_combo(); // funcion para llenar el combo con valores de los roles
            if (IdEmpleado == 0)
            { // REGISTRO NUEVO
                LblTitulo.Text = "INGRESO NUEVO EMPLEADO"; // solo cambiamos el titulo de nuestra ventana
            }
            else
            { //ACTUALIZAR EL REGISTRO DEL ID QUE SE RECIBE
                LblTitulo.Text = "MODIFICAR EMPLEADO";// CAMBIAMOS EL TITULO
                llenar_campos(); // llenamos los campos con lo que se tiene en la base de datos y sobre estos valores modificamos el registro
            }

        }

        private void llenar_combo()
        {
            CboRol.DataSource = empleado.ConsultarRol(); // invocamos metodo de consulta del Rol
            CboRol.DisplayMember = "StrDescripcion"; // informacion del nombre del rol que se muestra al usuario
            CboRol.ValueMember = "IdRolEmpleado"; // codigo interno que identifica el rol, este es el valor que se guarda luego en la tabla de empleados
        }

        private void llenar_campos()
        {
            dt = empleado.Consulta_Empleado(IdEmpleado); // consultamos el empleado con un IdEmpleado especifico
            if (dt.Rows.Count > 0) // si retorna valores de consulta , asignamos los valores a los campos
                foreach (DataRow row in dt.Rows)
                {
                    TxtNombre.Text = row[1].ToString();
                    TxtDocumento.Text = row[2].ToString();
                    TxtDireccion.Text = row[3].ToString();
                    TxtTelefono.Text = row[4].ToString();
                    TxtEmail.Text = row[5].ToString();
                    // selecciona en la lista el rol de acuerdo al valor que se tiene en la tabla tblEmpleadoss
                    CboRol.SelectedValue = int.Parse(row[6].ToString());
                    dtmIngreso.Value = Convert.ToDateTime(row[7].ToString());
                    dtmRetiro.Value = Convert.ToDateTime(row[8].ToString());
                    TxtDatosAdicionales.Text = row[9].ToString();
                }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            Guardar();


        }

        // ------ funciones que permiten el ingreso o actualización de la información de empleados en la base de datos
        public void Guardar()
        {
            string mensaje = "";
            if (validar()) // funcion que Valida la informacion de los campos
            {
                empleado.C_IdEmpleado = IdEmpleado;
                empleado.C_strNombre = TxtNombre.Text;
                empleado.C_NumDocumento = double.Parse(TxtDocumento.Text);
                empleado.C_StrDireccion = TxtDireccion.Text;
                empleado.C_StrTelefono = TxtTelefono.Text;
                empleado.C_StrEmail = TxtEmail.Text;
                empleado.C_IdRolEmpleado = int.Parse(CboRol.SelectedValue.ToString());
                empleado.C_DtmIngreso = dtmIngreso.Text;
                empleado.C_DtmRetiro = dtmRetiro.Text;
                empleado.C_strDatosAdicionales = TxtDatosAdicionales.Text;
                empleado.C_StrUsuarioModifico = "javier";
                // invocamos el metodo de actualizar informacion de empleados
                mensaje = empleado.ActualizarEmpleado();
                MessageBox.Show(mensaje);
            }
        }

        private Boolean validar()
        {
            Boolean errorCampos = true;

            // Validar Nombre
            if (TxtNombre.Text == string.Empty)
            {
                MensajeError.SetError(TxtNombre, "debeingresar el nombre del empleado");
                TxtNombre.Focus();
                errorCampos = false;
            }
            else
            {
                MensajeError.SetError(TxtNombre, "");
            }

            // Validar Documento (Vacío)
            if (TxtDocumento.Text == "")
            {
                MensajeError.SetError(TxtDocumento, "debeingresar el documento");
                TxtDocumento.Focus();
                errorCampos = false;
            }
            else
            {
                MensajeError.SetError(TxtDocumento, "");
            }

            // Validar Documento (Numérico)
            if (!esNumerico(TxtDocumento.Text))
            {
                MensajeError.SetError(TxtDocumento, "El Documento debe ser numerico");
                TxtDocumento.Focus();
                return false;
            }

            MensajeError.SetError(TxtDocumento, "");
            return errorCampos;
        }

        //función para validar si un valor dado es numerico
        private bool esNumerico(string num)
        {
            try
            {
                double x = Convert.ToDouble(num);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        private void BtnSalir_Click(object sender, EventArgs e)
        {
            //verificamos si desea cerrar la ventana

            DialogResult Rta;
            Rta = MessageBox.Show("Desea salir de la edición ?", "MENSAJE DE ADVERTENCIA",
                MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

            if (Rta == DialogResult.OK)
            {
                this.Close();
            }
        }





        // De aca en adelante no fue creado nada, solo son las instancias del formulario que se generan al hacer doble click sobre los objetos del diseñador

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void materialLabel5_Click(object sender, EventArgs e)
        {

        }

        private void TxtTelefono_Click(object sender, EventArgs e)
        {

        }

        private void materialLabel3_Click(object sender, EventArgs e)
        {

        }

        private void materialLabel4_Click(object sender, EventArgs e)
        {

        }

        private void BtnSalir_Click_1(object sender, EventArgs e)
        {
            this.Close();

        }

        private void TxtDireccion_Click(object sender, EventArgs e)
        {

        }
    }
}
