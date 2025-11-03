using MySql.Data.MySqlClient;
using Capa_Entidad;
using System.Data;



namespace Capa_Datos
{
    public class CDCliente
    {
        //Me muestran las conexiones de los elementos basicos  que nos indican que  todos están de manera correcta 
        // y se conectan de manera satisfactoria 
        string cadenaConexion = "Server=localhost;user=root;Password=12345;Port=3306;database=curso_css";

        public void PruebaConexion()
        {
            MySqlConnection mySqlConnection = new MySqlConnection(cadenaConexion);

            try
            {
                mySqlConnection.Open();
            }


            catch (Exception ex)
            {
                MessageBox.Show("Error al conectarse" + ex.Message);
                return;
            }
            //Se agrega una conexión de cerrar para que se ejecute de manera correcta con los mensajes establecidos en el codigo.  
            mySqlConnection.Close();
            MessageBox.Show("Conectado!");

        }

        public void crear(CECliente cE)
        {
            //Se desarrolla el codigo en pantalla para que se conecte toda la base de datos , con la que habiamos hecho enteriormente en Heidi SQL , una vez conectado 
            //lanzará mensajes como que el registro se conecto de manera correcta. 

          MySqlConnection mySqlConnection = new MySqlConnection(cadenaConexion);
          mySqlConnection.Open();
          string Query = "INSERT INTO `clientes` (`nombre`, `apellido`, `foto`) VALUES ('" + cE.Nombre + "','" + cE.Apellido + "','" + MySql.Data.MySqlClient.MySqlHelper.EscapeString(cE.Foto) + "')";
          MySqlCommand mySqlCommand = new MySqlCommand(Query, mySqlConnection);
          mySqlCommand.ExecuteNonQuery();
          mySqlConnection.Close();
          MessageBox.Show("Registro Conectado!");
        }

        public DataSet Listar()
        {
            //Se redacta desde cero un codigo base para obtener datos de manera basica y sencilla . 

           MySqlConnection mySqlConnection = new MySqlConnection(cadenaConexion);
           mySqlConnection.Open();
           string Query = "SELECT * FROM `clientes` LIMIT 1000;";
           MySqlDataAdapter Adaptador;
           DataSet dataSet = new DataSet();

            Adaptador = new MySqlDataAdapter(Query,mySqlConnection);
            Adaptador.Fill(dataSet,"tbl");

            return dataSet;

        }   
    }
}
