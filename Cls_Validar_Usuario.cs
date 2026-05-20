using Acceso_Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica_Negocio
{
    public class Cls_Validar_Usuario
    {
        //DEFINIMOS LOS ATRIBUTOS DE LA CLASE
        public string C_StrUsuario { get; set; }
        public string C_StrClave { get; set; }
        public Int32 C_IdEmpleado { get; set; }

        public void ValidarUsuario() // Metodo que valida el usuario, consulta en la BD el usuario y la clave
        {
            try
            {
                string sentencia = $"SELECT IdEmpleado FROM TBLSEGURIDAD WHERE StrUsuario='{C_StrUsuario}' AND StrClave='{C_StrClave}'";
                DataTable dt = new DataTable();
                Cls_Acceso_Datos Acceso = new Cls_Acceso_Datos(); // creamos un objeto con la clase Acceso datos
                dt = Acceso.EjecutarConsulta(sentencia);

                foreach (DataRow row in dt.Rows)
                {
                    C_IdEmpleado = int.Parse(row[0].ToString()); // actualizamos el nro del id del cliente que se encontro en la BD
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error en la consulta " + ex);
            }
        }










    }
}
