using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsApp2.Domain;

namespace WinFormsApp2.Aplicattion
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        public Tarea Tareacreada { get; private set; }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void txttitulo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtdescripcion_TextChanged(object sender, EventArgs e)
        {

        }

        private void timecreacion_ValueChanged(object sender, EventArgs e)
        {

        }

        private void timefinal_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtestado_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnaceptar_Click(object sender, EventArgs e)
        {
            Tareacreada = new Tarea
            {
                ID = Tareacreada?.ID ?? 0,
                Descripcion = txtdescripcion.Text,
                Estado = checkboxestado.Checked,
                Titulo = txttitulo.Text,
                Fechacreacion = timecreacion.Value,
                Fechalimite = timefinal.Value,
            };
            DialogResult = DialogResult.OK;
            Close();
        }
        public void CargarTarea(Tarea tarea)
        {
            Tareacreada = tarea;
            txttitulo.Text = tarea.Titulo;
            txtdescripcion.Text = tarea.Descripcion;
            timecreacion.Value = tarea.Fechacreacion;
            timefinal.Value = tarea.Fechalimite;
            checkboxestado.Checked = tarea.Estado; 
        }
        private void checkboxestado_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
