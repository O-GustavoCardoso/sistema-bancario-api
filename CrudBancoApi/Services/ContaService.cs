using CrudBancoApi.Models.Exceptions;

namespace CrudBancoApi.Services
{
    public class ContaService
    {
        private readonly Banco _banco;

        public ContaService(Banco banco)
        {
            _banco = banco;
        }
        public void AbrirContaCorrente(string cpf, ContaCorrente conta)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                throw new ArgumentException("Cpf não informado");

            if (conta == null)
                throw new RecursoNaoEncontradoException("Conta não encontrada");

            Cliente cliente = _banco.BuscarCliente(cpf);
            if (cliente == null)
                throw new RecursoNaoEncontradoException("Cliente não encontrado");

            Conta contaVerificada = _banco.BuscarConta(conta.Numero);
            if (contaVerificada != null)
                throw new ArgumentException("Numero ja cadastrado");

            cliente.AdicionarConta(conta);
        }

        public void AbrirContaPoupanca(string cpf, ContaPoupanca conta)
        {
            if(string.IsNullOrWhiteSpace(cpf)) 
                throw new ArgumentException("Cpf não informado");

            if (conta == null)
                throw new RecursoNaoEncontradoException("Conta não encontrada");

            Cliente cliente = _banco.BuscarCliente(cpf);
            if (cliente == null)
                throw new RecursoNaoEncontradoException("Cliente não encontrado!");

            Conta contaVerificada = _banco.BuscarConta(conta.Numero);
            if (contaVerificada != null)
                throw new ArgumentException("Numero ja cadastrado");

            cliente.AdicionarConta(conta);       
        }
        public void Depositar(int numero, decimal valor)
        {
            if (numero <= 0 || valor <= 0)
                throw new ArgumentException("Numero ou valor inválido");

            Conta conta = _banco.BuscarConta(numero);

            if (conta == null)
                throw new RecursoNaoEncontradoException("Conta não encontrada");

            conta.Depositar(valor);
    
        }
        public void Sacar(int numero, decimal valor)
        {
            if (numero <= 0 || valor <= 0)
                throw new ArgumentException("Número ou valor inválido");

            Conta conta = _banco.BuscarConta(numero);

            if (conta == null)
                throw new RecursoNaoEncontradoException("Conta não encontrada");

            conta.Sacar(valor);
        }


        public Conta ConsultarSaldo(int numero)
        {
            if (numero <= 0)
                throw new ArgumentException("Número inválido");

            Conta conta = _banco.BuscarConta(numero);

            if (conta == null)
                throw new RecursoNaoEncontradoException("Conta não encontrada");

            return conta;
        }


        public List<Conta> ListarContas(string cpf)
        {
            if (string.IsNullOrWhiteSpace(cpf))
                throw new ArgumentException("CPF não informado");

            Cliente cliente = _banco.BuscarCliente(cpf);

            if (cliente == null)
                throw new RecursoNaoEncontradoException("Cliente não encontrado");

            return cliente.Contas;
        }
    }
}
