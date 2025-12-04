using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using WinFormsApp2.Domain;
using WinFormsApp2.Infrastructure.Data;

namespace WinFormsApp2.Repository
{
    public class Tareaservice : Itareaservice
    {
        private readonly DbContextOptions<AppDbContext> _options;
        public Tareaservice(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        public void Agregar(Tarea tarea)
        {
            using var db = new AppDbContext(_options);
            db.Tareas.Add(tarea);
            db.SaveChanges();
        }
        public void Eliminar(int id)
        {
            using var db = new AppDbContext(_options);
            var tarea = db.Tareas.FirstOrDefault(x => x.ID == id);
            if (tarea != null)
            {
                db.Tareas.Remove(tarea);
                db.SaveChanges();
            }


        }
        public List<Tarea> OrdenarDesc()
        {
            using var db = new AppDbContext(_options);
            return db.Tareas.OrderByDescending(x => x.ID).ToList();
     

        }
        public List<Tarea> Tareapendiente()
         {
        using var db = new AppDbContext(_options);
            return db.Tareas.Where(x => x.Estado == false).ToList();
            
     

        }
        public void Actualizar(Tarea tarea)
        {
            using var db = new AppDbContext(_options);
               db.Tareas.Update(tarea);
            db.SaveChanges();
        }
        public List<Tarea> Obtenertodo()
        {
            using var db = new AppDbContext(_options);
            return db.Tareas.ToList();
        }

    }
}