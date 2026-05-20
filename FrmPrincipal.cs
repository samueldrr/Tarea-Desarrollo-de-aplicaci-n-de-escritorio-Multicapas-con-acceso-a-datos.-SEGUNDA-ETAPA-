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

namespace Pantallas_Sistema_Facturacion
{
    public partial class FrmPrincipal : MaterialForm
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        public void AbrirFormulario(Form formHijo)
        {
            if (this.PnlContenedor.Controls.Count > 0)
                this.PnlContenedor.Controls.RemoveAt(0);
            formHijo.TopLevel = false;
            formHijo.FormBorderStyle = FormBorderStyle.None;
            formHijo.Dock = DockStyle.Fill;
            this.PnlContenedor.Controls.Add(formHijo);
            formHijo.Show();
        }




        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void Facturacion_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmAdminSeguridad frmAdminSeguridad = new FrmAdminSeguridad();
            AbrirFormulario(frmAdminSeguridad);
        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            Frm_ListaEmpleados frm_ListaEmpleados = new Frm_ListaEmpleados();
            AbrirFormulario(frm_ListaEmpleados);
        }

        private void PnlContenedor_Paint(object sender, PaintEventArgs e)
        {

        }


        private void btnClientes_Click(object sender, EventArgs e)
        {
           FrmListaClientes ListaClientes = new FrmListaClientes();
           AbrirFormulario(ListaClientes);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnRoles_Click(object sender, EventArgs e)
        {
            FrmRoles Roles = new FrmRoles();
            AbrirFormulario(Roles);
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            FrmProductos frmProductos = new FrmProductos();
            AbrirFormulario(frmProductos);
        }

        private void btnFacturas_Click(object sender, EventArgs e)
        {
            FrmFacturas frmFacturas = new FrmFacturas();
            AbrirFormulario(frmFacturas);
        }
    }
}
