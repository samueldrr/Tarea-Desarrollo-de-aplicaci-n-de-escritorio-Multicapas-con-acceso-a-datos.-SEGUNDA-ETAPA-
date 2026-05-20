using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;
using Logica_Negocio;

namespace Pantallas_Sistema_Facturacion
{
    public partial class FrmEditar_Cliente : MaterialForm
    {
        public FrmEditar_Cliente()
        {
            InitializeComponent();
        }
        public int IdCliente { get; set; }// variable para almacenar el id del cliente a editar

        DataTable dt = new DataTable(); // CREAMOS EL OBJETO DE TIPO DATATABLE PARA ALMACENAR LO CONSULTADO
        Cls_Empleados Acceso = new Cls_Empleados(); // creamos un objeto con la clase acceso_datos

        private void Llenar_cliente()
        {
            if (IdCliente == 0)
            {
                //Registro nuevo
                LblTitulo.Text = "Ingreso de nuevo cliente";
            }
            else
            {
                string sentencia = $"select * from TBLCLIENTES where IdCliente = {IdCliente}"; // CONSULTO REGISTRO DEL IDCLIENTE

                //dt = Acceso.EjecutarComandoDatos(sentencia);
                foreach (DataRow row in dt.Rows)
                {
                    // LLENAMOS LOS CAMPOS CON EL REGISTRO CONSULTADO

                    TxtNombre.Text = row[1].ToString();
                    TxtDocumento.Text = row[2].ToString();
                    TxtDireccion.Text = row[3].ToString();
                    TxtTelefono.Text = row[4].ToString();
                    TxtEmail.Text = row[5].ToString();
                }

            }
        }


        private void FrmEditar_Cliente_Load(object sender, EventArgs e)
        {

            TxtIdCliente.Text = IdCliente.ToString();
            Llenar_cliente();
        }

        //*********************************Actualizaciones*********************************
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        public bool Guardar()
        {
            Boolean actualizado = false;

            if (Validar())
            {
                try
                {

                    var parametros = new System.Data.SqlClient.SqlParameter[]
                    {
                          new System.Data.SqlClient.SqlParameter("@IdCliente", System.Data.SqlDbType.Int) { Value = IdCliente },
                          new System.Data.SqlClient.SqlParameter("@StrNombre", System.Data.SqlDbType.VarChar, 200) { Value = TxtNombre.Text },
                          new System.Data.SqlClient.SqlParameter("@NumDocumento", System.Data.SqlDbType.VarChar, 50) { Value = TxtDocumento.Text },
                          new System.Data.SqlClient.SqlParameter("@StrDireccion", System.Data.SqlDbType.VarChar, 200) { Value = TxtDireccion.Text ?? (object)DBNull.Value },
                          new System.Data.SqlClient.SqlParameter("@StrTelefono", System.Data.SqlDbType.VarChar, 50) { Value = TxtTelefono.Text ?? (object)DBNull.Value },
                          new System.Data.SqlClient.SqlParameter("@StrEmail", System.Data.SqlDbType.VarChar, 100) { Value = TxtEmail.Text ?? (object)DBNull.Value },
                          new System.Data.SqlClient.SqlParameter("@StrUsuarioModifica", System.Data.SqlDbType.VarChar, 50) { Value = Environment.UserName },
                          new System.Data.SqlClient.SqlParameter("@DtmFechaModifica", System.Data.SqlDbType.Date) { Value = DateTime.Now.Date }
                    };

                   // string mensaje = Acceso.EjecutarStoredProcedure("actualizar_Cliente", parametros);
                   // MessageBox.Show(mensaje);
                    //actualizado = mensaje.StartsWith("LOS DATOS");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Falló inserción " + ex);
                    actualizado = false;
                }
            }

            return actualizado;
        }


        private Boolean Validar()
        {
            Boolean errorCampos = true;
            if (TxtNombre.Text == string.Empty)
            {
                MensajeError.SetError(TxtNombre, "debe ingresar el nombre del Cliente");
                TxtNombre.Focus();
                errorCampos = false;
            }
            else { MensajeError.SetError(TxtNombre, ""); }

            if (TxtDocumento.Text == "")
            {
                MensajeError.SetError(TxtDocumento, "debe ingresar el documento");
                TxtDocumento.Focus();
                errorCampos = false;
            }
            else { MensajeError.SetError(TxtDocumento, ""); }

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

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            Guardar();
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TxtNombre_Click(object sender, EventArgs e)
        {

        }

        private void BtnModificar_Click(object sender, EventArgs e)
        {
            IdCliente = Convert.ToInt32(TxtIdCliente.Text);

            string sentencia = $"select * from TBLCLIENTES where IdCliente = {IdCliente}"; // CONSULTO REGISTRO DEL IDCLIENTE

            //dt = Acceso.EjecutarComandoDatos(sentencia);
            foreach (DataRow row in dt.Rows)
            {
                // LLENAMOS LOS CAMPOS CON EL REGISTRO CONSULTADO

                TxtNombre.Text = row[1].ToString();
                TxtDocumento.Text = row[2].ToString();
                TxtDireccion.Text = row[3].ToString();
                TxtTelefono.Text = row[4].ToString();
                TxtEmail.Text = row[5].ToString();
            }
        }
    }
}
