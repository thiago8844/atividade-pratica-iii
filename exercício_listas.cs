using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // Nome do exercício = chave
    // Valor = tupla com dados
    static Dictionary<string, (string grupo, double carga, int repeticoes)> exercicios
        = new Dictionary<string, (string, double, int)>();

    static void Main()
    {
        int opcao;

        do
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1 - Adicionar exercício");
            Console.WriteLine("2 - Listar exercícios");
            Console.WriteLine("3 - Buscar exercício por nome");
            Console.WriteLine("4 - Filtrar por grupo muscular");
            Console.WriteLine("5 - Calcular carga total do treino");
            Console.WriteLine("6 - Exibir exercício mais pesado");
            Console.WriteLine("7 - Remover exercício");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");

            int.TryParse(Console.ReadLine(), out opcao);

            switch (opcao)
            {
                case 1: AdicionarExercicio(); break;
                case 2: ListarExercicios(); break;
                case 3: BuscarExercicio(); break;
                case 4: FiltrarGrupo(); break;
                case 5: CalcularCargaTotal(); break;
                case 6: ExercicioMaisPesado(); break;
                case 7: RemoverExercicio(); break;
                case 0: Console.WriteLine("Saindo..."); break;
                default: Console.WriteLine("Opção inválida."); break;
            }

        } while (opcao != 0);
    }

    static void AdicionarExercicio()
    {
        Console.Write("Nome: ");
        string nome = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("Nome inválido.");
            return;
        }

        Console.Write("Grupo muscular: ");
        string grupo = Console.ReadLine();

        Console.Write("Carga (kg): ");
        if (!double.TryParse(Console.ReadLine(), out double carga) || carga < 0)
        {
            Console.WriteLine("Carga inválida.");
            return;
        }

        Console.Write("Repetições: ");
        if (!int.TryParse(Console.ReadLine(), out int reps) || reps < 1)
        {
            Console.WriteLine("Repetições inválidas.");
            return;
        }

        exercicios[nome] = (grupo, carga, reps);

        Console.WriteLine("Exercício adicionado.");
    }

    static void ListarExercicios()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Nenhum exercício cadastrado.");
            return;
        }

        foreach (var ex in exercicios)
        {
            Console.WriteLine($"{ex.Key} - {ex.Value.grupo} - {ex.Value.carga} kg - {ex.Value.repeticoes} reps");
        }
    }

    static void BuscarExercicio()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        Console.Write("Nome do exercício: ");
        string nome = Console.ReadLine();

        if (exercicios.TryGetValue(nome, out var ex))
        {
            Console.WriteLine($"{nome} - {ex.grupo} - {ex.carga} kg - {ex.repeticoes} reps");
        }
        else
        {
            Console.WriteLine("Exercício não encontrado.");
        }
    }

    static void FiltrarGrupo()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        Console.Write("Grupo muscular: ");
        string grupoBusca = Console.ReadLine();

        var resultados = exercicios
            .Where(x => x.Value.grupo.Equals(grupoBusca, StringComparison.OrdinalIgnoreCase));

        if (!resultados.Any())
        {
            Console.WriteLine("Nenhum exercício encontrado.");
            return;
        }

        foreach (var ex in resultados)
        {
            Console.WriteLine($"{ex.Key} - {ex.Value.carga} kg - {ex.Value.repeticoes} reps");
        }
    }

    static void CalcularCargaTotal()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        double total = exercicios.Sum(x => x.Value.carga);
        Console.WriteLine($"Carga total: {total} kg");
    }

    static void ExercicioMaisPesado()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        var max = exercicios.OrderByDescending(x => x.Value.carga).First();

        Console.WriteLine($"Mais pesado: {max.Key} - {max.Value.carga} kg");
    }

    static void RemoverExercicio()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        Console.Write("Nome do exercício: ");
        string nome = Console.ReadLine();

        if (exercicios.Remove(nome))
        {
            Console.WriteLine("Exercício removido.");
        }
        else
        {
            Console.WriteLine("Exercício não encontrado.");
        }
    }
}