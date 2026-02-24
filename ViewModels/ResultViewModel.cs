namespace MinhaApiCrud.ViewModels;

public class ResultViewModel<T>
{
    public bool Success { get; private set; }
    public string Message { get; private set; }
    public T? Data { get; private set; }

    // Construtor para sucesso
    public ResultViewModel(T data, string message = "Operação realizada com sucesso")
    {
        Success = true;
        Message = message;
        Data = data;
    }

    // Construtor para erro
    public ResultViewModel(string message)
    {
        Success = false;
        Message = message;
        Data = default;
    }
}