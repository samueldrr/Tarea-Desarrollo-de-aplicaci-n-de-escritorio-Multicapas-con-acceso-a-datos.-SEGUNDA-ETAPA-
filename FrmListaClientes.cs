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
    public partial class FrmListaClientes : Form
    {
       
        public FrmListaClientes()
        {
            InitializeComponent();

        }



        DataTable dt = new DataTable();
        //Acceso_Datos Acceso = new Acceso_Datos();

        public void llenar_grid()
        {
            dgClientes.Rows.Clear();
            string sentencia = $"Select IdCliente, strNombre, NumDocumento, StrTelefono from TBLCLIENTES;";

            //dt = Acceso.EjecutarComandoDatos(sentencia);

            if (dt == null || dt.Rows.Count == 0)
            {
                // No hay datos; opcional: mostrar mensaje o salir silenciosamente
                return;
            }

            // RECOREMOS LOS DATOS COLSULTADOS PAR LLENAR EL GRID
            foreach (DataRow row in dt.Rows)
            {
                dgClientes.Rows.Add(row["IdCliente"], row["strNombre"], row["NumDocumento"], row["StrTelefono"]);
            }



        }
        private void FrmListaClientes_Load(object sender, EventArgs e)
        {
           llenar_grid();
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            FrmEditar_Cliente Cliente = new FrmEditar_Cliente();
            Cliente.IdCliente = 0;
            Cliente.ShowDialog();
            llenar_grid();
        }

        private void dgClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Verificamos si el botón presionado es el de borrar
            if (dgClientes.Columns[e.ColumnIndex].Name == "btnBorrar")
            {
                int posActual = dgClientes.CurrentRow.Index; // identificamos la fila a borrar

                // mostramos un mensaje de confirmación de borrado
                if (MessageBox.Show($"¿Seguro de borrar al cliente {dgClientes[1, posActual].Value.ToString()}", "CONFIRMACION", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // invocamos el procedimiento almacenado de eliminar clientes y pasamos como parámetro el Id del Cliente
                    int idCliente = Convert.ToInt32(dgClientes[0, posActual].Value.ToString()); // leemos del datagrid el id del cliente a borrar

                    string sentencia = $"Exec Eliminar_Cliente '{idCliente}'";

                    //string Mensaje = Acceso.EjecutarComando(sentencia);

                    //MessageBox.Show(Mensaje);
                }
            }

            // Verificamos si el botón presionado es el de editar
            if (dgClientes.Columns[e.ColumnIndex].Name == "btnEditar")
            {
                int posActual = dgClientes.CurrentRow.Index;
                FrmEditar_Cliente Cliente = new FrmEditar_Cliente();

                // leemos el datagrid el idCliente a editar y lo pasamos como parámetro al siguiente formulario frmClientes
                Cliente.IdCliente = int.Parse(dgClientes[0, posActual].Value.ToString());
                Cliente.ShowDialog();
            }

            llenar_grid();


        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            if (TxtCliente.Text != "")
            {
                dgClientes.Rows.Clear(); // limpiamos contenido del datagrid
                                         // creamos sentencia de consulta con un parametro del texto a buscar
                string sentencia = $"select * from TBLCLIENTES where strNombre like '%{TxtCliente.Text}%'";
                //dt = Acceso.EjecutarComandoDatos(sentencia); // ejecutamos la consulta

                foreach (DataRow row in dt.Rows) { dgClientes.Rows.Add(row["Idcliente"], row["StrNombre"], row["NumDocumento"], row["StrTelefono"]); } // llenamos el grid con lo consultado
                TxtCliente.Text = "";
            }
            else
            {
                llenar_grid();
            }

        }
        private void TxtCliente_Click(object sender, EventArgs e)
        {

        }

        private void LblTitulo_Click(object sender, EventArgs e)
        {

        }
    }
}
