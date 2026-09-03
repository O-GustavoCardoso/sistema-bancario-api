namespace CrudBancoApi.Models.Exceptions
{
    public class RecursoNaoEncontradoException : Exception
    {
        public RecursoNaoEncontradoException(string mensagem)
            : base(mensagem)
        {

        }
    }
}
