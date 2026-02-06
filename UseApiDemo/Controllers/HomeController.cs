using APIDemo1.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;
using System.Text;
using System.Text.Json.Serialization;
using UseApiDemo.Models;
using static System.Net.WebRequestMethods;

namespace UseApiDemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private string apiBaseUrl = "https://localhost:7106/api/Employee";
        HttpClient client = new HttpClient();
        
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }
        [HttpGet]
        public IActionResult Index()
        {
            List<Employee> employees = new List<Employee>();
            var res = client.GetAsync(apiBaseUrl).Result;
            if (res.IsSuccessStatusCode)
            {
                string data = res.Content.ReadAsStringAsync().Result;
                var emp = JsonConvert.DeserializeObject<List<Employee>>(data);
                if (emp != null)
                {
                    employees = emp;
                }
                else
                {
                    return NotFound();
                }
            }
            return View(employees);
        }
        public IActionResult Privacy()
        {
            return View();
        }
        [HttpGet("{id}")]
        public IActionResult Details(int id)
        {
            if (id != null) {
                Employee employees = new Employee();
                HttpResponseMessage response = client.GetAsync($"{apiBaseUrl}/{id}").Result;
                if (response.IsSuccessStatusCode)
                {
                    string data = response.Content.ReadAsStringAsync().Result;
                    var emp = JsonConvert.DeserializeObject<Employee>(data);
                    if(emp != null)
                    {
                        employees = emp;
                        return View(employees);
                    }

                }
                
            }
            return NotFound();
        }
        [HttpGet]
        public IActionResult Edit(int? id)
        {
            if (id != null)
            {
                Employee employees = new Employee();
                var response = client.GetAsync($"{apiBaseUrl}/{id}").Result;
                if (response.IsSuccessStatusCode)
                {
                    string data = response.Content.ReadAsStringAsync().Result;
                    var emp = JsonConvert.DeserializeObject<Employee>(data);
                    if (emp != null)
                    {
                        employees = emp;
                        return View(employees);
                    }

                }

            }
            return NotFound();
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Employee employee)
        {
            if (ModelState.IsValid)
            {
                string data = JsonConvert.SerializeObject(employee);
                StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
                var url = $"{apiBaseUrl}/{employee.Id}";
                HttpResponseMessage response = await client.PutAsync(url, content);
                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] = "Data updated successfully";
                    return RedirectToAction("Index");
                }
            }
            return View(employee);
        }
        [HttpGet]
        public IActionResult Delete(int? id)
        {
            if (id != null)
            {
                Employee employees = new Employee();
                var response = client.GetAsync($"{apiBaseUrl}/{id}").Result;
                if (response.IsSuccessStatusCode)
                {
                    string data = response.Content.ReadAsStringAsync().Result;
                    var emp = JsonConvert.DeserializeObject<Employee>(data);
                    if (emp != null)
                    {
                        employees = emp;
                        return View(employees);
                    }

                }

            }
            return NotFound();
        }
        [HttpPost,ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(int? id)
        {
            if (id != null)
            {
              //  var url = $"{apiBaseUrl}/{Id}";
                HttpResponseMessage response = await client.DeleteAsync($"{apiBaseUrl}/{id}");
                if(response.IsSuccessStatusCode)
                {
                    TempData["Message"] = "Data deleted";
                    return RedirectToAction("Index");
                }
            }
            TempData["Message"] = "something went wrong";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Create()
        {
            Employee employees = new Employee();
            return View(employees);

        }
        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                string data = JsonConvert.SerializeObject(employee);
                StringContent content = new StringContent(data, Encoding.UTF8, "application/json");
                var url = "https://localhost:7106/api/Employee";
                HttpResponseMessage response = await client.PostAsync(url, content);
                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] = "Data inserted";
                    return RedirectToAction("Index");
                }
                else
                {
                    TempData["Message"] = "something went wrong";
                    return RedirectToAction("Index");
                }
            }
            return RedirectToAction("Index");
        }
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
