using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Acceso_Datos;
using System.Data;

namespace Logica_Negocio
{
    public class ClsSegurida
    {
        //DEFINIMOS LOS ATRIBUTOS DE LA CLASE
        public int C_IdEmpleado { get; set; }
        public string C_StrUsuario { get; set; }
        public string C_StrClave { get; set; }
        public string C_StrUsuarioModifico { get; set; }

        Cls_Acceso_Datos AccesoDatos = new Cls_Acceso_Datos();

        public DataTable ConsultarEmpleados()
        {
            string sentencia;
            try
            {
                sentencia = "select IdEmpleado, strNombre from TBLEMPLEADO";
                DataTable dt = new DataTable();
                dt = AccesoDatos.EjecutarConsulta(sentencia);
                return dt;
            }
            catch (Exception)
            {
                return null;
            }
        }


        public DataTable Consulta_SeguridadEmpleado(int IdEmpleado)
        {
            string sentencia = "";
            try
            {
                sentencia = $"select StrUsuario,StrClave from TBLSEGURIDAD where IdEmpleado={IdEmpleado}";
                DataTable dt = new DataTable();
                dt = AccesoDatos.EjecutarConsulta(sentencia);
                return dt;
            }
            catch (Exception)
            {
                return null;
            }
        }


        public string EliminarSeguridadEmpleado()
        {
            string mensaje = "";
            try
            {
                // creamos una estructura de tipo lista que tendra los parametros que necesitan los procedimientos
                // almacenados
                List<Cls_Parametros> lst = new List<Cls_Parametros>();

                // adicionamos al parametro que permite indicar el IdEmpleado que borraremos
                // contiene el nombre y el valor del parametro
                lst.Add(new Cls_Parametros("@IdEmpleado", C_IdEmpleado));
                // ejecutamos el procedimiento y pasamos lst con los parametros y valores
                mensaje = AccesoDatos.Ejecutar_procedimiento("Eliminar_Seguridad", lst);
            }
            catch (Exception ex)
            {
                mensaje = "FALLÓ BORRADO EN EMPLEADO " + ex.Message;
            }
            return mensaje;
        }

        public string ActualizarSeguridadEmpleado()
        {
            string mensaje = "";
            try
            {
                List<Cls_Parametros> lst = new List<Cls_Parametros>(); // Creamos el objeto lista lst que tendra los nombres de parametros y valores

                // Adicionamos los parametros con nombre y valores al objeto creado lst
                lst.Add(new Cls_Parametros("@IdEmpleado", C_IdEmpleado));
                lst.Add(new Cls_Parametros("@StrUsuario", C_StrUsuario));
                lst.Add(new Cls_Parametros("@StrClave", C_StrClave));
                lst.Add(new Cls_Parametros("@DtaFechaModifica", DateTime.Now));
                lst.Add(new Cls_Parametros("@StrUsuarioModifico", C_StrUsuarioModifico));

                // Ejecutamos el procedimiento y pasamos lst con todos los parametros.
                mensaje = AccesoDatos.Ejecutar_procedimiento("actualizar_Seguridad", lst);
            }
            catch (Exception ex)
            {
                mensaje = "FALLÓ LA ACTUALIZACIÓN EMPLEADO" + ex.Message;
            }
            return mensaje;
        }




    }



}
