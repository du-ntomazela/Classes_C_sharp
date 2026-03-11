using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Model
{
    internal class ContaBancaria
    {
        private String titular;
        private decimal saldo;

        //propriedades
        public String Titutlar
        { 
            get { return titular; }
            set {
                if (string.IsNullOrWhiteSpace(value)) 
                { 
                    throw new ArgumentException($"Valor indevido {value}! O valor para o campo Nome/Titular  "); 
                }    
                titular = value;
            } 
        }
        public decimal Saldo
        { 
            get { return saldo; }
            private set { saldo = value; }
        }

        //Construtor

        public ContaBancaria(string titular, decimal saldoInicial) { 
            this.titular = titular;
            this.saldo = saldoInicial;
        }

        // Metodos


        public void Depositar(decimal valor)
        {
            this.saldo += valor;
        }
        public void ConsultarSaldo() {
            Console.WriteLine($"{titular}, seu saldo é de {saldo}");        
        }
    }
}
