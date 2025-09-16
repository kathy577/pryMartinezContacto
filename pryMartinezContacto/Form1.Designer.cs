namespace pryMartinezContacto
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
            lblContacto = new Label();
            lblNumero = new Label();
            btnAgendar = new Button();
            btnCancelar = new Button();
            txtContacto = new TextBox();
            label1 = new Label();
            label2 = new Label();
            lstResumen = new ListBox();
            btnVerContactos = new Button();
            lblResultadoCantidad = new Label();
            lblResultadoFechaHora = new Label();
            txtNumero = new MaskedTextBox();
            SuspendLayout();
            // 
            // lblContacto
            // 
            lblContacto.AutoSize = true;
            lblContacto.Location = new Point(31, 35);
            lblContacto.Name = "lblContacto";
            lblContacto.Size = new Size(56, 15);
            lblContacto.TabIndex = 0;
            lblContacto.Text = "Contacto";
            // 
            // lblNumero
            // 
            lblNumero.AutoSize = true;
            lblNumero.Location = new Point(36, 88);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new Size(51, 15);
            lblNumero.TabIndex = 1;
            lblNumero.Text = "Número";
            // 
            // btnAgendar
            // 
            btnAgendar.Location = new Point(226, 158);
            btnAgendar.Name = "btnAgendar";
            btnAgendar.Size = new Size(97, 28);
            btnAgendar.TabIndex = 2;
            btnAgendar.Text = "Agendar";
            btnAgendar.UseVisualStyleBackColor = true;
            btnAgendar.Click += button1_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(133, 158);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(85, 28);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += button2_Click;
            // 
            // txtContacto
            // 
            txtContacto.Location = new Point(133, 35);
            txtContacto.Name = "txtContacto";
            txtContacto.Size = new Size(145, 23);
            txtContacto.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 326);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 5;
            label1.Text = "Cantidad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 368);
            label2.Name = "label2";
            label2.Size = new Size(70, 15);
            label2.TabIndex = 6;
            label2.Text = "Feha y Hora";
            // 
            // lstResumen
            // 
            lstResumen.FormattingEnabled = true;
            lstResumen.ItemHeight = 15;
            lstResumen.Location = new Point(22, 205);
            lstResumen.Name = "lstResumen";
            lstResumen.Size = new Size(286, 94);
            lstResumen.TabIndex = 7;
            // 
            // btnVerContactos
            // 
            btnVerContactos.Location = new Point(12, 158);
            btnVerContactos.Name = "btnVerContactos";
            btnVerContactos.Size = new Size(96, 26);
            btnVerContactos.TabIndex = 8;
            btnVerContactos.Text = "Ver Contactos";
            btnVerContactos.UseVisualStyleBackColor = true;
            btnVerContactos.Click += btnVerContactos_Click;
            // 
            // lblResultadoCantidad
            // 
            lblResultadoCantidad.AutoSize = true;
            lblResultadoCantidad.Location = new Point(140, 328);
            lblResultadoCantidad.Name = "lblResultadoCantidad";
            lblResultadoCantidad.Size = new Size(0, 15);
            lblResultadoCantidad.TabIndex = 9;
            // 
            // lblResultadoFechaHora
            // 
            lblResultadoFechaHora.AutoSize = true;
            lblResultadoFechaHora.Location = new Point(145, 368);
            lblResultadoFechaHora.Name = "lblResultadoFechaHora";
            lblResultadoFechaHora.Size = new Size(0, 15);
            lblResultadoFechaHora.TabIndex = 10;
            // 
            // txtNumero
            // 
            txtNumero.Location = new Point(133, 93);
            txtNumero.Mask = "(999)000-0000";
            txtNumero.Name = "txtNumero";
            txtNumero.Size = new Size(145, 23);
            txtNumero.TabIndex = 11;
            txtNumero.MaskInputRejected += txtNumero_MaskInputRejected;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(344, 418);
            Controls.Add(txtNumero);
            Controls.Add(lblResultadoFechaHora);
            Controls.Add(lblResultadoCantidad);
            Controls.Add(btnVerContactos);
            Controls.Add(lstResumen);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtContacto);
            Controls.Add(btnCancelar);
            Controls.Add(btnAgendar);
            Controls.Add(lblNumero);
            Controls.Add(lblContacto);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inicio";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblContacto;
        private Label lblNumero;
        private Button btnAgendar;
        private Button btnCancelar;
        private TextBox txtContacto;
        private Label label1;
        private Label label2;
        private ListBox lstResumen;
        private Button btnVerContactos;
        private Label lblResultadoCantidad;
        private Label lblResultadoFechaHora;
        private MaskedTextBox txtNumero;
    }
}
