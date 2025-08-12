using DAL.Model;
using KhatiExtendedEF.Repositories;
using KhatiExtendedEF.UnitOfWork;
using KhatiExtendEFNugetImplementation.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace KhatiExtendEFNugetImplementation.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IRepository<Student> _studentRepo;
        private readonly IUnitOfWork<IEntity> _unitOfWork;
        public HomeController(ILogger<HomeController> logger, IRepository<Student> studentRepo,
            IUnitOfWork<IEntity> unitOfWork)
        {
            _studentRepo = studentRepo; 
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var model = new Student()
            {
                Name = "Washiq"
            };
            var result = await _unitOfWork.Commit(async () =>
            {
                var res = await _studentRepo.InsertAsync(model);
                return res;
            });

            var model1 = new Student()
            {
                Name = "A"
            };

            var model2 = new Student()
            {
                Name = "B"
            };

            var model3 = new Student()
            {
                Name = "C"
            };

            List<Student> students = new List<Student> { model1, model2, model3 };

            var result1 = await _unitOfWork.Commit(async () =>
            {
                await _studentRepo.InsertRangeAsync(students);
            });

            var get = await _studentRepo.GetListAsync();
            var paginate = await _studentRepo.GetPagination(x => true, 1, 1);
            return Ok(new
            {
                all = get,
                paginate = paginate
            });
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}