using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova
{
    public abstract class Gerente : Funcionario
    {
            
            
        public void ReceberPagamento(){


        return ("seu salario com a bonificacao será de " + salario + " e " + bonificacao + " neste mes")
     }
        

    }
}