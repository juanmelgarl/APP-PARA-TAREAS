using System;
using System.Collections.Generic;
using System.Text;
using WinFormsApp2.Domain;

namespace WinFormsApp2.Repository
{
    public interface Itareaservice
    {
        void Agregar(Tarea tarea);
        void Actualizar(Tarea tarea);
        void Eliminar(int id);
        List<Tarea> Obtenertodo();
        List<Tarea> OrdenarDesc();
        List<Tarea> Tareapendiente();
}
}
