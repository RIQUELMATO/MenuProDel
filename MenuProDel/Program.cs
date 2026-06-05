void MostrarOpções()
{
    Console.WriteLine("1: checker serial");
    Console.WriteLine("2: mac ou ip");
    Console.WriteLine("3: desban pr1");
    Console.WriteLine("4: save");
    Console.WriteLine("5: checker Disck");
    Console.WriteLine("6: exit");
}


Console.WriteLine("______________________________________");
Console.WriteLine("\r\n███╗░░░███╗███████╗███╗░░██╗██╗░░░██╗\r\n████╗░████║██╔════╝████╗░██║██║░░░██║\r\n██╔████╔██║█████╗░░██╔██╗██║██║░░░██║\r\n██║╚██╔╝██║██╔══╝░░██║╚████║██║░░░██║\r\n██║░╚═╝░██║███████╗██║░╚███║╚██████╔╝\r\n╚═╝░░░░░╚═╝╚══════╝╚═╝░░╚══╝░╚═════╝░\r\n\r\n███████╗███████╗██╗\r\n██╔════╝██╔════╝██║\r\n█████╗░░█████╗░░██║\r\n██╔══╝░░██╔══╝░░██║\r\n███████╗██║░░░░░██║\r\n╚══════╝╚═╝░░░░░╚═╝");
Console.WriteLine("______________________________________");

MostrarOpções();
Console.Write("Digite a sua opção: ");
string opção = Console.ReadLine()!;
int opçãoInt = int.Parse(opção);

switch (opçãoInt)
{
    case 1:
        Console.WriteLine();
        break;
    case 2:
        Console.WriteLine("Opção 2 selecionada: mac ou ip");
        break;
    case 3:
        Console.WriteLine("Opção 3 selecionada: desban pr1");
        break;
    case 4:
        Console.WriteLine("Opção 4 selecionada: save");
        break;
    case 5:
        Console.WriteLine("Opção 6 selecionada: checker Disck");
        break;
    case 6:
        Console.WriteLine("Opção 5 selecionada: exit");
        break;
    default:
        Console.WriteLine("Opção inválida. Por favor, selecione uma opção válida.");
        break;
}