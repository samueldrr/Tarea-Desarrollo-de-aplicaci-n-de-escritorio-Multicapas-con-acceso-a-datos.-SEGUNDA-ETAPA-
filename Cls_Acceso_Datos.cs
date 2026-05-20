using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace Acceso_Datos
{
    public class Cls_Parametros
    {
        public string Nombre { get; set; } // Nombre del parametro
        public object Valor { get; set; } // Valor parametro
        public SqlDbType TipoDato { get; set; } // tipo de dato
        public Int32 Tamaño { get; set; } // longitud parametro
        public ParameterDirection Direccionparametro { get; set; } // direccion parametro, Input, Output.

        // CONSTRUCTOR PARÁMETROS ENTRADA
        public Cls_Parametros(string Objnombre, Object ObjValor)
        {
            Nombre = Objnombre;
            Valor = ObjValor;
            Direccionparametro = ParameterDirection.Input;

            
         
        }

        // CONSTRUCTOR PARÁMETROS SALIDA
        public void Cls_parametros(string Objnombre, SqlDbType ObjTipoDato, Int32 ObjTamaño)
        {
            Nombre = Objnombre;
            TipoDato = ObjTipoDato;
            Tamaño = ObjTamaño;
            Direccionparametro = ParameterDirection.Output;
        }
         
    }


    public class Cls_Acceso_Datos
    {
        SqlConnection conexion; // se define la variable para la conexión de tipo SqlConnection
        SqlCommand cmd; // se define la variable para realizar comandos en la BD
        SqlDataReader LectorDatos = null; // utilizados para leer datos, suele ir acompañado de un objeto Command que contiene la consulta
        SqlDataAdapter da; // se utiliza como un puente entre dataset y SQL Server para recuperar y guardar datos
        DataTable dt; // representa una tabla de datos relacionales en memoria

        public string AbrirBD() // método para abrir la base de datos
        {
            string resultado = "";
            try // permite captura de un error en caso que se presente
            {
                // creamos un objeto de tipo conexión a la base de datos y se pasa como parámetro la cadena de conexión
                conexion = new SqlConnection("Data Source=VIEJOSAMU\\SQL_EXPRESS;Initial Catalog= DB_FACTURAS;Integrated Security=True");
                conexion.Open(); // invocamos método para abrir la base de datos
            }
            catch (Exception ex) // si hay error retornamos el siguiente mensaje
            {
                resultado = "ERROR: No se establecio la conexion con la Base de datos" + ex;
            }
            return resultado;
        }

        public string CerrarBD()
        {
            String resultado = "";
            try
            {
                conexion.Close(); // invocamos método para cerrar la base de datos
            }
            catch (Exception ex)
            {
                resultado = "ERROR: No se pudo cerrar la conexion con la Base de datos" + ex;
            }
            return resultado;
        }


        // PERMITE EJECUTAR PROCEDIMIENTOS ALMACENADOS EN LA BASE DE DATOS, LOS PARAMETROS SE PASAN POR MEDIO DE UNA LISTA (lst)
        public string Ejecutar_procedimiento(string procedimiento, List<Cls_Parametros> lst)
        {
            string salida = "";
            try
            {
                int retornado;
                AbrirBD();

                // creamos el objeto comando con el nombre del procedimiento a ejecutar y la conexion
                SqlCommand Comando = new SqlCommand(procedimiento, conexion);
                Comando.CommandType = CommandType.StoredProcedure;

                // Asignamos al Comando los valores de los parametros recibidos en la variable lst
                if (lst != null)
                {
                    for (int i = 0; i < lst.Count; i++) // recorremos la lista de parametros recibida en lst
                    {
                        // analiza si el parametro es de entrada, o sea que se lo enviamos a la base de datos
                        if (lst[i].Direccionparametro == ParameterDirection.Input)
                        {
                            // asignamos los valores con el nombre del parametro y el valor
                            Comando.Parameters.AddWithValue(lst[i].Nombre, lst[i].Valor);
                        }

                        // Identifica si el parametro es el que recibe el valor de filas afectadas en la base de datos
                        if (lst[i].Direccionparametro == ParameterDirection.Output)
                        {
                            Comando.Parameters.Add(lst[i].Nombre, lst[i].TipoDato, lst[i].Tamaño).Direction = ParameterDirection.Output;
                        }
                    }
                }

                retornado = Comando.ExecuteNonQuery(); // ejecutamos el procedimiento con sus parametros
                CerrarBD();

                if (retornado > 0)
                {
                    salida = "Los datos fueron Actualizados";
                }
                else
                {
                    salida = "Los datos no fueron Actualizados";
                }
            }
            catch (Exception ex)
            {
                salida = "ERROR: falló la Operación: " + ex;
            }

            return salida;
        }


        // RECIBE UNA SENTENCIA SQL O UN PROCEDIMIENTO PARA UPDATE, INSERT Y DELETE, RETORNA MENSAJE INDICANDO SI ACTUALIZÓ O NO
        public string EjecutarComando(string sentencia)
        {
            string salida = "";
            try
            {
                int retornado;
                AbrirBD();
                cmd = new SqlCommand(sentencia, conexion); // Indicamos la sentencia a ejecutar y la conexion a la base de datos
                retornado = cmd.ExecuteNonQuery(); // En retornado recibe el Nro de filas afectadas
                CerrarBD();

                if (retornado > 0)
                {
                    salida = "Los datos fueron Actualizados";
                }
                else
                {
                    salida = "Los datos no fueron Actualizados";
                }
            }
            catch (Exception ex)
            {
                salida = "ERROR: falló Operación: " + ex;
            }

            return salida;
        }

        //METODO QUE PERMITE REALIZAR UNA CONSULTA EN UNA O VARIAS TABLAS
        // Y RETORNA UN CONJUNTO DE REGISTROS EN UN DATATABLE(IDEAL PARA LLENAR EL DATAGRID Y LOS COMBOS
        public DataTable EjecutarConsulta(string cmd)
        {
            try
            {
                AbrirBD();
                da = new SqlDataAdapter(cmd, conexion);
                dt = new DataTable();
                da.Fill(dt);
                CerrarBD();
                return dt;
            }
            catch (Exception ex)
            {
                return null;
            }
        }


    }

}
