using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jogo
{

        public class Kata
        {
            // O método Rps (Pedra, Papel, Tesoura)
            public static string Rps(string p1, string p2)
            {
                // 1. Normalização da entrada do jogador 1 para "Pedra", "Papel", "Tesoura"
                if (!string.IsNullOrEmpty(p1))
                {
                    p1 = char.ToUpper(p1[0]) + p1.Substring(1).ToLower();
                }

                // 2. Validação de jogada inválida (Optei por fazer o p2 não ser normalizado, 
                // mas o Main deve garantir que a jogada do computador esteja correta)
                if (p1 != "Pedra" && p1 != "Papel" && p1 != "Tesoura")
                {
                    return "Jogada inválida! Por favor, escolha 'Pedra', 'Papel' ou 'Tesoura'.";
                }

                // 3. Empate
                if (p1 == p2)
                {
                    return "Empate!";
                }

                // 4. Casos de Vitória do Jogador 1 (p1)
                else if ((p1 == "Pedra" && p2 == "Tesoura") ||
                         (p1 == "Papel" && p2 == "Pedra") ||
                         (p1 == "Tesoura" && p2 == "Papel"))
                {
                    return "Você ganhou!";
                }

                // 5. Caso de Derrota
                else
                {
                    return "O computador ganhou!";
                }
            }
        }
}

