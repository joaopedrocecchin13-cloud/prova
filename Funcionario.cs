using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace prova
{
    public abstract class Funcionario 
    
    {

    public string Nome {get; get;}

    private string CPF { get; get;}

    private int Registro {get; get;}

    private float Salario {get; get;}

    public int Bonificacao {get; get;}

    public int Calculo {get; get;}
{

    public void BaterPonto(){
        return ("seu ponto foi batido...")
        }

    public void Salario(){


    return ("seu salario com a bonificacao será de " + salario + " e " + bonificacao + " neste mes")
     }
    }
    
}   

}
 