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
            btneditar.Text = "Editar";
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
            flowLayoutPanel1.Dock = DockStyle.Top;
            flowLayoutPanel1.Location = new Point(0, 0);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(633, 94);
            flowLayoutPanel1.TabIndex = 6;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint;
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
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dgvtarea;
        private Button btncrear;
        private Button btnborrar;
        private Button btneditar;
        private Button btnupdate;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}
