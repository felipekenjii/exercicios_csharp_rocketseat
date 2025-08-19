namespace RocketSeat;
class RocketSeatExercicios
{
    static void Main()
    {
        Exercicio01();
        Exercicio02();
        Exercicio03();
        Exercicio04();
        Console.WriteLine(Exercicio05());
        Exercicio06();
        
    }

    static void Exercicio01()
    {
        Console.WriteLine("Digite o seu nome completo: ");
        string nome = Console.ReadLine();

        Console.WriteLine($"Olá, {nome}! Seja muito bem-vindo!");
    }

    static void Exercicio02()
    {
        Console.WriteLine("\nDigite o seu nome: ");
        string nome = Console.ReadLine();

        Console.WriteLine("Digite o seu sobrenome: ");
        string sobrenome = Console.ReadLine();

        Console.WriteLine($"{nome + " " + sobrenome}");
    }

    static void Exercicio03()
    {
        double valor1 = 12.5;
        double valor2 = 0;

        Console.WriteLine($"\nSoma: {valor1 + valor2}");
        Console.WriteLine($"Subtração: {valor1 - valor2}");
        Console.WriteLine($"Multiplicação: {valor1 * valor2}");

        if (valor2 == 0)
        {
            Console.WriteLine("Impossível realizar divisão por zero");
        }
        else
            Console.WriteLine($"Divisão: {valor1 / valor2}");

        Console.WriteLine($"Média: {(valor1 + valor2) / 2}");
    }

    static void Exercicio04()
    {
        Console.WriteLine("\nDigite uma palavra: ");
        string palavra = Console.ReadLine();

        int quantidade = 0;

        for(int i = 0; i < palavra.Length; i++)
        {
            if (palavra[i] == ' ')
                continue;

            quantidade++;
        }

        Console.WriteLine($"Quantidade de caracteres: {quantidade}");
    }
        
    static bool Exercicio05()
    {
        Console.WriteLine("\nDigite a placa do seu veículo: ");
        string placa = Console.ReadLine();

        if (placa.Length == 7)
        {
            for (int i = 0; i < placa.Length; i++)
            {
                if (i <= 2)
                {
                    if (char.IsLetter(placa[i]))
                    {
                        continue;
                    }
                    else
                    {
                        return false;
                    }
                }
                else if (i >= 3)
                {
                    if(char.IsNumber(placa[i]))
                    {
                        continue;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        else
        {
            return false;
        }
    }

    static void Exercicio06()
    {
        Console.WriteLine("\nMenu de escolha");
        Console.WriteLine("1 | Formato completo (dia, mês, ano, hora, minutos, segundos)");
        Console.WriteLine("2 | Formato (xx/xx/xxxx)");
        Console.WriteLine("3 | Formato 24 horas");
        Console.WriteLine("4 | Formato mês por extenso (xx/mês/xxxx)");

        Console.WriteLine("Digite a opção desejada: ");
        DateTime data = DateTime.Now;
        int opcao = int.Parse(Console.ReadLine());

        switch(opcao)
        {
            case 1:
                Console.WriteLine(data);
                break;
            case 2:
                Console.WriteLine(data.ToString("dd/MM/yyyy"));
                break;
            case 3:
                Console.WriteLine(data.ToString("HH:mm:ss"));
                break;
            case 4:
                Console.WriteLine(data.ToString("dd/MMMM/yyyy"));
                break;
            default:
                Console.WriteLine("Opção inválida, tente novamente!");  
                break;
        }
    }
}