namespace WinFormsApp2
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dgvtarea = new DataGridView();
            btncrear = new Button();
            btnborrar = new Button();
            btneditar = new Button();
            btnupdate = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            button1 = new Button();
            btntareapendiente = new Button();
            button4 = new Button();
            button3 = new Button();
            label1 = new Label();
            txtcantidad = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dgvtarea).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvtarea
            // 
            dgvtarea.AllowUserToAddRows = false;
            dgvtarea.AllowUserToDeleteRows = false;
            dgvtarea.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvtarea.Location = new Point(0, 100);
            dgvtarea.Name = "dgvtarea";
            dgvtarea.ReadOnly = true;
            dgvtarea.Size = new Size(633, 350);
            dgvtarea.TabIndex = 1;
            // 
            // btncrear
            // 
            btncrear.Location = new Point(84, 3);
            btncrear.Name = "btncrear";
            btncrear.Size = new Size(75, 23);
            btncrear.TabIndex = 2;
            btncrear.Text = "Crear";
            btncrear.UseVisualStyleBackColor = true;
            btncrear.Click += btncrear_Click;
            // 
            // btnborrar
            // 
            btnborrar.Location = new Point(165, 3);
            btnborrar.Name = "btnborrar";
            btnborrar.Size = new Size(75, 23);
            btnborrar.TabIndex = 3;
            btnborrar.Text = "Borrar";
            btnborrar.UseVisualStyleBackColor = true;
            btnborrar.Click += btnborrar_Click;
            // 
            // btneditar
            // 
            btneditar.Location = new Point(246, 3);
            btneditar.Name = "btneditar";
            btneditar.Size = new Size(75, 23);
            btneditar.TabIndex = 4;
            btneditar.Text = "EDITAR";
            btneditar.UseVisualStyleBackColor = true;
            btneditar.Click += btneditar_Click;
            // 
            // btnupdate
            // 
            btnupdate.Location = new Point(3, 3);
            btnupdate.Name = "btnupdate";
            btnupdate.Size = new Size(75, 23);
            btnupdate.TabIndex = 5;
            btnupdate.Text = "Actualizar";
            btnupdate.UseVisualStyleBackColor = true;
            btnupdate.Click += btnupdate_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(btnupdate);
            flowLayoutPanel1.Controls.Add(btncrear);
            flowLayoutPanel1.Controls.Add(btnborrar);
            flowLayoutPanel1.Controls.Add(btneditar);
            flowLayoutPanel1.Controls.Add(button1);
            flowLayoutPanel1.Controls.Add(btntareapendiente);
            flowLayoutPanel1.Controls.Add(button4);
            flowLayoutPanel1.Controls.Add(button3);
            flowLayoutPanel1.Controls.Add(label1);
            flowLayoutPanel1.Controls.Add(txtcantidad);
            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(633, 94);
            flowLayoutPanel1.TabIndex = 6;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint;
            // 
            // button1
            // 
            button1.Location = new Point(327, 3);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 6;
            button1.Text = "Ordenar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btntareapendiente
            // 
            btntareapendiente.Location = new Point(408, 3);
            btntareapendiente.Name = "btntareapendiente";
            btntareapendiente.Size = new Size(102, 23);
            btntareapendiente.TabIndex = 7;
            btntareapendiente.Text = "Ordenartarea";
            btntareapendiente.UseVisualStyleBackColor = true;
            btntareapendiente.Click += btntareapendiente_Click;
            // 
            // button4
            // 
            button4.Location = new Point(516, 3);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 9;
            button4.Text = "Editar";
            button4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(3, 32);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 8;
            button3.Text = "Editar";
            button3.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(84, 29);
            label1.Name = "label1";
            label1.Size = new Size(108, 15);
            label1.TabIndex = 10;
            label1.Text = "Cantidad de tareas:";
            // 
            // txtcantidad
            // 
            txtcantidad.Location = new Point(198, 32);
            txtcantidad.Name = "txtcantidad";
            txtcantidad.Size = new Size(100, 23);
            txtcantidad.TabIndex = 11;
            txtcantidad.TextChanged += txtcantidad_TextChanged;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(633, 450);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(dgvtarea);
            Name = "Form2";
            Text = "Mainform";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)dgvtarea).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dgvtarea;
        private Button btncrear;
        private Button btnborrar;
        private Button btneditar;
        private Button btnupdate;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button button1;
        private Button btntareapendiente;
        private Button button3;
        private Button button4;
        private Label label1;
        private TextBox txtcantidad;
    }
}
