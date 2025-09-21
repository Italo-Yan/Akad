using Tipos_de_Dados.Models;

Pessoa pessoa1 = new Pessoa();

pessoa1.Nome = "Italo";
pessoa1.Idade = 21;
pessoa1.Apresentar();

string apresentacao = "Olá, seja bem vindo!";

// Obtendo a data atual
DateTime dataAtual = DateTime.Now;

int quantidade = 1;
Console.WriteLine("Quantidade: " + quantidade);
// Manipulando o valor da variável
quantidade = 10;
Console.WriteLine("Quantidade: " + quantidade);


double altura = 1.80;
decimal preco = 1.80M;
bool condicao = true;

Console.WriteLine(apresentacao);
Console.WriteLine("Hoje é: " + dataAtual.ToString("dd/MM/yyyy") + " e são " + dataAtual.ToString("HH:mm") + " horas.");
Console.WriteLine("Altura: " + altura.ToString("0.00"));
Console.WriteLine("Preço: " + preco);
Console.WriteLine("Condição: " + condicao);
