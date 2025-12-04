using EAD_04._12._25;

// Calculadora calculadora = new Calculadora();

// Console.WriteLine("Qual destes voce deseja fazer a operação:");
// Console.Write("1 - Soma ");
// Console.Write(" 2 - Diminuir ");
// Console.Write(" 3 - Divisao ");
// Console.Write(" 4 - Multiplicacao ");

// Console.WriteLine("Agora digite a operação que vc deseja:");
// string operacao = Console.ReadLine();

// Console.WriteLine("Agora digite o primeiro valor");
// double n1 = double.Parse(Console.ReadLine());

// Console.WriteLine("Agora digite o seguando valor");
// double n2 = double.Parse(Console.ReadLine());

// if (operacao == "1")
// {
//     Console.WriteLine("Seu valor e de: " + calculadora.Soma(n1, n2));
// }
// else if (operacao == "2")
// {
//      Console.WriteLine("Seu valor e de: " + calculadora.Diminuiu(n1, n2));
// }
// else if (operacao == "3")
// {
//      Console.WriteLine("Seu valor e de: " + calculadora.Divisao(n1, n2));
// }
// else if (operacao == "4")
// {
//      Console.WriteLine("Seu valor e de: " + calculadora.Multiplicacao(n1, n2));
// }
// else
// {
//     Console.WriteLine("Operação invalida");
// }

Produto produto = new Produto();

produto = null;
int contador = 0;

while (contador != 20)
{
    contador++;

    Console.WriteLine("Qual e a opção que voce deseja ?");
    Console.Write("1 - Cadastro de produtos ");
    Console.Write(" 2 - Exibir produto em estoque ");
    Console.Write(" 3 - Exibir o valor total em estoque ");
    Console.Write(" 4 - Sair ");

    contador = int.Parse(Console.ReadLine());

    switch (contador)
    {
        case 1:
        produto = new Produto();
            Console.WriteLine("Coloque o nome do produto");
            produto.nome = Console.ReadLine();

            Console.WriteLine("Coloque o valor do produto");
            produto.Preco= double.Parse(Console.ReadLine());

            Console.WriteLine("Coloque a quantidade de produtos");
            produto.Quantidade = int.Parse(Console.ReadLine());

            Console.WriteLine("Produto adicionado com sucesso");
            break;
        case 2:
            if (produto == null)
            {
                Console.WriteLine("Nenhum produto adicionado");
            }
            else
            {
                Console.WriteLine($"Voce contem {produto.nome}, {produto.Quantidade} em estoque, valor R${produto.Preco}");
            }
            break;

        case 3:
            if (produto == null)
            {
                Console.WriteLine("Não esta em estoque ainda");
            }
            else
            {
                Console.WriteLine($"O valor total e de, R${produto.valorTotal()}");
            }
            break;

        case 4:
        default:
            break;
    }
}