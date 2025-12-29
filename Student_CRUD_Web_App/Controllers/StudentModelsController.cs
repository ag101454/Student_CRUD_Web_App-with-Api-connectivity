using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Student_CRUD_Web_App.Models;
using System.Text;

namespace Student_CRUD_Web_App.Controllers
{
    public class StudentModelsController : Controller
    {
        private readonly HttpClient _httpClient;
        
        private readonly string apiBaseUrl = "https://localhost:7186/api/StudentModels";

        public StudentModelsController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(apiBaseUrl);
        }

        
        public async Task<IActionResult> Index()
        {
            try
            {
                var response = await _httpClient.GetAsync(apiBaseUrl);

                if (!response.IsSuccessStatusCode)
                    return View(new List<StudentModel>());

                var json = await response.Content.ReadAsStringAsync();
                var students = JsonConvert.DeserializeObject<List<StudentModel>>(json);

                return View(students);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error connecting to API: {ex.Message}";
                return View(new List<StudentModel>());
            }
        }

        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                var response = await _httpClient.GetAsync($"{apiBaseUrl}/{id}");

                if (!response.IsSuccessStatusCode)
                    return NotFound();

                var json = await response.Content.ReadAsStringAsync();
                var student = JsonConvert.DeserializeObject<StudentModel>(json);

                return View(student);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error connecting to API: {ex.Message}";
                return View();
            }
        }

        
        public IActionResult Create()
        {
            return View();
        }

        // =========================
        // POST: StudentModels/Create
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Address")] StudentModel student)
        {
            if (!ModelState.IsValid)
                return View(student);

            try
            {
                var json = JsonConvert.SerializeObject(student);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(apiBaseUrl, content);

                if (response.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));

                ModelState.AddModelError("", "Unable to create student.");
                return View(student);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error connecting to API: {ex.Message}");
                return View(student);
            }
        }

        
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                var response = await _httpClient.GetAsync($"{apiBaseUrl}/{id}");

                if (!response.IsSuccessStatusCode)
                    return NotFound();

                var json = await response.Content.ReadAsStringAsync();
                var student = JsonConvert.DeserializeObject<StudentModel>(json);

                return View(student);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error connecting to API: {ex.Message}";
                return View();
            }
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Address")] StudentModel student)
        {
            if (id != student.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(student);

            try
            {
                var json = JsonConvert.SerializeObject(student);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{apiBaseUrl}/{id}", content);

                if (response.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));

                ModelState.AddModelError("", "Unable to update student.");
                return View(student);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error connecting to API: {ex.Message}");
                return View(student);
            }
        }

      
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            try
            {
                var response = await _httpClient.GetAsync($"{apiBaseUrl}/{id}");

                if (!response.IsSuccessStatusCode)
                    return NotFound();

                var json = await response.Content.ReadAsStringAsync();
                var student = JsonConvert.DeserializeObject<StudentModel>(json);

                return View(student);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error connecting to API: {ex.Message}";
                return View();
            }
        }

       
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"{apiBaseUrl}/{id}");

                if (response.IsSuccessStatusCode)
                    return RedirectToAction(nameof(Index));

                return BadRequest("Unable to delete student.");
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Error connecting to API: {ex.Message}";
                return View();
            }
        }
    }
}