using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;

namespace WebApplication1.Controllers
{
    public class StudentController : Controller
    {


        private readonly SchoolDbContext _context;

        // Inject SchoolDbContext vào Controller
        public StudentController(SchoolDbContext context)
        {
            _context = context;
        }

        // Action để hiển thị danh sách sinh viên
        public async Task<IActionResult> Index()
        {
            // Lấy toàn bộ danh sách sinh viên từ DB
            var students = await _context.Students.ToListAsync(); //SELECT * FROM Student
            return View(students);


        }

        // 1. Action GET: Trả về giao diện trang Thêm mới
        public IActionResult Create()
        {
            return View();
        }

        // 2. Action POST: Nhận dữ liệu từ Form và lưu vào Database
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WebApplication1.Models.Domain.Student student)
        {
            if (ModelState.IsValid)
            {
                _context.Add(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);


        }

        // 1. Action GET: Tìm sinh viên theo ID và hiển thị lên Form Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            return View(student);
        }

        // 2. Action POST: Cập nhật thông tin mới vào Database
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WebApplication1.Models.Domain.Student student)
        {
            if (id != student.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(student);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }
        // 1. Action GET: Hiển thị trang xác nhận xóa
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students.FirstOrDefaultAsync(m => m.Id == id);
            if (student == null) return NotFound();

            return View(student);
        }

        // 2. Action POST: Thực hiện xóa thực sự trong Database
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
