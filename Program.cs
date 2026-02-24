using FASE03AB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace carlos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Transacao.TransacaoPix meuPix = new Transacao.TransacaoPix();
            
            meuPix.Valor = 10000;
            meuPix.ChavePix = "conato@gemini.com";

            Transacao.TransacaoTed minhaTed = new Transacao.TransacaoTed();

            minhaTed.Valor = 5000;
            Console.WriteLine($"Valor do Pix: {meuPix.Valor}, meu Pix é válido?: {meuPix.Validar()}");
            Console.WriteLine($"Valor da Ted: {minhaTed.Valor}, é válido?: {minhaTed.Validar()}");
        }
    }
}