namespace ADT_Grafi_NodiMatrice;

class Grafo<V, N, L> where N : Nodo<V>, new() where L : Collegamento<N>, new() where V : IComparable
{
    private N[] nodi;
    private L[,] collegamenti;
    private int MAX_NODES = 100;
    public int Count {get; private set;}
    public Grafo()
    {
        nodi = new N[MAX_NODES];
        collegamenti = new L[MAX_NODES, MAX_NODES];
        Count = 0;

        for (int i = 0; i<MAX_NODES; i++)
        {
            for (int j = 0; j<MAX_NODES; j++)
            {
                collegamenti[i, j] = new L();
            }
        }
    }

    public void AggiungiNodo(V value)
    {
        int posiz = Count++;
        N nodo = new N();
        nodo.Value = value;
        nodi[posiz] = nodo;

        collegamenti[posiz, posiz].Weight = 1f;
    }

    public void ImpostaPesoCollegamento(V val1, V val2, float weight)
    {
        int ind1 = CercaNodo(val1);
        int ind2 = CercaNodo(val2);

        collegamenti[ind1, ind2].Weight = weight;
    }

    public float OttieniPesoCollegamento(V val1, V val2)
    {
        int ind1 = CercaNodo(val1);
        int ind2 = CercaNodo(val2);

        return collegamenti[ind1, ind2].Weight;
    }

    protected int CercaNodo(V v)
    {
        return Array.FindIndex(nodi, (n) => n.Value.CompareTo(v) == 0);
    }

    public override string ToString()
    {
        string msg = "[GRAFO]\n{";

        msg += "\n\tNODI:\n\t";

        for (int i = 0; i<Count; i++)
        {
            msg += nodi[i].ToString() + "   ";
        }
        msg += "\n\n\tCOLLEGAMENTI:";

        for (int i = 0; i<Count; i++)
        {
            msg += "\n\t";
            for (int j = 0; j<Count; j++)
            {
                msg += collegamenti[i, j].ToString() + "   ";
            }
        }
        msg += "\n}";
        return msg;
    }


}

class Nodo<V>
{
    public V Value {get; set;}

    public Nodo(V value)
    {
        Value = value;
    }

    public Nodo()
    {
        Value = default;
    }

    public override string ToString()
    {
        return $"[NODE: {Value}]";
    }
}

class Collegamento<N>
{
    public float Weight {get; set;}

    public Collegamento(float weight)
    {
        Weight = weight;
    }

    public Collegamento()
    {
        Weight = 0;
    }

    public override string ToString()
    {
        return $"[LINK: {Weight}]";
    }
}
public class Vector2Int
{
    public int X {get; private set;}
    public int Y {get; private set;}

    public Vector2Int (int x, int y)
    {
        X = x; Y = y;
    }
}