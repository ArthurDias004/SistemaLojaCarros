using System;
using LojaCarros.App.Data;

namespace LojaCarros.App.Services
{
    public class ConsultaService
    {

        public void ExecutarConsultas()
        {

            using (var db = new AppDbContext())
            {


                // CONSULTA 1

                var consulta1 =
                    from cliente in db.Clientes
                    join carro in db.Carros
                    on cliente.Id equals carro.ClienteId

                    select new
                    {
                        Cliente = cliente.Nome,
                        Carro = carro.Modelo
                    };


                Console.WriteLine("=== CLIENTES E CARROS ===");


                foreach (var item in consulta1)
                {
                    Console.WriteLine(
                    $"{item.Cliente} - {item.Carro}");
                }



                // CONSULTA 2

                var consulta2 =
                    db.Carros
                    .GroupBy(c => c.Marca)
                    .Select(g => new
                    {

                        Marca = g.Key,

                        Quantidade = g.Count()

                    });



                Console.WriteLine();

                Console.WriteLine("=== QUANTIDADE POR MARCA ===");


                foreach (var item in consulta2)
                {

                    Console.WriteLine(
                    $"{item.Marca}: {item.Quantidade}");

                }





                // CONSULTA 3

                var consulta3 =
                    db.Carros
                   .GroupBy(c => c.Marca)
    .               Select(g => new
                   {
                      Marca = g.Key,
                      Quantidade = g.Count()
                   })
                 .Where(g => g.Quantidade > 2);


                Console.WriteLine("\n=== MARCAS COM MAIS DE 2 CARROS ===");

                foreach (var item in consulta3)
                {
                    Console.WriteLine($"{item.Marca} - {item.Quantidade} carros");
                }
            }
            
        }

    }
}