namespace liaqatiV10.Services.Repositories
{

    public class IRepoProgramExercies
    {
        public readonly LiaqatiDBContext _context;

        public IRepoProgramExercies(LiaqatiDBContext context)
        {
            _context = context;
        }

        public async Task<bool> AddExercies_program(Exercies_program Exercies_program)
        {
            await _context.TblExercies_program.AddAsync(Exercies_program);
            await _context.SaveChangesAsync();
            return true;

        }

        public async Task<bool> DeleteExercies_program(string? id)
        {
            Exercies_program? sport = await _context.TblExercies_program.FirstOrDefaultAsync(p => p.Id == id);
            if (sport == null) { return false; }
            _context.TblExercies_program.Remove(sport);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<Exercies_program>> GetAllExercies_program()
        {
            return await _context.TblExercies_program
                .Include(x => x.Exercise)
                .Include(p => p.SportsProgram)
                .ToListAsync();
        }

        public async Task<Exercies_program?> GetExercies_program(string? id)
        {
            return await _context.TblExercies_program.FirstOrDefaultAsync(p => p.Id == id);
        }

        public List<Exercies_program> GetMultiExercies_program(string id, int week, int day)
        {
            return _context.TblExercies_program
                .Include(p => p.Exercise)
                .Where(program => program.SportsProgramId == id && program.Day == day && program.Week == week)
                .ToList();
        }

        public async Task<bool> UpdateExercies_program(Exercies_program Exercies_program)
        {
            _context.TblExercies_program.Update(Exercies_program);
            await _context.SaveChangesAsync();
            return true;
        }
    }


}
