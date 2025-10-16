using System;
using Jogo; 


// --- Lógica de Execução (Console.WriteLine, Random, e chamada do Rps) ---

Console.WriteLine("--- Jogo Pedra, Papel e Tesoura ---");
Console.Write("Escolha (Pedra, Papel ou Tesoura): ");

string jogadaDoUsuario = Console.ReadLine();

// Geração da jogada do computador (usando Random)
int jogadaDoComputadorInt = new Random().Next(3);
string jogadaComputadorTexto = "";

if (jogadaDoComputadorInt == 0)
{
    jogadaComputadorTexto = "Pedra";
}
else if (jogadaDoComputadorInt == 1)
{
    jogadaComputadorTexto = "Papel";
}
else
{
    jogadaComputadorTexto = "Tesoura";
}

Console.WriteLine($"O computador escolheu: {jogadaComputadorTexto}");

// 💥 Ponto Crucial: Chamada estática do método Rps 
// O método Rps é estático, então chamamos pela Classe: Kata.Rps
string resultadoDoJogo = Kata.Rps(jogadaDoUsuario, jogadaComputadorTexto);

Console.WriteLine($"\nResultado: {resultadoDoJogo}");

// Pausa o console para que você possa ver o resultado antes de fechar (Opcional, mas útil no VS)
Console.ReadKey();
