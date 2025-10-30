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

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            // --- 1. LIMPIEZA INICIAL ---
            // Cada vez que el usuario presiona "Consultar", primero borramos la lista
            // para que no se acumulen los resultados de búsquedas anteriores.
            lstResultados.Items.Clear();

            // --- 2. DECISIÓN: ¿QUÉ VAMOS A BUSCAR? ---
            // Verificamos si el RadioButton 'optMarca' es el que está seleccionado.
            if (optMarca.Checked == true)
            {
                // --- CASO A: CONSULTA POR MARCA ---

                // 3a. Obtenemos la marca que el usuario eligió en el ComboBox de consulta
                string marcaBuscada = cmbConsultaMarca.Text;

                // 4a. Validación: Revisamos si el usuario se olvidó de elegir una marca
                if (marcaBuscada == "")
                {
                    // Si no eligió nada, mostramos un error
                    MessageBox.Show("Debe seleccionar una marca para consultar.");
                    // 'return' es una palabra clave que DETIENE la ejecución de todo este método aquí mismo.
                    // Si no pusiéramos 'return', el código seguiría e intentaría buscar con un valor vacío.
                    return;
                }

                // 5a. Recorrido del Array: Empezamos a revisar nuestro "cajón" de repuestos
                // IMPORTANTE: El 'for' va desde 'i = 0' hasta 'contadorRepuestos'.
                // 'contadorRepuestos' nos dice cuántos repuestos REALES tenemos guardados.
                // (No recorremos hasta 100, porque la mayoría de esos espacios estarán vacíos).
                for (int i = 0; i < contadorRepuestos; i++)
                {
                    // 6a. Comparación: En cada vuelta, miramos el repuesto en la posición 'i'
                    // y comparamos su propiedad '.Marca' con la 'marcaBuscada'.
                    if (misRepuestos[i].Marca == marcaBuscada)
                    {
                        // 7a. Mostrar Resultado: ¡Las marcas coinciden!
                        // Creamos un string (texto) formateado como pide el enunciado.
                        // El '$' al inicio nos deja "interpolar" variables (meterlas dentro del texto con {llaves}).
                        string linea = $"Descripción: {misRepuestos[i].Descripcion} - Precio: ${misRepuestos[i].Precio}";

                        // Agregamos esa línea de texto al ListBox 'lstResultados'.
                        lstResultados.Items.Add(linea);
                    }
                }
            }
            // 2b. Si 'optMarca' NO estaba chequeado, preguntamos si 'optOrigen' SÍ lo está.
            else if (optOrigen.Checked == true)
            {
                // --- CASO B: CONSULTA POR ORIGEN ---
                // (La lógica es idéntica a la de Marca, pero con las variables de Origen)

                // 3b. Obtenemos el origen que el usuario eligió
                string origenBuscado = cmbConsultaOrigen.Text;

                // 4b. Validación: Revisamos si el ComboBox está vacío
                if (origenBuscado == "")
                {
                    // Mostramos error y detenemos el método.
                    MessageBox.Show("Debe seleccionar un origen para consultar.");
                    return;
                }

                // 5b. Recorremos el mismo array de repuestos guardados.
                for (int i = 0; i < contadorRepuestos; i++)
                {
                    // 6b. Comparación: Comparamos la propiedad '.Origen' del repuesto[i] con el 'origenBuscado'.
                    if (misRepuestos[i].Origen == origenBuscado)
                    {
                        // 7b. Mostrar Resultado: Si coinciden, creamos el string formateado.
                        string linea = $"Descripción: {misRepuestos[i].Descripcion} - Precio: ${misRepuestos[i].Precio}";

                        // Agregamos la línea al ListBox.
                        lstResultados.Items.Add(linea);
                    }
                }
            }

            // --- 8. VERIFICACIÓN FINAL (OPCIONAL PERO RECOMENDADO) ---
            // Después de que el 'for' (de marca o de origen) haya terminado,
            // nos fijamos si la lista 'lstResultados' tiene 0 ítems.
            if (lstResultados.Items.Count == 0)
            {
                // Si tiene 0 ítems, significa que el 'for' recorrió todo y no encontró ninguna coincidencia.
                // Agregamos un mensaje para que el usuario sepa que la búsqueda no arrojó nada.
                lstResultados.Items.Add("No se encontraron repuestos con ese criterio.");
            }
        }
    }
}
