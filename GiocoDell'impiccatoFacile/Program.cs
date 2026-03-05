namespace GiocoDell_impiccatoFacile
{
    internal class Program
    {
        static string impiccatoSemplice(string impiccatoSemplice)
        {
            
            string parolaSegreta = " ";
            string suggerimento = " ";
            char[] visualizzazione = new char[parolaSegreta.Length];

            int tentativi = 10;
            int monete = 20;
            bool vittoria = false;
            bool jolly = false;

            Console.WriteLine("scegli un tema : 1) oggetti 2) animali 3) città");
            string tema = Console.ReadLine();
            if (tema == "1")
            {
                Console.WriteLine("Hai scelto oggetti");
                string oggetti = "CASE";
                string suggerimentoOggetto = "ci vivi";
                parolaSegreta = oggetti;
                visualizzazione = new char[parolaSegreta.Length];

            }
            else if (tema == "2")
            {
                Console.WriteLine("Hai scelto animali");
                string animali = "LEONE";
                string suggerimentoAnimale = "è il re della savana";
                parolaSegreta = animali;
                visualizzazione = new char[parolaSegreta.Length];
            }
            else if (tema == "3")
            {
                Console.WriteLine("Hai scelto città");
                string città = "ROMA";
                string suggerimentoCittà = "è la capitale d'Italia";
                parolaSegreta = città;
                visualizzazione = new char[parolaSegreta.Length];
            }

            for (int i = 0; i < visualizzazione.Length; i++)
            {
                visualizzazione[i] = '_';
            }

            
            while (tentativi > 0 && vittoria == false)
            {
                Console.WriteLine("Tentativi rimasti:" + tentativi);
                Console.WriteLine("Parola: " + string.Join(" ", visualizzazione));
                Console.WriteLine("Monete: " + monete);
                Console.WriteLine("Vuoi un suggerimento? (s/n) ");
                string risposta = Console.ReadLine();

                if (risposta == "s" && monete >= 5)
                {
                    Console.WriteLine("Suggerimento: " + suggerimento);
                    monete -= 5;
                }
                else if (risposta == "s" && monete < 5)
                {
                    Console.WriteLine("Non hai abbastanza monete per un suggerimento!");
                }
                Console.WriteLine("Vuoi usare un jolly? (s/n) ");
                string rispostaJolly = Console.ReadLine();
                if (rispostaJolly == "s" && jolly == false)
                {

                    jolly = true;

                    
                    Random rnd = new Random();
                    

                    int indice = 0;
                    while (visualizzazione[indice] != '_')
                    {
                        indice = rnd.Next(0, parolaSegreta.Length);
                    } 

                    char letteraRivelata = parolaSegreta[indice];
                    Console.WriteLine("JOLLY USATO! La lettera rivelata è:" + letteraRivelata);

                    
                    for (int j = 0; j < parolaSegreta.Length; j++)
                    {
                        if (parolaSegreta[j] == letteraRivelata)
                        {
                            visualizzazione[j] = letteraRivelata;
                        }
                            
                    }


                }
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
                
                if (statoAttuale.Contains("_") != true)
                {
                    vittoria = true;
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
            string parolaSegreta = " ";
            string suggerimento = " ";
            char[] visualizzazione = new char[parolaSegreta.Length];
            int monete = 20;
            int tentativi = 10;
            bool vittoria = false;
            bool jolly = false;

            Console.WriteLine("scegli un tema : 1) film 2) animali 3) città");
            string tema = Console.ReadLine();
            if (tema == "1")
            {
                Console.WriteLine("Hai scelto film");
                string film = "MATRIX";
                string suggerimentofilm = "pillola rossa o pillola blu?";
                suggerimento = suggerimentofilm;
                parolaSegreta = film;
                visualizzazione = new char[parolaSegreta.Length];

            }
            else if (tema == "2")
            {
                Console.WriteLine("Hai scelto animali");
                string animali = "ELEFANTE";
                string suggerimentoAnimale = "è molto grande";
                suggerimento = suggerimentoAnimale;
                parolaSegreta = animali;
                visualizzazione = new char[parolaSegreta.Length];
            }
            else if (tema == "3")
            {
                Console.WriteLine("Hai scelto città");
                string città = "FIRENZE";
                string suggerimentoCittà = "è la città più bella d'Italia";
                suggerimento = suggerimentoCittà;
                parolaSegreta = città;
                visualizzazione = new char[parolaSegreta.Length];
            }

            for (int i = 0; i < visualizzazione.Length; i++)
            {
                visualizzazione[i] = '_';
            }


            while (tentativi > 0 && vittoria == false)
            {
                Console.WriteLine("Tentativi rimasti:" + tentativi);
                Console.WriteLine("Parola: " + string.Join(" ", visualizzazione));
                Console.WriteLine("Monete: " + monete);
                Console.WriteLine("Vuoi un suggerimento? (s/n) ");
                string risposta = Console.ReadLine();
                if (risposta == "s" && monete >= 5)
                {
                    Console.WriteLine("Suggerimento: " + suggerimento);
                    monete -= 5;
                }
                else if (risposta == "s" && monete < 5)
                {
                    Console.WriteLine("Non hai abbastanza monete per un suggerimento!");
                }
                Console.WriteLine("Vuoi usare un jolly? (s/n) ");
                string rispostaJolly = Console.ReadLine();
                if (rispostaJolly == "s" && jolly == false)
                {

                    jolly = true;


                    Random rnd = new Random();


                    int indice = 0;
                    while (visualizzazione[indice] != '_')
                    {
                        indice = rnd.Next(0, parolaSegreta.Length);
                    }

                    char letteraRivelata = parolaSegreta[indice];
                    Console.WriteLine("JOLLY USATO! La lettera rivelata è:" + letteraRivelata);


                    for (int j = 0; j < parolaSegreta.Length; j++)
                    {
                        if (parolaSegreta[j] == letteraRivelata)
                        {
                            visualizzazione[j] = letteraRivelata;
                        }

                    }


                }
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
                if (statoAttuale.Contains("_") != true)
                {
                    vittoria = true;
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
            string parolaSegreta = " ";
            string suggerimento = " ";
            char[] visualizzazione = new char[parolaSegreta.Length];
            int monete = 20;
            int tentativi = 10;
            bool vittoria = false;
            bool jolly = false;

            Console.WriteLine("scegli un tema : 1) film 2) animali 3) città");
            string tema = Console.ReadLine();
            if (tema == "1")
            {
                Console.WriteLine("Hai scelto film");
                string film = "SHREK";
                string suggerimentofilm = "c'è un mulo che parla";
                suggerimento = suggerimentofilm;
                parolaSegreta = film;
                visualizzazione = new char[parolaSegreta.Length];

            }
            else if (tema == "2")
            {
                Console.WriteLine("Hai scelto animali");
                string animali = "TIGRE";
                string suggerimentoAnimale = "si mimetizza molto bene";
                suggerimento = suggerimentoAnimale;
                parolaSegreta = animali;
                visualizzazione = new char[parolaSegreta.Length];
            }
            else if (tema == "3")
            {
                Console.WriteLine("Hai scelto città");
                string città = "VENEZIA";
                string suggerimentoCittà = "è una città tutta allagata";
                suggerimento = suggerimentoCittà;
                parolaSegreta = città;
                visualizzazione = new char[parolaSegreta.Length];
            }

            for (int i = 0; i < visualizzazione.Length; i++)
            {
                visualizzazione[i] = '_';
            }


            while (tentativi > 0 && vittoria == false)
            {
                Console.WriteLine("Tentativi rimasti:" + tentativi);
                Console.WriteLine("Parola: " + string.Join(" ", visualizzazione));
                Console.WriteLine("Monete: " + monete);
                Console.WriteLine("Vuoi un suggerimento? (s/n) ");
                string risposta = Console.ReadLine();
                if (risposta == "s" && monete >= 5)
                {
                    Console.WriteLine("Suggerimento: " + suggerimento);
                    monete -= 5;
                }
                else if (risposta == "s" && monete < 5)
                {
                    Console.WriteLine("Non hai abbastanza monete per un suggerimento!");
                }
                Console.WriteLine("Vuoi usare un jolly? (s/n) ");
                string rispostaJolly = Console.ReadLine();
                if (rispostaJolly == "s" && jolly == false)
                {

                    jolly = true;


                    Random rnd = new Random();


                    int indice = 0;
                    while (visualizzazione[indice] != '_')
                    {
                        indice = rnd.Next(0, parolaSegreta.Length);
                    }

                    char letteraRivelata = parolaSegreta[indice];
                    Console.WriteLine("JOLLY USATO! La lettera rivelata è:" + letteraRivelata);


                    for (int j = 0; j < parolaSegreta.Length; j++)
                    {
                        if (parolaSegreta[j] == letteraRivelata)
                        {
                            visualizzazione[j] = letteraRivelata;
                        }

                    }


                }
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
                if (statoAttuale.Contains("_") != true)
                {
                    vittoria = true;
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
