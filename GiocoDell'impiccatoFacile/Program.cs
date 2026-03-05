namespace GiocoDell_impiccatoFacile
{
    internal class Program
    {
        static string impiccatoSemplice(string impiccatoSemplice)
        {
            string parolaSegreta = "CASE";
            char[] visualizzazione = new char[parolaSegreta.Length];
            int tentativi = 10;
            bool vittoria = false;

            
            for (int i = 0; i < visualizzazione.Length; i++)
            {
                visualizzazione[i] = '_';
            }

            
            while (tentativi > 0 && !vittoria)
            {
                Console.WriteLine("Tentativi rimasti:" + tentativi);
                Console.WriteLine("Parola: " + string.Join(" ", visualizzazione));
                Console.WriteLine("Inserisci una lettera:");

                
                string input = Console.ReadLine();
                char lettera = char.ToUpper(input[0]);

                if (parolaSegreta.Contains(lettera))
                {
                    Console.WriteLine("La lettera è corretta!");
                    
                    for (int j = 0; j < parolaSegreta.Length; j++)
                    {
                        if (parolaSegreta[j] == lettera)
                        {
                            visualizzazione[j] = lettera;
                        }
                    }
                }
                else
                {
                    Console.WriteLine("La lettera è sbagliata!");
                    tentativi--;
                }

                
                string statoAttuale = new string(visualizzazione);
                if (statoAttuale.Contains("_"))
                {
                    vittoria = false;
                }
            }


            if (vittoria != false)
            {
                Console.WriteLine("HAI VINTO! La parola era: " + parolaSegreta);
            }
            else
            {
                Console.WriteLine("HAI PERSO! ");
            }

            return parolaSegreta;
        }
        static string impiccatoMedio(string impiccatoMedio)
        {
            string parolaSegreta = "TAVOLO";
            char[] visualizzazione = new char[parolaSegreta.Length];
            int tentativi = 10;
            bool vittoria = false;


            for (int i = 0; i < visualizzazione.Length; i++)
            {
                visualizzazione[i] = '_';
            }


            while (tentativi > 0 && !vittoria)
            {
                Console.WriteLine("Tentativi rimasti:" + tentativi);
                Console.WriteLine("Parola: " + string.Join(" ", visualizzazione));
                Console.WriteLine("Inserisci una lettera:");


                string input = Console.ReadLine();
                char lettera = char.ToUpper(input[0]);

                if (parolaSegreta.Contains(lettera))
                {
                    Console.WriteLine("La lettera è corretta!");

                    for (int j = 0; j < parolaSegreta.Length; j++)
                    {
                        if (parolaSegreta[j] == lettera)
                        {
                            visualizzazione[j] = lettera;
                        }
                    }
                }
                else
                {
                    Console.WriteLine("La lettera è sbagliata!");
                    tentativi--;
                }


                string statoAttuale = new string(visualizzazione);
                if (statoAttuale.Contains("_"))
                {
                    vittoria = false;
                }
            }


            if (vittoria != false)
            {
                Console.WriteLine("HAI VINTO! La parola era: " + parolaSegreta);
            }
            else
            {
                Console.WriteLine("HAI PERSO! ");
            }

            return parolaSegreta;
        }
        static string impiccatoDifficile(string impiccatoDifficile)
        {
            string parolaSegreta = "UNICO";
            char[] visualizzazione = new char[parolaSegreta.Length];
            int tentativi = 10;
            bool vittoria = false;


            for (int i = 0; i < visualizzazione.Length; i++)
            {
                visualizzazione[i] = '_';
            }


            while (tentativi > 0 && !vittoria)
            {
                Console.WriteLine("Tentativi rimasti:" + tentativi);
                Console.WriteLine("Parola: " + string.Join(" ", visualizzazione));
                Console.WriteLine("Inserisci una lettera:");


                string input = Console.ReadLine();
                char lettera = char.ToUpper(input[0]);

                if (parolaSegreta.Contains(lettera))
                {
                    Console.WriteLine("La lettera è corretta!");

                    for (int j = 0; j < parolaSegreta.Length; j++)
                    {
                        if (parolaSegreta[j] == lettera)
                        {
                            visualizzazione[j] = lettera;
                        }
                    }
                }
                else
                {
                    Console.WriteLine("La lettera è sbagliata!");
                    tentativi--;
                }


                string statoAttuale = new string(visualizzazione);
                if (statoAttuale.Contains("_"))
                {
                    vittoria = false;
                }
            }


            if (vittoria != false)
            {
                Console.WriteLine("HAI VINTO! La parola era: " + parolaSegreta);
            }
            else
            {
                Console.WriteLine("HAI PERSO! ");
            }


            return parolaSegreta;
        }

        static void Main(string[] args)
        {
            int tentativi = 6;
            Console.WriteLine("Progetto impiccato 05/03/2026");
            Console.Write("Scegli la difficoltà:  ");
            Console.Write("1) Facile (10 tentativi)  ");
            Console.Write("2) Medio (7 tetnativi) ");
            Console.Write("3) Difficile (5 tentativi) ");
            int difficolta = Convert.ToInt32(Console.ReadLine());
            if (difficolta == 1)
            {
                impiccatoSemplice("Semplice");
            }
            else if (difficolta == 2)
            {
                impiccatoMedio("Medio");
            }
            else if (difficolta == 3)
            {
               impiccatoDifficile("Difficile");
            }
            
        }
    }
}
