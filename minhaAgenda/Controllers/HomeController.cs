using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using minhaAgenda.Models;
using System.IO;
using System.Globalization;

namespace minhaAgenda.Controllers
{
    public class HomeController : Controller
    {
        private const string CaminhoRaiz = @"C:\AnotacoesDiarias";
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

            string caminhoCompleto = ObterCaminhoDoArquivo(data);
            string conteudoNota = "";

            if(System.IO.File.Exists(caminhoCompleto))
            {
                conteudoNota = System.IO.File.ReadAllText(caminhoCompleto);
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
            string caminhoCompleto = ObterCaminhoDoArquivo(model.DataId);
            string? diretorio = Path.GetDirectoryName(caminhoCompleto);
            if(!string.IsNullOrEmpty(diretorio) && !Directory.Exists(diretorio))
            {
                Directory.CreateDirectory(diretorio);
            }

            System.IO.File.WriteAllText(caminhoCompleto, model.Conteudo ?? "");

            return RedirectToAction("EditarNota", new {data = model.DataId});

        }

        private string ObterCaminhoDoArquivo(string dataString)
        {
            if(DateTime.TryParseExact(dataString,"dd-MM-yyyy",null, DateTimeStyles.None, out DateTime dataObj))
            {
                string ano = dataObj.Year.ToString();

                string nomeMes = dataObj.ToString("MMMM", new CultureInfo("pt-BR"));

                nomeMes = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(nomeMes);

                string nomeArquivo = $"{dataString}.txt";

                return Path.Combine(CaminhoRaiz, ano, nomeMes, nomeArquivo);
            }

            return Path.Combine(CaminhoRaiz, "DataInvalida.txt");
        }
    }
}
