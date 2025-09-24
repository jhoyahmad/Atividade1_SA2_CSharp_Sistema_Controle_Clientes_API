// See https://aka.ms/new-console-template for more information
using System;

namespace Atividade
{
    class Program
    {
        static void Main(string[] args) 
        {
            Console.WriteLine("Informar Nome: ");
            string nome = Console.ReadLine();
            Console.WriteLine("Informar Endereço: ");
            string endereco = Console.ReadLine();

            Console.WriteLine("Pessoa Física(f) ou Jurídica(j)");
            string tipoCliente = Console.ReadLine(); //Irá receber Pessoa Física ou Jurídica

            if (tipoCliente == "f")
            {
                PessoaFisica pf = new PessoaFisica(); //pf é o objeto 
                pf.Nome = nome;
                pf.Endereco = endereco;

                //Pessoa Física 
                Console.WriteLine("Informa CPF: ");
                pf.Cpf = Console.ReadLine(); //Chama o Cpf
                Console.WriteLine("Informa RG: ");
                pf.Rg = Console.ReadLine();

                //Informa-se o valor da compra
                Console.WriteLine("Informar o Valor da Compra: ");
                pf.Valor = float.Parse(Console.ReadLine());//Irá converter a string para float

                pf.Pagar_Imposto(pf.Valor);

                //Irá exibir os valores dos dados preechidos
                Console.WriteLine("Exibindo Todos os Dados");
                Console.WriteLine("Nome: " + pf.Nome);
                Console.WriteLine("Endereço: " + pf.Endereco);
                Console.WriteLine("CPF: " + pf.Cpf);
                Console.WriteLine("RG: " + pf.Rg);
                Console.WriteLine("Valor da Compra: " + pf.Valor.ToString("C")); 
                Console.WriteLine("Valor do Imposto: " + pf.Valor_Imposto.ToString("C")); 
                Console.WriteLine("Valor Total: " + pf.Total.ToString("C")); 
                  
            }else if (tipoCliente == "j")
            {
                PessoaJuridica pj = new PessoaJuridica(); //pj é o objeto 
                pj.Nome = nome;
                pj.Endereco = endereco;

                //Pessoa Jurídica
                Console.WriteLine("Informa CNPJ: ");
                pj.Cnpj = Console.ReadLine(); //Chama o Cnpj
                Console.WriteLine("Informa IE: ");
                pj.Ie = Console.ReadLine();

                //Informa-se o valor da compra
                Console.WriteLine("Informar o Valor da Compra: ");
                pj.Valor = float.Parse(Console.ReadLine());//Irá converter a string para float
                pj.Pagar_Imposto(pj.Valor);

                //Irá exibir os valores do dados preechidos
                Console.WriteLine("Exibindo Todos os Dados");
                Console.WriteLine("Nome: " + pj.Nome);
                Console.WriteLine("Endereço: " + pj.Endereco);
                Console.WriteLine("CNPJ: " + pj.Cnpj);
                Console.WriteLine("IE: " + pj.Ie);
                Console.WriteLine("Valor da Compra: " + pj.Valor.ToString("C")); 
                Console.WriteLine("Valor do Imposto: " + pj.Valor_Imposto.ToString("C")); 
                Console.WriteLine("Valor Total: " + pj.Total.ToString("C")); 
        
            }else{
                Console.WriteLine("Você Informou o Valor Errado Entre 'f' ou 'j'");

            }
        }
    }
}
