namespace WinFormsApp2.Aplicattion
{
    partial class Form3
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
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btnaceptar = new Button();
            txttitulo = new TextBox();
            txtdescripcion = new TextBox();
            timecreacion = new DateTimePicker();
            timefinal = new DateTimePicker();
            labl = new Label();
            checkboxestado = new CheckBox();
            panel1 = new Panel();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(137, 120);
            label3.Name = "label3";
            label3.Size = new Size(69, 15);
            label3.TabIndex = 2;
            label3.Text = "Descripcion";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(137, 163);
            label4.Name = "label4";
            label4.Size = new Size(83, 15);
            label4.TabIndex = 3;
            label4.Text = "Fechacreacion";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(153, 68);
            label5.Name = "label5";
            label5.Size = new Size(38, 15);
            label5.TabIndex = 4;
            label5.Text = "Titulo";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(138, 209);
            label6.Name = "label6";
            label6.Size = new Size(68, 15);
            label6.TabIndex = 5;
            label6.Text = "Fechalimite";
            // 
            // btnaceptar
            // 
            btnaceptar.Location = new Point(228, 332);
            btnaceptar.Name = "btnaceptar";
            btnaceptar.Size = new Size(75, 23);
            btnaceptar.TabIndex = 6;
            btnaceptar.Text = "Aceptar";
            btnaceptar.UseVisualStyleBackColor = true;
            btnaceptar.Click += btnaceptar_Click;
            // 
            // txttitulo
            // 
            txttitulo.Location = new Point(120, 94);
            txttitulo.Name = "txttitulo";
            txttitulo.Size = new Size(100, 23);
            txttitulo.TabIndex = 7;
            txttitulo.TextChanged += txttitulo_TextChanged;
            // 
            // txtdescripcion
            // 
            txtdescripcion.Location = new Point(120, 138);
            txtdescripcion.Name = "txtdescripcion";
            txtdescripcion.Size = new Size(100, 23);
            txtdescripcion.TabIndex = 9;
            txtdescripcion.TextChanged += txtdescripcion_TextChanged;
            // 
            // timecreacion
            // 
            timecreacion.Format = DateTimePickerFormat.Custom;
            timecreacion.Location = new Point(84, 183);
            timecreacion.Name = "timecreacion";
            timecreacion.Size = new Size(200, 23);
            timecreacion.TabIndex = 13;
            timecreacion.ValueChanged += timecreacion_ValueChanged;
            // 
            // timefinal
            // 
            timefinal.Format = DateTimePickerFormat.Short;
            timefinal.Location = new Point(84, 227);
            timefinal.Name = "timefinal";
            timefinal.Size = new Size(200, 23);
            timefinal.TabIndex = 14;
            timefinal.ValueChanged += timefinal_ValueChanged;
            // 
            // labl
            // 
            labl.AutoSize = true;
            labl.Location = new Point(26, 21);
            labl.Name = "labl";
            labl.Size = new Size(71, 15);
            labl.TabIndex = 15;
            labl.Text = "Estado tarea";
            // 
            // checkboxestado
            // 
            checkboxestado.AutoSize = true;
            checkboxestado.Location = new Point(15, 51);
            checkboxestado.Name = "checkboxestado";
            checkboxestado.Size = new Size(91, 19);
            checkboxestado.TabIndex = 16;
            checkboxestado.Text = "Completada";
            checkboxestado.UseVisualStyleBackColor = true;
            checkboxestado.CheckedChanged += checkboxestado_CheckedChanged;
            // 
            // panel1
            // 
            panel1.Controls.Add(checkboxestado);
            panel1.Controls.Add(labl);
            panel1.Location = new Point(45, 283);
            panel1.Name = "panel1";
            panel1.Size = new Size(112, 100);
            panel1.TabIndex = 17;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(383, 450);
            Controls.Add(panel1);
            Controls.Add(timefinal);
            Controls.Add(timecreacion);
            Controls.Add(txtdescripcion);
            Controls.Add(txttitulo);
            Controls.Add(btnaceptar);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Name = "Form3";
            Text = "Form3";
            Load += Form3_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btnaceptar;
        private TextBox txttitulo;
        private TextBox txtdescripcion;
        private DateTimePicker timecreacion;
        private DateTimePicker timefinal;
        private Label labl;
        private CheckBox checkboxestado;
        private Panel panel1;
    }
}