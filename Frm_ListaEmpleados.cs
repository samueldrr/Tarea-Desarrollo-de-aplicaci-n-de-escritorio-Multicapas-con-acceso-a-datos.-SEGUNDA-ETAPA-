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
    public partial class Frm_ListaEmpleados : Form
    {
        // Campos de la clase (accesibles desde cualquier método del formulario)
       
        public Frm_ListaEmpleados()
        {
            InitializeComponent();

        }

        DataTable dt = new DataTable();
        Cls_Empleados empleado = new Cls_Empleados();

        public void llenar_grid()
        {
            dgEmpleados.Rows.Clear(); // limpiamos los datos previos del grid
            dt = empleado.ConsultaEmpleado(); // llenamos el data table (dt) con los datos retornados desde el metodo Consulta_Empleado()

            if (dt.Rows.Count > 0) // Verifico si retorno valores
            {
                foreach (DataRow row in dt.Rows) // esta instruccion permite recorrer todas las filas retornadas
                {
                    dgEmpleados.Rows.Add(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[4].ToString()); // llenamos el grid
                }
            }
            else
            {
                MessageBox.Show("No se encontraron registros");
            }
        }

        private void Frm_ListaEmpleados_Load(object sender, EventArgs e)
        {
            llenar_grid();
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            // Si tu formulario de edición para empleados se llama distinto, ajústalo aquí
            FrmEditarEmpleado empleadoForm = new FrmEditarEmpleado();
            // Si el formulario de edición usa una propiedad distinta, ajústala también
            empleadoForm.IdEmpleado = 0;
            empleadoForm.ShowDialog();
            llenar_grid();
        }

        private void dgEmpleados_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            // Ajusta los nombres de columnas si en el diseñador son diferentes (por ejemplo "Editar"/"Borrar")
            if (dgEmpleados.Columns[e.ColumnIndex].Name == "Borrar")
            {
                int posActual = dgEmpleados.CurrentRow.Index;

                if (MessageBox.Show("Seguro de borrar", "CONFIRMACION", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    MessageBox.Show($"BORRANDO indice {e.RowIndex} ID {dgEmpleados[0, posActual].Value.ToString()}");
                    // Aquí deberías llamar al método de eliminación en la capa de negocio y luego refrescar el grid
                }
            }

            if (dgEmpleados.Columns[e.ColumnIndex].Name == "Editar")
            {
                int posActual = dgEmpleados.CurrentRow.Index;
                FrmEditarEmpleado empleadoForm = new FrmEditarEmpleado();
                // Asegúrate de que la propiedad IdEmpleado (o equivalente) exista en FrmEditar_Empleado
                empleadoForm.IdEmpleado = int.Parse(dgEmpleados[0, posActual].Value.ToString());
                empleadoForm.ShowDialog();
                // Después de cerrar, podrías refrescar el grid:
                llenar_grid();
            }
        }
        


        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            if (TxtEmpleado.Text != "") // verifico si ingresaron texto a buscar
            {
                dgEmpleados.Rows.Clear(); // limpiamos el datagridview
                dt = empleado.Filtrar_Empleado(TxtEmpleado.Text); // invocamos filtrar empleado con el texto a buscar como parametro

                if (dt.Rows.Count > 0) // si retorno valores los recorremos para llenar el gridview
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        dgEmpleados.Rows.Add(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[4].ToString());
                    }
                }
                else
                {
                    MessageBox.Show("No se encontraron registros por la busqueda solicitada"); llenar_grid();
                }
            }
            else
            {
                llenar_grid(); // sino ingresaron valor a buscar llenamos el grid con todos los valores
            }
            TxtEmpleado.Text = "";

        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnNuevo_Click_1(object sender, EventArgs e)
        {
            FrmEditarEmpleado frm_EditarEmpleados = new FrmEditarEmpleado();
            frm_EditarEmpleados.IdEmpleado = 0; // Indica que es un nuevo empleado
            frm_EditarEmpleados.ShowDialog(); // Muestra el formulario de edición
            llenar_grid(); // Refresca el grid después de cerrar el formulario de edición
        }
    }
}
