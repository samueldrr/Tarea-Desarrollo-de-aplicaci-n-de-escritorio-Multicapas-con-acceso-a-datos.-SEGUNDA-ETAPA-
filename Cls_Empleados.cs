using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Acceso_Datos;

namespace Logica_Negocio
{
    public partial class Cls_Empleados
    {
        public int C_IdEmpleado { get; set; }
        public string C_strNombre { get; set; }
        public double C_NumDocumento { get; set; }
        public string C_StrDireccion { get; set; }
        public string C_StrTelefono { get; set; }
        public string C_StrEmail { get; set; }
        public int C_IdRolEmpleado { get; set; }
        public string C_DtmIngreso { get; set; }
        public string C_DtmRetiro { get; set; }
        public string C_strDatosAdicionales { get; set; }
        public string C_StrUsuarioModifico { get; set; }

        Cls_Acceso_Datos AccesoDatos = new Cls_Acceso_Datos();

        // ======= consultamos todos los datos de la tabla de empleados =======
        public DataTable Consulta_Empleado(int IdEmpleado)
        {
            string sentencia;
            try
            {
                sentencia = $"Select * from TBLEMPLEADO where IdEmpleado = {IdEmpleado}";
                DataTable dt = new DataTable();
                dt = AccesoDatos.EjecutarConsulta(sentencia);
                return dt;
            }
            catch (Exception)
            {
                return null;
            }
        }


        public DataTable ConsultaEmpleado()
        {
            string sentencia;
            try
            {
                sentencia = $"Select * from TBLEMPLEADO";
                DataTable dt = new DataTable();
                dt = AccesoDatos.EjecutarConsulta(sentencia);
                return dt;
            }
            catch (Exception)
            {
                return null;
            }
        }



        public DataTable Filtrar_Empleado(string filtro)
        {
            string sentencia;
            try
            {
                sentencia = $"Select * from tblempleado where strnombre like '%{filtro}%'";
                DataTable dt = new DataTable();
                dt = AccesoDatos.EjecutarConsulta(sentencia);
                return dt;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public DataTable ConsultarRol()
        {
            string sentencia;
            try
            {
                sentencia = "Select * from TBLROLES";
                DataTable dt = new DataTable();
                dt = AccesoDatos.EjecutarConsulta(sentencia);
                return dt;
            }
            catch (Exception)
            {
                return null;
            }
        }

        // actualizamos un registro de la base de datos
        public string ActualizarEmpleado()
        {
            string mensaje = "";
            try
            {
                // creamos una estructura de tipo lista que tendrá los parámetros que necesitan los procedimientos almacenados
                List<Cls_Parametros> lst = new List<Cls_Parametros>();

                // adicionamos el parámetro que permite indicar el idEmpleado que borraremos
                // contiene el nombre y el valor del parámetro
                lst.Add(new Cls_Parametros("@idEmpleado", C_IdEmpleado));
                lst.Add(new Cls_Parametros("@strNombre", C_strNombre));
                lst.Add(new Cls_Parametros("@NumDocumento", C_NumDocumento));
                lst.Add(new Cls_Parametros("@StrDireccion", C_StrDireccion));
                lst.Add(new Cls_Parametros("@StrTelefono", C_StrTelefono));
                lst.Add(new Cls_Parametros("@StrEmail", C_StrEmail));
                lst.Add(new Cls_Parametros("@idRolEmpleado", C_IdRolEmpleado));
                lst.Add(new Cls_Parametros("@DtmeIngreso", C_DtmIngreso));
                lst.Add(new Cls_Parametros("@DtRetiro", C_DtmRetiro));
                lst.Add(new Cls_Parametros("@strDatosAdicionales", C_strDatosAdicionales));
                lst.Add(new Cls_Parametros("@DtFechaModifica", DateTime.Now));
                lst.Add(new Cls_Parametros("@StrUsuarioModifica", C_StrUsuarioModifico));

                // ejecutamos el procedimiento y pasamos lst con los parámetros y valores
                mensaje = AccesoDatos.Ejecutar_procedimiento("eliminar_Empleado", lst);
            }
            catch (Exception ex)
            {
                mensaje = "FALLO BORRADO EN EMPLEADO" + ex.Message;
            }
            return mensaje;
        }

        public string EliminaEmpleado()
        {
            string mensaje = "";
            try
            {
                // creamos una estructura de tipo lista que tendra los parametros que necesitan los procedimientos almacenados
                List<Cls_Parametros> lst = new List<Cls_Parametros>();

                // adicionamos el parametro que permite indicar el IdEmpleado que borraremos
                // contiene el nombre y el valor del parametro
                lst.Add(new Cls_Parametros("@IdEmpleado", C_IdEmpleado));
                // ejecutamos el procedimiento y pasamos lst con los parametros y valores
                mensaje = AccesoDatos.Ejecutar_procedimiento("eliminar_Empleado", lst);
            }
            catch (Exception ex)
            {
                mensaje = "FALLO BORRADO EN EMPLEADO" + ex.Message;
            }
            return mensaje;
        }

    }


}
