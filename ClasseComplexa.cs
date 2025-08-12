using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AulaPratica1
{
    public class ClasseComplexa : IImprimirValores
    {
        public int PropInt {  get; set; }
        public bool PropBool { get; set; }
        public decimal PropDecimal { get; set; }

        DateTime dataAtual;
        float floatField;

        public Direcoes Direcao { get; set; }
        public string PropInterface { get; set; }

        public enum Direcoes
        {
            Cima = 1,
            Baixo = 10,
            LadoEsquerdo = 20,
            LadoDireito = 67
        }
    }
}
