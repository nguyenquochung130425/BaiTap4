using BaiTap4.Models;
using Microsoft.AspNetCore.Mvc;

namespace BaiTap4.Controllers
{
    public class TodoController : Controller
    {
        static List<TaskItem> tasks = new List<TaskItem>()
        {
            new TaskItem{Id=1,Name="Đi chợ",IsCompleted=false},
            new TaskItem{Id=2,Name="Chơi thể thao",IsCompleted=false},
            new TaskItem{Id=3,Name="Chơi game",IsCompleted=false},
            new TaskItem{Id=4,Name="Học bài",IsCompleted=true}
        };

        public IActionResult Index()
        {
            return View(tasks);
        }

        public IActionResult Create()
        {
            return View();
        }

        

        [HttpPost]
        public IActionResult Create(TaskItem task)
        {
            tasks.Add(task);
            return RedirectToAction("Index");
        }

        public IActionResult Edit(int id)
        {
            var task = tasks.FirstOrDefault(x => x.Id == id);
            return View(task);
        }

        [HttpPost]
        public IActionResult Edit(TaskItem task)
        {
            var old = tasks.FirstOrDefault(x => x.Id == task.Id);

            old.Name = task.Name;
            old.IsCompleted = task.IsCompleted;

            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var task = tasks.FirstOrDefault(x => x.Id == id);

            tasks.Remove(task);

            return RedirectToAction("Index");
        }
    }
}