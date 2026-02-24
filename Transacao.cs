using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carlos
{
    public class Transacao
    {
        private decimal _valor;

        public decimal Valor
        {
            get { return _valor; }
            set
            {
                if (value > 0)
                {
                    _valor = value;
                }
                else
                {
                    Console.WriteLine("Erro: O valor deve ser maior que zero.");
                }
            }
        }
        public string Tipo { get; set; }
        public DateTime Data { get; set; } = DateTime.Now;
        public ContaBancaria ContaOrigem { get; set; }
        public ContaBancaria ContaDestino { get; set; }
        public virtual bool Validar()
        {
            return Valor > 0;
        }

        public class TransacaoPix : Transacao
        {
            public string ChavePix { get; set; }
            public override bool Validar()
            {
                return _valor > 0 && _valor <= 10000;
            }
        }
        public class TransacaoTed : Transacao 
        {
            public override bool Validar()
            {
                return _valor > 5000;
            }
        }

    }
}