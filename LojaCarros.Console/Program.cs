using LojaCarros.App.Data;
using LojaCarros.App.Models;
using LojaCarros.App.Services;

using (var db = new AppDbContext())
{
    db.Database.EnsureCreated();
}

bool rodando = true;

while (rodando)
{
    Console.WriteLine("\n=====================");
    Console.WriteLine("  CONSULTAS - LOJA DE CARROS");
    Console.WriteLine("\n=====================");
    Console.WriteLine("1 - Cadastrar Cliente e Carro");
    Console.WriteLine("2 - Executar Consultas LINQ");
    Console.WriteLine("0 - Sair");

    var opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            {
                using (var db = new AppDbContext())
                {
                    Console.WriteLine("\n=== CADASTRO DE CLIENTE ===");

                    Console.Write("Nome do cliente: ");
                    var nome = Console.ReadLine();

                    Console.WriteLine("\n=== CADASTRO DE CARRO ===");

                    Console.Write("Modelo: ");
                    var modelo = Console.ReadLine();

                    Console.Write("Marca: ");
                    var marca = Console.ReadLine();

                    Console.Write("Valor: ");
                    var valor = double.Parse(Console.ReadLine());

                    var cliente = new Cliente
                    {
                        Nome = nome
                    };

                    var carro = new Carro
                    {
                        Modelo = modelo,
                        Marca = marca,
                        Valor = valor,
                        Cliente = cliente
                    };

                    db.Clientes.Add(cliente);
                    db.Carros.Add(carro);

                    db.SaveChanges();

                    Console.WriteLine("\nDados salvos com sucesso!");
                }

                break;
            }

        case "2":
            {
                var service = new ConsultaService();
                service.ExecutarConsultas();

                Console.WriteLine("\n=== CONSULTAS FINALIZADAS ===");

                break;
            }

        case "0":
            {
                rodando = false;
                Console.WriteLine("Encerrando sistema...");
                break;
            }

        default:
            {
                Console.WriteLine("Opção inválida!");
                break;
            }
    }
}           