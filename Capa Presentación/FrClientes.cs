using Capa_Entidad;
using Capa_Negocio;


namespace Capa_Presentación
{
    public partial class FrClientes : Form
    {
        CNCliente cNCliente = new CNCliente();
        public FrClientes()
        {
            InitializeComponent();
        }

        //Se implementa un codigo para que al momento de escribir datos en las casillas de nombre , apellidos , y demás
        // datos cuando se presione la el boton Nuevo se borren esos datos para ingresar otros nuevos si queremos otra vez.
        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            txtId.Value = 0;
            txtNombre.Text = string.Empty;
            txtApellido.Text = string.Empty;
            picFoto.Image = null;
        }

        private void FrClientes_Load(object sender, EventArgs e)
        {
            cargarDatos();
        }

        private void linkFoto_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            //Se genera el codigo para que al momento de presionar la opción seleccionar en el formulario se pueda agregar una imagen , 
            //desde el lugar donde guardamos nuestros archivos de visual , se elegi la imagen que tengamos para ponerla y que se muestre 
            // en el formulario una vez se ejecute  siendo que si no alcanza , simplemente elegir que modo es el más adecuado en la flechita
            //del recuadro. 

            ofdFoto.FileName = string.Empty;

            if (ofdFoto.ShowDialog() == DialogResult.OK)
            {
                picFoto.Load(ofdFoto.FileName);


                ofdFoto.FileName = string.Empty;
            }

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            //Se agrega un nuevo codigo para establecer los datos de manera que
            //cada uno tenga su propiedad bien definida y sin errores con nuestra capa 
            //que definimos antes.

            bool Resultado;
            CECliente cECliente = new CECliente();
            cECliente.Id = (int)txtId.Value;
            cECliente.Nombre = txtNombre.Text;
            cECliente.Apellido = txtApellido.Text;
            cECliente.Foto = picFoto.ImageLocation;

            Resultado = cNCliente.ValidarDatos(cECliente);
            if (Resultado == false)
            {
                return;
            }
            cNCliente.CrearCliente(cECliente);

            cargarDatos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            cNCliente.PruebaMySql();
        }


        private void cargarDatos()
        {
            //Se carga automáticamente los datos en los registros del formulario    
            gridDatos.DataSource = cNCliente.ObtenerDatos().Tables["tbl"];
        }
    }
}
