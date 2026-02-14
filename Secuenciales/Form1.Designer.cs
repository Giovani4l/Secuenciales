namespace Secuenciales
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
            btnAbrir = new Button();
            btnEscribir = new Button();
            btnLeer = new Button();
            txtContenido = new TextBox();
            txtRuta = new TextBox();
            lblRuta = new Label();
            lblContenido = new Label();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            SuspendLayout();
            // 
            // btnAbrir
            // 
            btnAbrir.Location = new Point(12, 12);
            btnAbrir.Name = "btnAbrir";
            btnAbrir.Size = new Size(120, 30);
            btnAbrir.TabIndex = 0;
            btnAbrir.Text = "Abrir Archivo";
            btnAbrir.UseVisualStyleBackColor = true;
            btnAbrir.Click += btnAbrir_Click;
            // 
            // btnEscribir
            // 
            btnEscribir.Location = new Point(150, 12);
            btnEscribir.Name = "btnEscribir";
            btnEscribir.Size = new Size(120, 30);
            btnEscribir.TabIndex = 1;
            btnEscribir.Text = "Guardar Archivo";
            btnEscribir.UseVisualStyleBackColor = true;
            btnEscribir.Click += btnEscribir_Click;
            // 
            // btnLeer
            // 
            btnLeer.Location = new Point(288, 12);
            btnLeer.Name = "btnLeer";
            btnLeer.Size = new Size(120, 30);
            btnLeer.TabIndex = 2;
            btnLeer.Text = "Leer Archivo";
            btnLeer.UseVisualStyleBackColor = true;
            btnLeer.Click += btnLeer_Click;
            // 
            // txtContenido
            // 
            txtContenido.Location = new Point(12, 122);
            txtContenido.Multiline = true;
            txtContenido.Name = "txtContenido";
            txtContenido.ScrollBars = ScrollBars.Vertical;
            txtContenido.Size = new Size(776, 316);
            txtContenido.TabIndex = 3;
            // 
            // txtRuta
            // 
            txtRuta.Location = new Point(12, 73);
            txtRuta.Name = "txtRuta";
            txtRuta.ReadOnly = true;
            txtRuta.Size = new Size(776, 23);
            txtRuta.TabIndex = 4;
            // 
            // lblRuta
            // 
            lblRuta.AutoSize = true;
            lblRuta.Location = new Point(12, 55);
            lblRuta.Name = "lblRuta";
            lblRuta.Size = new Size(97, 15);
            lblRuta.TabIndex = 5;
            lblRuta.Text = "Ruta del Archivo:";
            // 
            // lblContenido
            // 
            lblContenido.AutoSize = true;
            lblContenido.Location = new Point(12, 104);
            lblContenido.Name = "lblContenido";
            lblContenido.Size = new Size(66, 15);
            lblContenido.TabIndex = 6;
            lblContenido.Text = "Contenido:";
            // 
            // openFileDialog1
            // 
            openFileDialog1.Filter = "Archivos de texto|*.txt|Todos los archivos|*.*";
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.Filter = "Archivos de texto|*.txt|Todos los archivos|*.*";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblContenido);
            Controls.Add(lblRuta);
            Controls.Add(txtRuta);
            Controls.Add(txtContenido);
            Controls.Add(btnLeer);
            Controls.Add(btnEscribir);
            Controls.Add(btnAbrir);
            Name = "Form1";
            Text = "Archivos Secuenciales";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAbrir;
        private Button btnEscribir;
        private Button btnLeer;
        private TextBox txtContenido;
        private TextBox txtRuta;
        private Label lblRuta;
        private Label lblContenido;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
    }
}
