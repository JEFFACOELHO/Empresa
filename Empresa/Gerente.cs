using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Empresa
{
    public class Gerente : Funcionario  // indica Herança da classe Funcionario
    {
        public override double comissao() // Sobrescrevendo o método comissao da classe Funcionario
        {
            return base.comissao() * 0.05; // Retorna 5% do valor da comissão base
        }
    }
    
    }

