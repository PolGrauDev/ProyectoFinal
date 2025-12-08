using ProyectoFinal.Models;

namespace ProyectoFinal.DAL
{
    public class ActividadDAL
    {
        //private readonly IntercambioCulturalContext _context;

        //public ActividadDAL(IntercambioCulturalContext context)
        //{
        //    _context = context;
        //}

        //public ActividadDAL() { }

        public Actividad GetActividadByID(int id)
        {
            try
            {
                IntercambioCulturalContext dc = new IntercambioCulturalContext();

                Actividad actividad = dc.Actividads.Where(a => a.IdActividad == id).FirstOrDefault();
                //Actividad actividad = _context.Actividads.Where(a => a.IdActividad == id).FirstOrDefault();

                return actividad;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool ActividadExists(int id, string nombreActividad, DateOnly fechaActividad)
        {
            try
            {
                IntercambioCulturalContext dc = new IntercambioCulturalContext();
                if (dc.Actividads.Any(a => a.IdActividad == id || (a.NomActividad == nombreActividad && a.FchActividad == fechaActividad)))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public bool InsertarActividad(Actividad actividad)
        {
            try
            {
                IntercambioCulturalContext dc = new IntercambioCulturalContext();

                //_context.Actividads.Add(actividad);
                //_context.SaveChanges();

                dc.Actividads.Add(actividad);
                dc.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

    }
}
