namespace pryPerezEjercicio3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        Repuesto[] misRepuestos = new Repuesto[100];
        int contadorRepuestos = 0;

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            // --- 1. VALIDACIÓN ---
            // (Recuerda cambiar txtNumero o txtPrecio por los nombres que les pusiste)
            // El '||' significa "O"
            if (txtNumero.Text == "" || txtPrecio.Text == "" || txtDescripcion.Text == "")
            {
                MessageBox.Show("Debe completar todos los datos (Número, Descripción y Precio).");
                return; // Esta palabra clave DETIENE el método aquí.
            }

            // --- 2. VALIDACIÓN DE LÍMITE ---
            if (contadorRepuestos == 100)
            {
                MessageBox.Show("El inventario está lleno (100 repuestos). No se pueden agregar más.");
                return; // Detenemos el método
            }
            // --- 3. VALIDACIÓN DE NÚMERO REPETIDO ---
            string numeroNuevo = txtNumero.Text; // Guardamos el número nuevo

            for (int i = 0; i < contadorRepuestos; i++)
            {
                // 'i' va de 0 hasta el último repuesto que guardamos.
                // Revisamos el cajón 'i' y miramos la propiedad 'Numero' del repuesto que está adentro.
                if (misRepuestos[i].Numero == numeroNuevo)
                {
                    MessageBox.Show("Error: Ya existe un repuesto con ese número.");
                    return; // Detenemos
                }

            }
            // --- 4. CREAR Y GUARDAR EL REPUESTO ---

            // 4a. Creamos un OBJETO Repuesto (una "construcción" vacía)
            Repuesto nuevoRepuesto = new Repuesto();

            // 4b. Llenamos el objeto con los datos de la interfaz
            nuevoRepuesto.Marca = cmbMarca.Text;
            nuevoRepuesto.Origen = cmbOrigen.Text;
            nuevoRepuesto.Numero = txtNumero.Text; // Ya lo teníamos en la variable numeroNuevo
            nuevoRepuesto.Descripcion = txtDescripcion.Text;
            nuevoRepuesto.Precio = float.Parse(txtPrecio.Text); // ¡Usamos Parse!

            // 4c. Guardamos este nuevo repuesto en el "cajón" que toca
            //     Usamos 'contadorRepuestos' como el índice (0 la primera vez, 1 la segunda, etc.)
            misRepuestos[contadorRepuestos] = nuevoRepuesto;

            // 4d. ¡MUY IMPORTANTE! Avanzamos el contador para el próximo repuesto
            contadorRepuestos = contadorRepuestos + 1; // O contadorRepuestos++;

            MessageBox.Show("Repuesto guardado con éxito.");

            // 4e. (Opcional pero recomendado) Limpiamos los campos para el siguiente ingreso
            txtNumero.Text = "";
            txtDescripcion.Text = "";
            txtPrecio.Text = "";
            cmbMarca.SelectedIndex = -1; // Deselecciona el ComboBox
            cmbOrigen.SelectedIndex = -1;
        }
    }
}
