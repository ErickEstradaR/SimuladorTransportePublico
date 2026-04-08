namespace ParadaBus;

public class Pasajero
{
    public bool TieneDinero { get; private set; }
    public int TurnosEsperando { get; private set; } = 0;
    
    private double impacienciaBase; 

    public Pasajero(Random rng)
    {
        TieneDinero = rng.NextDouble() > 0.10; 

        impacienciaBase = rng.NextDouble() * 0.15 + 0.05; 
    }

    public void EsperarUnTurno()
    {
        TurnosEsperando++;
    }

    public bool DecideRendirse(Random rng)
    {
        double probabilidadActualDeIrse = impacienciaBase + (TurnosEsperando * 0.05);
        
        return rng.NextDouble() < probabilidadActualDeIrse;
    }
}