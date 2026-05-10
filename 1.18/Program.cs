using System;
using System.Collections.Generic;
using System.Threading;

namespace Bar
{
    internal class Program
    {
        enum TipoBevanda
        {
            Espresso,
            Cappuccino,
            The
        }

        static Queue<TipoBevanda> codaOrdini = new Queue<TipoBevanda>();

        static object blocco = new object();

        static void Main(string[] args)
        {
            Thread threadBarista = new Thread(LavoraBarista);

            Thread tCliente1 = new Thread(FaiOrdine);
            Thread tCliente2 = new Thread(FaiOrdine);
            Thread tCliente3 = new Thread(FaiOrdine);

            threadBarista.Start();

            tCliente1.Start();
            tCliente2.Start();
            tCliente3.Start();

            tCliente1.Join();
            tCliente2.Join();
            tCliente3.Join();

            threadBarista.Join();

            Console.WriteLine("Bar chiuso");
        }

        static void FaiOrdine()
        {
            Random random = new Random();

            for (int i = 0; i < 10; i++)
            {
                TipoBevanda scelta =
                    (TipoBevanda)random.Next(0, 3);

                lock (blocco)
                {
                    codaOrdini.Enqueue(scelta);

                    Monitor.Pulse(blocco);
                }

                Thread.Sleep(500);
            }
        }

        static void LavoraBarista()
        {
            while (true)
            {
                TipoBevanda ordine;

                lock (blocco)
                {
                    while (codaOrdini.Count == 0)
                    {
                        Monitor.Wait(blocco);
                    }

                    ordine = codaOrdini.Dequeue();
                }

                Console.WriteLine("Preparazione: " + ordine);

                Thread.Sleep(800);
            }
        }
    }
}