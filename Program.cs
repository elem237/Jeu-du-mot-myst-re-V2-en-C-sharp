using System;
using System.Runtime.InteropServices;

class Program
{
    static void Main()
    {
        Console.WriteLine("Bienvenu sur le === Jeu du mot mystère === ");
        Random rnd = new Random();
        while (true)
        {
            Console.Write("Joueur 1 veuillez entrer votre mot secret : ");
            string mot1 = Console.ReadLine()?.Trim() ??"";
            Console.Clear();
            Console.Write("Joueur 2 veuillez entrer votre mot secret : ");
            string mot2 = Console.ReadLine()?.Trim() ??"";
            Console.Clear();

            if (string.IsNullOrEmpty(mot1) || string.IsNullOrEmpty(mot2))
            {
                Console.WriteLine("Un joueur n'a pas donné de Mot - Veuilez recommencer svp.");
                continue;
            }

            mot1 = mot1.ToLowerInvariant();
            mot2 = mot2.ToLowerInvariant();
            int n1 = mot1.Length;
            int n2 = mot2.Length;

            char[] element1 = new char[n1];
            char[] element2 = new char[n2];

            for (int i = 0; i < n1; i++) element1[i] = '_'; 
            for (int i = 0; i < n2; i++) element2[i] = '_';

            int pos1 = rnd.Next(n1);
            int pos2 = rnd.Next(n2);

            element1[pos1] = mot1[pos1];
            element2[pos2] = mot2[pos2];

            int essais1 = 10;
            int essais2 = 10;

            char joueur = rnd.Next(2) == 0 ? '1' : '2';
            Console.WriteLine($"Le joueur qui commence est : {(joueur == '1' ? "Joueur 1" : "Joueur 2")}");
            Console.WriteLine("Appuyez sur Entrée pour commencer...");
            Console.ReadLine();
            Console.Clear();

            bool gagne = false;
            char gagnant = '?';

            while((essais1 > 0 || essais2 > 0) && !gagne)
            {
                if(joueur == '1')
                {
                    if (essais1 == 0)
                    {
                        joueur = '2';
                        continue; 
                    }
                    Console.WriteLine("Tour du joueur 1 - vous devez deviner le mot du joueur 2");
                    AfficherElementEtEssais(element2, essais1);
                    string proposition = LirePropositionAvecVerificationLongueur(n2);
                    if (proposition == null) continue;

                    proposition = proposition.ToLowerInvariant();

                    int nouvellesRevelations = 0;
                    for (int i = 0; i < n2; i++)
                    {
                        if (proposition[i] == mot2[i] && element2[i] != mot2[i])
                        {
                            element2[i] = mot2[i];
                            nouvellesRevelations++;
                        }
                    }

                    if (proposition == mot2)
                    {
                        gagne = true;
                        gagnant = '1';
                        break;
                    }
                    else
                    {

                        essais1--;

                        if (nouvellesRevelations > 0)
                        {
                            Console.WriteLine($"Bravo - {nouvellesRevelations} lettre(s) révélée(s). Vous conservez le tour.");
                        }
                        else
                        {
                            Console.WriteLine("Aucune lettre bien placée. Le tour passe au Joueur 2.");
                            joueur = '2';
                        }
                    }
                }
                else
                {
                    if (essais2 == 0)
                    {
                        joueur = '1';
                        continue;
                    }

                    Console.WriteLine("Tour du joueur 2 - vous devez deviner le mot du joueur 1");
                    AfficherElementEtEssais(element1, essais2);
                    string proposition = LirePropositionAvecVerificationLongueur(n1);
                    if (proposition == null) continue;

                    proposition = proposition.ToLowerInvariant();

                    int nouvellesRevelations= 0;
                    for (int i = 0; i < n1; i++)
                    {
                        if (proposition[i] == mot1[i] && element1[i] != mot1[i])
                        {
                            element1[i] = mot1[i];
                            nouvellesRevelations++;   
                        }
                    }

                    if (proposition == mot1)
                    {
                        gagne = true;
                        gagnant = '2';
                        break;
                    }
                    else
                    {
                        essais2--;
                        if (nouvellesRevelations > 0 )
                        {
                            Console.WriteLine($"Bravo - {nouvellesRevelations} lettre(s) révélée(s). Vous conservez le tour.");
                        }
                        else
                        {
                            Console.WriteLine("Aucune lettre bien placée. Le tour passe au Joueur 1.");
                            joueur = '1';
                        }
                    }
                }

                Console.WriteLine($"Essais restants : Joueur 1 = {essais1}, Joueur 2 = {essais2}");
                Console.WriteLine("Appuyez sur Entrée pour continuer...");
                Console.ReadLine();
                Console.Clear();
            }

            if (gagne)
            {
                Console.WriteLine($"VICTOIRE DU JOUEUR {gagnant} !!!");
                if (gagnant== '1') Console.WriteLine($"Mot du joueur 2 : {mot2}");
                else Console.WriteLine($"Mot du joueur 1 : {mot1}");
            }
            else
            {
                Console.WriteLine("Les essais des deux joueurs sont terminés ou aucun joueur n'a deviné le mot adverse.");
                Console.WriteLine($"Mot du joueur 1 : {mot1}");
                Console.WriteLine($"Mot du joueur 2 : {mot2}");
            }
            if (!DemandeOuiNon("Voulez-vous lancer une nouvelle partie ? (o/n)"))
            {
                Console.WriteLine("Merci d'avoir joué. Au revoir !");
                break;
            }
            Console.Clear();
        }
    }


    static void AfficherElementEtEssais(char[] element, int essais)
    {
        Console.Write("Mot à deviner : ");
    for ( int i = 0; i < element.Length; i++)
    {
        Console.Write(element[i] + "");
    }
    Console.WriteLine();
    Console.WriteLine($"Essais restants pour vous : {essais}");
    }

    static string LirePropositionAvecVerificationLongueur(int longueurAttendue)
    {
        Console.WriteLine($"Entrez votre proposition (exactement {longueurAttendue} caractères) : ");
        string rep = Console.ReadLine()?.Trim() ?? "";
        if (rep.Length != longueurAttendue)
        {
            Console.WriteLine($"Proposition invalide : la longueur doit être {longueurAttendue}. Cet essai ne sera pas compté.");
            return null;
        }
        return rep;
    }

    static bool DemandeOuiNon(string question)
    {
        while (true)
        {
            Console.WriteLine(question);
            string rep = Console.ReadLine()?.Trim().ToLowerInvariant() ?? "";
            if (rep == "o" || rep == "oui") return true;
            if (rep == "n" || rep == "non") return false;
            Console.WriteLine("Réponse non reconnue. Répondez par 'o' (oui) ou 'n' (non).");
        }
    }
}