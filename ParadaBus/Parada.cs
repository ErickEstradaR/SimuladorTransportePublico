namespace ParadaBus;

public class Parada
{
    public string Nombre { get; private set; }
    private List<Pasajero> filaDeEspera;
    private Random rng;

    public Parada(string nombre, Random randomInstance)
    {
        Nombre = nombre;
        filaDeEspera = new List<Pasajero>();
        rng = randomInstance;
    }

    public int CantidadEnFila => filaDeEspera.Count;
    public (int llegaron, int sinDinero) GenerarLlegadas(bool esHoraPico)
    {
        int llegaron = esHoraPico ? rng.Next(25, 61) : rng.Next(2, 16);
        int rechazadosPorDinero = 0;

        for (int i = 0; i < llegaron; i++)
        {
            Pasajero nuevoPasajero = new Pasajero(rng);
            
            if (!nuevoPasajero.TieneDinero)
            {
                rechazadosPorDinero++;
                continue; 
            }
            
            filaDeEspera.Add(nuevoPasajero);
        }
        
        return (llegaron, rechazadosPorDinero);
    }

    public int ActualizarPaciencia()
    {
        int seFueron = 0;

        for (int i = filaDeEspera.Count - 1; i >= 0; i--)
        {
            filaDeEspera[i].EsperarUnTurno();
            if (filaDeEspera[i].DecideRendirse(rng))
            {
                filaDeEspera.RemoveAt(i);
                seFueron++;
            }
        }

        return seFueron;
    }

    public List<Pasajero> EntregarPasajeros(int asientosLibres)
    {
        List<Pasajero> losQueSuben = new List<Pasajero>();

        while (asientosLibres > 0 && filaDeEspera.Count > 0)
        {
            losQueSuben.Add(filaDeEspera[0]);
            filaDeEspera.RemoveAt(0); 
            asientosLibres--;
        }

        return losQueSuben;
    }
}