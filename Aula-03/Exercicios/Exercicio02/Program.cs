internal class Program
{
    private static void Main(string[] args)
    {
        double number1;
        double number2;
        double mat;

      
        Console.Write("Número 1: ");
        number1 = double.Parse(Console.ReadLine());       
        Console.Write("Número 2: ");
        number2 = double.Parse(Console.ReadLine());       

        Console.WriteLine("1 - Soma");
        Console.WriteLine("2 - Subtração");
        Console.WriteLine("3 - Multiplicação");
        Console.WriteLine("1 - Divisão");
      


        Console.Write("Opção: ");
        int opcao = int.Parse(Console.ReadLine());
        
        switch (opcao)
        {
            case 1:
                mat = number1 + number2;
                Console.WriteLine($"A soma do {number1} e {number2} é igual a {mat}");
                break;
            case 2:
                mat = number1 - number2;
                Console.WriteLine($"A subtração do {number1} e {number2} é igual a {mat}");
                break;
            case 3:
                mat = number1 * number2;
                Console.WriteLine($"A multiplicação do {number1} e {number2} é igual a {mat}");
                break;
            case 4:
                mat = number1 / number2;
                Console.WriteLine($"A divisão do {number1} e {number2} é igual a {mat}");
                break;
            default:
                Console.WriteLine("Opção Inválida!");
                break;
        }
        Console.WriteLine("===========================================");

    }
}