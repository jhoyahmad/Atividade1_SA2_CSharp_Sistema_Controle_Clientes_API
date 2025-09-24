namespace Atividade
{

    //Pessoa Jurídica Herda de Clientes
    class PessoaJuridica : Clientes 
    {
        public string Cnpj { get; set; }
        public string Ie { get; set; }

        public override void Pagar_Imposto(float valor)
        {
            this.Valor = valor;
            this.Valor_Imposto = this.Valor * 20 / 100;
            this.Total = this.Valor + this.Valor_Imposto;
        }

    }
}
