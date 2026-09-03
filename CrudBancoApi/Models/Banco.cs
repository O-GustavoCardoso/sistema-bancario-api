public class Banco
{
    public List<Cliente> Clientes { get; private set; } = new();


    public void CadastrarCliente(Cliente cliente)
    {
        Clientes.Add(cliente);
    }

    public Cliente BuscarCliente(string cpf)
    {
        foreach (Cliente cliente in Clientes)
        {
            if (cliente.Cpf == cpf)
            {
                return cliente;
            }
        }
        return null;
    }

    public Conta BuscarConta(int numero)
    {
        foreach (Cliente cliente in Clientes)
        {
            Conta conta = cliente.BuscarConta(numero);

            if (conta != null)
            {
                return conta;
            }
        }

        return null;
    }
    public List<Cliente> ListarClientes()
    {
        return Clientes;
    }
}
