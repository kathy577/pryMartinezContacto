namespace pryMartinezContacto
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblContacto = new Label();
            btnRegresar = new Button();
            btnSeguir = new Button();
            gpbContacto = new GroupBox();
            gpbContacto.SuspendLayout();
            SuspendLayout();
            // 
            // lblContacto
            // 
            lblContacto.AutoSize = true;
            lblContacto.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContacto.Location = new Point(188, 54);
            lblContacto.Name = "lblContacto";
            lblContacto.Size = new Size(24, 32);
            lblContacto.TabIndex = 0;
            lblContacto.Text = "-";
            lblContacto.Click += lblContacto_Click;
            // 
            // btnRegresar
            // 
            btnRegresar.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegresar.Location = new Point(42, 196);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(197, 64);
            btnRegresar.TabIndex = 1;
            btnRegresar.Text = "Regresar";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // btnSeguir
            // 
            btnSeguir.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSeguir.Location = new Point(282, 196);
            btnSeguir.Name = "btnSeguir";
            btnSeguir.Size = new Size(202, 64);
            btnSeguir.TabIndex = 2;
            btnSeguir.Text = "Seguir";
            btnSeguir.UseVisualStyleBackColor = true;
            btnSeguir.Click += btnSeguir_Click;
            // 
            // gpbContacto
            // 
            gpbContacto.BackColor = SystemColors.ActiveCaption;
            gpbContacto.Controls.Add(lblContacto);
            gpbContacto.Location = new Point(61, 12);
            gpbContacto.Name = "gpbContacto";
            gpbContacto.Size = new Size(423, 162);
            gpbContacto.TabIndex = 3;
            gpbContacto.TabStop = false;
            gpbContacto.Enter += groupBox1_Enter;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(525, 272);
            Controls.Add(gpbContacto);
            Controls.Add(btnSeguir);
            Controls.Add(btnRegresar);
            Name = "Form2";
            Text = "Ver Contactos";
            Load += Form2_Load;
            gpbContacto.ResumeLayout(false);
            gpbContacto.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblContacto;
        private Button btnRegresar;
        private Button btnSeguir;
        private GroupBox gpbContacto;
    }
}