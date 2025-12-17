using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using minhaAgenda.Models;
using System.IO;

namespace minhaAgenda.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult EditarNota(string data)
        {
            if(string.IsNullOrEmpty(data))
            {
                return RedirectToAction("Index");
            }

            string nomeDoArquivo = $"{data}.txt";
            string conteudoNota = "";

            if(System.IO.File.Exists(nomeDoArquivo))
            {
                conteudoNota = System.IO.File.ReadAllText(nomeDoArquivo);
            }

            DateTime dataObj;
            string dataBonita = data;

            if(DateTime.TryParseExact(data, "dd-MM-yyyy", null, System.Globalization.DateTimeStyles.None, out dataObj))
            {
                dataBonita = dataObj.ToString("dd/MM/yyyy");
            }

            var model = new NotaViewModel
            {
                DataFormatada = dataBonita,
                DataId = data,
                Conteudo = conteudoNota
            };
            return View("Notes", model);
        }

        [HttpPost]
        public IActionResult SalvarNota(NotaViewModel model)
        {
            System.IO.File.WriteAllText($"{model.DataId}.txt", model.Conteudo);
            return RedirectToAction("EditarNota", new { data = model.DataId});
        }
    }
}
