using System;
using System.Collections.Generic;
using System.Text;

namespace LojaCarros.App.Models
{
    public class Cliente
    {

        public int Id { get; set; }

        public string Nome { get; set; }


        public List<Carro> Carros { get; set; }

    }
}