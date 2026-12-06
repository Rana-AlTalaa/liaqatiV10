using liaqatiV10.Services;

namespace liaqatiV10.Pages.Programs
{
    public class EditProgramModel : PageModel
    {


        private readonly IRepoProgram _repoProgram;
        private readonly IRepoExercise _repoExercise;
        private readonly IRepoCategory _repoCategory;
        private readonly IRepoProgramExercies _repoProgramExercies;
        private readonly LiaqatiDBContext _context;
        public EditProgramModel(IRepoProgram repoProgram, IRepoExercise repoExercise, IRepoCategory repoCategory, IRepoProgramExercies repoProgramExercies, LiaqatiDBContext context)
        {
            _repoProgram = repoProgram;
            _repoExercise = repoExercise;
            _repoCategory = repoCategory;
            _repoProgramExercies = repoProgramExercies;
            _context = context;
        }

        [BindProperty(SupportsGet = true)]
        public List<SelectListItem> TraningTypeStatusList { get; set; }
        [BindProperty(SupportsGet = true)]
        public List<SelectListItem> EquipmentsTypeStatusList { get; set; }
        public List<SelectListItem> DifficultyStatusList { get; set; }
        [BindProperty(SupportsGet = true)]
        public int DifficultyStatus { get; set; }
        [BindProperty(SupportsGet = true)]
        public List<SelectListItem> BodyFocusStatusList { get; set; }
        public async Task<Exercise?> getExercise(string id)
        {
            var exercise = await _repoExercise.GetByIDAsync(id);

            return exercise;
        }


        public SelectList CatogeryName { get; set; }
        public List<SelectListItem> ExerciesName { get; set; }


        [BindProperty(SupportsGet = true)]
        public SportsProgram SportsProgram { get; set; }


        [BindProperty(SupportsGet = true)]
        public Exercies_program Exercies_program { get; set; }



        [BindProperty(SupportsGet = true)]
        public List<VmCheckBox> lstCheckBoxBodyFocus { get; set; }

        [BindProperty(SupportsGet = true)]
        public List<VmCheckBox> lstCheckBoxTrainingType { get; set; }

        public List<string> BodyFocus { get; set; } = Database.GetListOfBodyFocus().Select(b => b.Value).ToList();
        public List<string> TrainingType { get; set; } = Database.GetListOfTrainingType().Select(b => b.Value).ToList();


        private async Task LoadLookupsAsync(SportsProgram? sports = null)
        {
            TraningTypeStatusList = Database.GetListOfTrainingType();
            BodyFocusStatusList = Database.GetListOfBodyFocus();
            DifficultyStatusList = Database.GetListOfDifficulty();
            EquipmentsTypeStatusList = Database.GetListOfEquipment();

            if (sports != null)
            {
                if (sports.TrainingType != null)
                    foreach (var item in TraningTypeStatusList)
                        if (sports.TrainingType.Contains(item.Value))
                            item.Selected = true;

                if (sports.BodyFocus != null)
                    foreach (var item in BodyFocusStatusList)
                        if (sports.BodyFocus.Contains(item.Value))
                            item.Selected = true;

                if (sports.Equipment != null)
                    foreach (var item in EquipmentsTypeStatusList)
                        if (sports.Equipment.Contains(item.Value))
                            item.Selected = true;

                if (sports.Difficulty != null)
                    foreach (var item in DifficultyStatusList)
                        if (sports.Difficulty == Convert.ToInt32(item.Value))
                        {
                            DifficultyStatus = Convert.ToInt32(item.Value);
                            item.Selected = true;
                        }
            }

            string targetName = Database.GetListOfTargets()[nameof(SportsProgram)];
            CatogeryName = new SelectList(
                (await _repoCategory.GetAllAsync()).Where(c => c.Target == targetName || c.Target == nameof(SportsProgram)),
                nameof(Category.Id),
                nameof(Category.Name));

            ExerciesName = (await _repoExercise.GetAllAsync()).Select(a =>
                new SelectListItem
                {
                    Value = a.Id?.ToString(),
                    Text = a.Title
                }).ToList();
        }

        public async Task<IActionResult> OnGetAsync(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            SportsProgram? sportsProgram = await _repoProgram.GetProgram(id);
            if (sportsProgram == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, sportsProgram.Services?.UserId))
            {
                return Forbid();
            }

            await LoadLookupsAsync(sportsProgram);
            SportsProgram = sportsProgram;
            SportsProgram.Exercies_Programs = (SportsProgram.Exercies_Programs ?? new List<Exercies_program>())
                .OrderBy(x => x.Week).ThenBy(y => y.Day).ToList();

            return Page();
        }

        public async Task<IActionResult> OnPostEditProgramAsync()
        {
            var id = SportsProgram?.Id;
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            SportsProgram? item = await _repoProgram.GetProgram(id);
            if (item is null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, item.Services?.UserId))
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                await LoadLookupsAsync(item);
                SportsProgram = item;
                return Page();
            }

            if (TraningTypeStatusList == null || !TraningTypeStatusList.Any(ch => ch.Selected))
            {
                ModelState.AddModelError("SportsProgram.TrainingType", "حدد نوع تمرين واحداً على الأقل");
                await LoadLookupsAsync(item);
                SportsProgram = item;
                return Page();
            }
            if (BodyFocusStatusList == null || !BodyFocusStatusList.Any(ch => ch.Selected))
            {
                ModelState.AddModelError("SportsProgram.BodyFocus", "حدد منطقة تركيز واحدة على الأقل");
                await LoadLookupsAsync(item);
                SportsProgram = item;
                return Page();
            }
            if (DifficultyStatus == 0)
            {
                ModelState.AddModelError("SportsProgram.Difficulty", "حدد مستوى الصعوبة");
                await LoadLookupsAsync(item);
                SportsProgram = item;
                return Page();
            }
            if (EquipmentsTypeStatusList == null || !EquipmentsTypeStatusList.Any(ch => ch.Selected))
            {
                ModelState.AddModelError("SportsProgram.Equipment", "حدد أداة واحدة على الأقل");
                await LoadLookupsAsync(item);
                SportsProgram = item;
                return Page();
            }

            string bodyFocus = string.Join(',', BodyFocusStatusList.Where(ch => ch.Selected).Select(ch => ch.Value));
            string trainingType = string.Join(',', TraningTypeStatusList.Where(ch => ch.Selected).Select(ch => ch.Value));
            string equipment = string.Join(',', EquipmentsTypeStatusList.Where(ch => ch.Selected).Select(ch => ch.Value));

            if (item.Services != null && SportsProgram?.Services != null)
            {
                item.Services.Title = SportsProgram.Services.Title;
                item.Services.Price = SportsProgram.Services.Price;
                item.Services.Description = SportsProgram.Services.Description;
                if (!string.IsNullOrWhiteSpace(SportsProgram.Services.CategoryId))
                {
                    item.Services.CategoryId = SportsProgram.Services.CategoryId;
                }
            }

            item.Length = SportsProgram!.Length;
            item.BodyFocus = bodyFocus;
            item.Difficulty = DifficultyStatus;
            item.Equipment = equipment;
            item.TrainingType = trainingType;

            await _repoProgram.UpdateProgram(item);
            return RedirectToPage("./Index");
        }

        public async Task<IActionResult> OnPostDeleteProgExer(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            Exercies_program? x = await _repoProgramExercies.GetExercies_program(id);
            if (x == null)
            {
                return NotFound();
            }

            SportsProgram? sport = x.SportsProgramId != null ? await _repoProgram.GetProgram(x.SportsProgramId) : null;
            if (sport == null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, sport.Services?.UserId))
            {
                return Forbid();
            }

            await _repoProgramExercies.DeleteExercies_program(id);
            return RedirectToPage("Edit", new { id = sport.Id });
        }

        public async Task<IActionResult> OnPostEditProgExer()
        {
            if (string.IsNullOrWhiteSpace(Exercies_program?.Id))
            {
                return NotFound();
            }

            Exercies_program? exercies = await _repoProgramExercies.GetExercies_program(Exercies_program.Id);
            if (exercies == null)
            {
                return NotFound();
            }

            SportsProgram? sport = exercies.SportsProgramId != null ? await _repoProgram.GetProgram(exercies.SportsProgramId) : null;
            if (sport != null && !AdminAccess.CanManage(User, sport.Services?.UserId))
            {
                return Forbid();
            }

            exercies.Day = Exercies_program.Day;
            exercies.Week = Exercies_program.Week;
            exercies.ExerciseId = Exercies_program.ExerciseId;

            await _repoProgramExercies.UpdateExercies_program(exercies);
            return RedirectToPage("Edit", new { id = sport?.Id ?? Exercies_program.SportsProgramId });
        }

        public async Task<IActionResult> OnPostAddSystemAsync(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            SportsProgram? sports = await _repoProgram.GetProgram(id);
            if (sports is null)
            {
                return NotFound();
            }
            if (!AdminAccess.CanManage(User, sports.Services?.UserId))
            {
                return Forbid();
            }

            List<Exercies_program> list = _context.TblExercies_program
                .Where(x => x.SportsProgramId == id)
                .OrderBy(x => x.Week)
                .ThenBy(x => x.Day)
                .ToList();

            await LoadLookupsAsync(sports);
            SportsProgram = sports;
            SportsProgram.Exercies_Programs = list;

            return Page();
        }

        
        




    }
}
