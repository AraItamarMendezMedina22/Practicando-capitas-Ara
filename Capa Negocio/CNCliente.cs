
using System.Windows.Forms;
using Capa_Entidad;
using Capa_Datos;
using System.Data;

namespace Capa_Negocio
{
    public class CNCliente
    {  //Enlace directo de las tablas con base de datos anteriormente declarada esto nos permitirá 
       // estar probando nuestra bases de datos desde el comienzo al igual que el formulario. 
        CDCliente cDCliente = new CDCliente();  
        public bool ValidarDatos(CECliente cliente)
        {
            bool Resultado = true;

            //Siempre tiene que ponerse el nombre de sanera correcta

            //para pasar a los siguientes elementos

            if (cliente.Nombre == string.Empty)

            {
                Resultado = false;
                MessageBox.Show("El nombre es Obligatorio");

            }
            // Igualmente deberá ser obligatoria Y por último la tercera linea donde dice la foto

            // también debe ser obligatoria siempre para cumplir los requisitos de seguridad


            if (cliente.Apellido == string.Empty)
            {
                Resultado = false;

                MessageBox.Show("El apellido es Obligatorio");
            }

            if (cliente.Foto == null)

            {
                Resultado = false;

                MessageBox.Show("La Foto es Obligatoria");
            }


            return Resultado;

        }


        //Se utiliza para probar una vez establecida una variable que esta relacionada se pruebe y se verfique
        //su correcta conexión. 
        public void PruebaMySql()
        {
          cDCliente.PruebaConexion();
        }

        public void CrearCliente(CECliente cE)
        {
            //Se crea otro codigo para enlazar la parte de CECliente , creando un cliente en si. 
            cDCliente.crear(cE);
        }

        public DataSet ObtenerDatos()

        {
            //Se crea un nuevo codigo ahora para que se enlace con la variable declarada antes en la parte de la clase CDCliente
            //y se pueda listar de manera correcta los datos.
            return cDCliente.Listar();
        }


    }





}
