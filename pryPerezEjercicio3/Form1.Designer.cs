namespace pryPerezEjercicio3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gb1 = new GroupBox();
            btnIngresar = new Button();
            btnCancelar = new Button();
            txtPrecio = new TextBox();
            lblPrecio = new Label();
            txtDescripcion = new TextBox();
            lblDescripcion = new Label();
            txtNumero = new TextBox();
            lblNumero = new Label();
            cmbOrigen = new ComboBox();
            lblOrigen = new Label();
            cmbMarca = new ComboBox();
            lblMarca = new Label();
            gb2 = new GroupBox();
            lstResultados = new ListBox();
            btnConsultar = new Button();
            cmbConsultaOrigen = new ComboBox();
            cmbConsultaMarca = new ComboBox();
            optOrigen = new RadioButton();
            optMarca = new RadioButton();
            gb1.SuspendLayout();
            gb2.SuspendLayout();
            SuspendLayout();
            // 
            // gb1
            // 
            gb1.Controls.Add(btnIngresar);
            gb1.Controls.Add(btnCancelar);
            gb1.Controls.Add(txtPrecio);
            gb1.Controls.Add(lblPrecio);
            gb1.Controls.Add(txtDescripcion);
            gb1.Controls.Add(lblDescripcion);
            gb1.Controls.Add(txtNumero);
            gb1.Controls.Add(lblNumero);
            gb1.Controls.Add(cmbOrigen);
            gb1.Controls.Add(lblOrigen);
            gb1.Controls.Add(cmbMarca);
            gb1.Controls.Add(lblMarca);
            gb1.Location = new Point(12, 12);
            gb1.Name = "gb1";
            gb1.Size = new Size(234, 324);
            gb1.TabIndex = 1;
            gb1.TabStop = false;
            gb1.Text = "Ingresar Datos del Repuesto";
            // 
            // btnIngresar
            // 
            btnIngresar.Location = new Point(121, 293);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(75, 23);
            btnIngresar.TabIndex = 11;
            btnIngresar.Text = "Ingresar";
            btnIngresar.UseVisualStyleBackColor = true;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(17, 293);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(75, 255);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(121, 23);
            txtPrecio.TabIndex = 9;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(14, 258);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(40, 15);
            lblPrecio.TabIndex = 8;
            lblPrecio.Text = "Precio";
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(75, 147);
            txtDescripcion.MaxLength = 50;
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.ScrollBars = ScrollBars.Vertical;
            txtDescripcion.Size = new Size(121, 90);
            txtDescripcion.TabIndex = 7;
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(0, 150);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(69, 15);
            lblDescripcion.TabIndex = 6;
            lblDescripcion.Text = "Descripción";
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(75, 105);
            txtNumero.MaxLength = 6;
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(121, 23);
            txtNumero.TabIndex = 5;
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Location = new Point(14, 108);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(51, 15);
            lblNumero.TabIndex = 4;
            lblNumero.Text = "Número";
            // 
            // cmbOrigen
            // 
            cmbOrigen.FormattingEnabled = true;
            cmbOrigen.Items.AddRange(new object[] { "N", "I" });
            cmbOrigen.Location = new Point(75, 67);
            cmbOrigen.Name = "cmbOrigen";
            cmbOrigen.Size = new Size(121, 23);
            cmbOrigen.TabIndex = 3;
            // 
            // lblOrigen
            // 
            lblOrigen.AutoSize = true;
            lblOrigen.Location = new Point(14, 70);
            lblOrigen.Name = "lblOrigen";
            lblOrigen.Size = new Size(43, 15);
            lblOrigen.TabIndex = 2;
            lblOrigen.Text = "Origen";
            // 
            // cmbMarca
            // 
            cmbMarca.FormattingEnabled = true;
            cmbMarca.Items.AddRange(new object[] { "P", "F", "R" });
            cmbMarca.Location = new Point(75, 27);
            cmbMarca.Name = "cmbMarca";
            cmbMarca.Size = new Size(121, 23);
            cmbMarca.TabIndex = 1;
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(17, 30);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(40, 15);
            lblMarca.TabIndex = 0;
            lblMarca.Text = "Marca";
            // 
            // gb2
            // 
            gb2.Controls.Add(lstResultados);
            gb2.Controls.Add(btnConsultar);
            gb2.Controls.Add(cmbConsultaOrigen);
            gb2.Controls.Add(cmbConsultaMarca);
            gb2.Controls.Add(optOrigen);
            gb2.Controls.Add(optMarca);
            gb2.Location = new Point(12, 342);
            gb2.Name = "gb2";
            gb2.Size = new Size(234, 186);
            gb2.TabIndex = 2;
            gb2.TabStop = false;
            gb2.Text = "Consultar Repuestos";
            // 
            // lstResultados
            // 
            lstResultados.FormattingEnabled = true;
            lstResultados.ItemHeight = 15;
            lstResultados.Location = new Point(0, 127);
            lstResultados.Name = "lstResultados";
            lstResultados.Size = new Size(228, 49);
            lstResultados.TabIndex = 5;
            // 
            // btnConsultar
            // 
            btnConsultar.Location = new Point(75, 98);
            btnConsultar.Name = "btnConsultar";
            btnConsultar.Size = new Size(75, 23);
            btnConsultar.TabIndex = 4;
            btnConsultar.Text = "Consultar";
            btnConsultar.UseVisualStyleBackColor = true;
            btnConsultar.Click += btnConsultar_Click;
            // 
            // cmbConsultaOrigen
            // 
            cmbConsultaOrigen.FormattingEnabled = true;
            cmbConsultaOrigen.Items.AddRange(new object[] { "N", "I" });
            cmbConsultaOrigen.Location = new Point(139, 64);
            cmbConsultaOrigen.Name = "cmbConsultaOrigen";
            cmbConsultaOrigen.Size = new Size(93, 23);
            cmbConsultaOrigen.TabIndex = 3;
            // 
            // cmbConsultaMarca
            // 
            cmbConsultaMarca.FormattingEnabled = true;
            cmbConsultaMarca.Items.AddRange(new object[] { "P", "F", "R" });
            cmbConsultaMarca.Location = new Point(139, 32);
            cmbConsultaMarca.Name = "cmbConsultaMarca";
            cmbConsultaMarca.Size = new Size(93, 23);
            cmbConsultaMarca.TabIndex = 2;
            // 
            // optOrigen
            // 
            optOrigen.AutoSize = true;
            optOrigen.Location = new Point(0, 65);
            optOrigen.Name = "optOrigen";
            optOrigen.Size = new Size(137, 19);
            optOrigen.TabIndex = 1;
            optOrigen.Text = "Consultar por origen ";
            optOrigen.UseVisualStyleBackColor = true;
            // 
            // optMarca
            // 
            optMarca.AutoSize = true;
            optMarca.Checked = true;
            optMarca.Location = new Point(0, 33);
            optMarca.Name = "optMarca";
            optMarca.Size = new Size(133, 19);
            optMarca.TabIndex = 0;
            optMarca.TabStop = true;
            optMarca.Text = "Consultar por marca";
            optMarca.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(256, 527);
            Controls.Add(gb2);
            Controls.Add(gb1);
            Name = "Form1";
            Text = "Gestión de Repuestos";
            gb1.ResumeLayout(false);
            gb1.PerformLayout();
            gb2.ResumeLayout(false);
            gb2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gb1;
        private ComboBox cmbOrigen;
        private Label lblOrigen;
        private ComboBox cmbMarca;
        private Label lblMarca;
        private TextBox txtNumero;
        private Label lblNumero;
        private Label lblDescripcion;
        private TextBox txtDescripcion;
        private TextBox txtPrecio;
        private Label lblPrecio;
        private Button btnIngresar;
        private Button btnCancelar;
        private GroupBox gb2;
        private ComboBox cmbConsultaOrigen;
        private ComboBox cmbConsultaMarca;
        private RadioButton optOrigen;
        private RadioButton optMarca;
        private ListBox lstResultados;
        private Button btnConsultar;
    }
}
