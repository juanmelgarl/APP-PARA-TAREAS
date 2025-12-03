using Microsoft.EntityFrameworkCore;
using System;
using System.Windows.Forms;
using WinFormsApp2.Domain;
using WinFormsApp2.Infrastructure.Data;
using WinFormsApp2.Repository;

namespace WinFormsApp2
{
    public partial class Form2 : Form
    {
        private Itareaservice tareaService;

        public Form2()
        {
            InitializeComponent();

            // Configuración del DbContext
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer("Server=JUANI\\SQLEXPRESS;Database=Tarea;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True");
            tareaService = new Tareaservice(optionsBuilder.Options);
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            ActualizarGrilla();
        }

        private void btncrear_Click(object sender, EventArgs e)
        {
            using var form3 = new Aplicattion.Form3();
            if (form3.ShowDialog() == DialogResult.OK)
            {
                var tarea = form3.Tareacreada;
                tareaService.Agregar(tarea);
                ActualizarGrilla();
            }
        }

        private void btneditar_Click(object sender, EventArgs e)
        {
            if (dgvtarea.CurrentRow?.DataBoundItem is Tarea tareaSeleccionada)
            {
                using var form3 = new Aplicattion.Form3();

                form3.CargarTarea(tareaSeleccionada);

                if (form3.ShowDialog() == DialogResult.OK)
                {
                    var tareaEditada = form3.Tareacreada;
                    tareaService.Actualizar(tareaEditada);
                    ActualizarGrilla();
                }
            }
        }


        private void btnborrar_Click(object sender, EventArgs e)
        {
            if (dgvtarea.CurrentRow?.DataBoundItem is Tarea tareaSeleccionada)
            {
                tareaService.Eliminar(tareaSeleccionada.ID);
                ActualizarGrilla();
            }
        }


        private void btnupdate_Click(object sender, EventArgs e)
        {
            ActualizarGrilla();
        }

        private void ActualizarGrilla()
        {
            dgvtarea.DataSource = null;
            dgvtarea.DataSource = tareaService.Obtenertodo();
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
