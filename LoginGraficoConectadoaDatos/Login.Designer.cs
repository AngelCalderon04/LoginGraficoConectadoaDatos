namespace LoginGraficoConectadoaDatos
{
    partial class Login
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
            btnaceptar = new Button();
            textusuario = new TextBox();
            textclave = new TextBox();
            this.lblusuario = new Label();
            lblclave = new Label();
            SuspendLayout();
            // 
            // btnaceptar
            // 
            btnaceptar.Location = new Point(256, 279);
            btnaceptar.Name = "btnaceptar";
            btnaceptar.Size = new Size(133, 46);
            btnaceptar.TabIndex = 0;
            btnaceptar.Text = "aceptar";
            btnaceptar.UseVisualStyleBackColor = true;
            btnaceptar.Click += btnaceptar_Click;
            // 
            // textusuario
            // 
            textusuario.Location = new Point(321, 90);
            textusuario.Name = "textusuario";
            textusuario.Size = new Size(150, 31);
            textusuario.TabIndex = 1;
            // 
            // textclave
            // 
            textclave.Location = new Point(321, 157);
            textclave.Name = "textclave";
            textclave.Size = new Size(150, 31);
            textclave.TabIndex = 2;
            // 
            // lblusuario
            // 
            this.lblusuario.AutoSize = true;
            this.lblusuario.Location = new Point(194, 90);
            this.lblusuario.Name = "lblusuario";
            this.lblusuario.Size = new Size(72, 25);
            this.lblusuario.TabIndex = 4;
            this.lblusuario.Text = "Usuario";
            // 
            // lblclave
            // 
            lblclave.AutoSize = true;
            lblclave.Location = new Point(194, 157);
            lblclave.Name = "lblclave";
            lblclave.Size = new Size(101, 25);
            lblclave.TabIndex = 5;
            lblclave.Text = "Contrasena";
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblclave);
            Controls.Add(this.lblusuario);
            Controls.Add(textclave);
            Controls.Add(textusuario);
            Controls.Add(btnaceptar);
            Name = "Login";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnaceptar;
        private TextBox textusuario;
        private TextBox textclave;
        private Button button2;
        private Label label1;
        private Label lblclave;
    }
}
