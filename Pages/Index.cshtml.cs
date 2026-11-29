using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProjetoAV1.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public string Nome { get; set; } = string.Empty;

        [BindProperty]
        public string Email { get; set; } = string.Empty;

        // Quando o usuário clica em "Voltar" na Tela 2, os dados retornam via parâmetro e preenchem os campos
        public void OnGet(string? nome, string? email)
        {
            if (!string.IsNullOrEmpty(nome))
                Nome = nome;

            if (!string.IsNullOrEmpty(email))
                Email = email;
        }

        // Avança para o Formulário 2 levando os dados digitados
        public IActionResult OnPost()
        {
            return RedirectToPage("Tela2", new { nome = Nome, email = Email });
        }
    }
}
