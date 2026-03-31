namespace ADT_Grafi_NodiMatrice;

class Program
{
    static void Main(string[] args)
    {
        Grafo<string, Nodo<string>, Collegamento<Nodo<string>>> grafo = new();

        grafo.AggiungiNodo("vicenza");
        grafo.AggiungiNodo("perugia");
        grafo.ImpostaPesoCollegamento("vicenza", "perugia", 1f);

        Console.WriteLine(grafo.OttieniPesoCollegamento("perugia", "vicenza"));

        Console.WriteLine(grafo.ToString());
    }
}
