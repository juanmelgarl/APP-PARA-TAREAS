using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace WinFormsApp2.Domain
{
    public class Tarea
    {
        [Key] 
        public int ID {  get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public DateTime Fechacreacion { get; set; }
        public DateTime Fechalimite {  get; set; }
        public bool Estado {  get; set; }
        
    }
}
