using System.ComponentModel.DataAnnotations;

namespace MinhaApiCrud.ViewModels;

public class EditorTarefaViewModel
{
    [Required(ErrorMessage = "O título é obrigatório")]
    [StringLength(100,MinimumLength = 3,ErrorMessage = "O título deve ter entre 3 e 100 caracteres")]
    public string Title { get; set; } =  string.Empty;
    public string Description { get; set; } =  string.Empty;
    public bool Done { get; set; } = false;
}