using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ProyectoFinal.Models;

namespace ProyectoFinal.DAL
{
    public class PaisDAL
    {
        private readonly IntercambioCulturalContext _context;
        private readonly ILogger<PaisDAL> _logger;

        public PaisDAL(IntercambioCulturalContext context, ILogger<PaisDAL> logger)
        {
            _context = context;
            _logger = logger;
        }

        public Task<List<Pai>> GetAllAsync()
        {
            return _context.Pais.OrderBy(p => p.Pais).ToListAsync();
        }
    }
}
