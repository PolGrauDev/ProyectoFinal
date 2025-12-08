using ProyectoFinal.Models;

namespace ProyectoFinal.DAL
{
    public class IdiomaDAL
    {
        public Idioma GetIdiomaByID(int id)
        {
            try 
            {
                IntercambioCulturalContext dc = new IntercambioCulturalContext();

                Idioma idioma = dc.Idiomas.Where(i => i.IdIdioma == id).FirstOrDefault();

                return idioma;
            }
            catch 
            {
                return null;
            }
        }

        public List<Idioma> GetAllIdiomas()
        {
            try
            {
                IntercambioCulturalContext dc = new IntercambioCulturalContext();
                List<Idioma> idiomas = dc.Idiomas.ToList();
                return idiomas;
            }
            catch
            {
                return new List<Idioma>();
            }
        }
    }
}
