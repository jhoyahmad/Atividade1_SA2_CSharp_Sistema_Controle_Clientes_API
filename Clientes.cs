namespace Atividade
{
    class Clientes 
    {
        public string Nome { get; set; }
        public string Endereco { get; set; }
        public float Valor { get; set; } 
        public float Valor_Imposto { get; set; }
        public float Total { get; set; }

        public virtual void Pagar_Imposto(float valor)
        {
            this.Valor = valor;
            this.Valor_Imposto = this.Valor * 10 / 100;
            this.Total = this.Valor + this.Valor_Imposto;
        }
    }
}
