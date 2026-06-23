using System;
using System.Collections.Generic;
using System.Text;

namespace LojaCarros.App.Models
{

    public class Carro
    {

        public int Id { get; set; }

        public string Modelo { get; set; }

        public string Marca { get; set; }

        public double Valor { get; set; }



        public int ClienteId { get; set; }


        public Cliente Cliente { get; set; }


    }

}