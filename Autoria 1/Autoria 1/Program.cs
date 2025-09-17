// See https://aka.ms/new-console-template for more information
// Programa para verificar se o usuário pode ou não entrar em uma festa (com base na sua idade)!
Console.WriteLine("Olá Boa noite! Qual é o seu nome?");
string Nome = Console.ReadLine();
Console.WriteLine("Quantos anos você tem?");
int Idade = int.Parse(Console.ReadLine());
if (Idade >= 18)
{
    Console.WriteLine($"Seja bem-vinda á festa, {Nome}!");
}
else if (Idade < 18)
{
    Console.WriteLine($"Desculpe,{Nome}, mas você não pode entrar na festa se for menor de idade!");
}
else
{
    Console.WriteLine("Resposta Inválida. Por favor informe a sua idade.");
}
Console.ReadKey();