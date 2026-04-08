namespace ParadaBus;

using System.Collections.Generic;

public class Autobus
{
    public int CapacidadMaxima { get; private set; }
    
    public double DineroRecaudado { get; private set; } 
    
    private List<Pasajero> pasajerosABordo;
    private double costoPorViaje;
    private double tarifaPasaje;

    public Autobus(int capacidad, double costoViaje, double tarifa)
    {
        CapacidadMaxima = capacidad;
        costoPorViaje = costoViaje;
        tarifaPasaje = tarifa;
        pasajerosABordo = new List<Pasajero>();
        DineroRecaudado = 0;
    }

    public int AsientosDisponibles => CapacidadMaxima - pasajerosABordo.Count;
    public int OcupacionActual => pasajerosABordo.Count;

    public int BajarTodosLosPasajeros()
    {
        int cantidadQueBaja = pasajerosABordo.Count;
        pasajerosABordo.Clear(); 
        return cantidadQueBaja;
    }
    
    public void SubirPasajeros(List<Pasajero> nuevosPasajeros)
    {
        foreach (var pasajero in nuevosPasajeros)
        {
            pasajerosABordo.Add(pasajero);
            DineroRecaudado += tarifaPasaje;
        }
    }
    
    public void RegistrarGastoDeViaje()
    {
        DineroRecaudado -= costoPorViaje;
    }
}