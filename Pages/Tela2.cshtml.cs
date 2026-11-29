using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProjetoAV1.Pages
{
    public class Tela2Model : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string Nome { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string Email { get; set; } = string.Empty;

        [BindProperty]
        public string Telefone { get; set; } = string.Empty;

        [BindProperty]
        public string Cidade { get; set; } = string.Empty;

        public string MensagemSucesso { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            // Caminho do arquivo cadastro.log na pasta raiz do projeto
            string caminhoLog = Path.Combine(Directory.GetCurrentDirectory(), "cadastro.log");

            // Formata a linha com data/hora e os dados das duas telas
            string linhaRegistro = $"[{DateTime.Now:dd/MM/yyyy HH:mm:ss}] Nome: {Nome} | E-mail: {Email} | Telefone: {Telefone} | Cidade: {Cidade}{Environment.NewLine}";

            // Grava ao final do arquivo LOG sem apagar os registros anteriores
            System.IO.File.AppendAllText(caminhoLog, linhaRegistro);

            MensagemSucesso = "Dados salvos com sucesso no final do arquivo cadastro.log!";
            return Page();
        }
    }
}
