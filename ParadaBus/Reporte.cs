namespace ParadaBus;

using System;

public class SistemaReportes
{
    private int totalLlegadas = 0;
    private int totalRechazadosPorDinero = 0;
    private int totalSeRindieron = 0;
    private int totalTransportados = 0;
    
    private int totalViajesRealizados = 0;
    private int sumaOcupacionAutobus = 0; 


    public void RegistrarLlegadas(int llegaron, int sinDinero)
    {
        totalLlegadas += llegaron;
        totalRechazadosPorDinero += sinDinero;
    }

    public void RegistrarFrustracion(int seFueron)
    {
        totalSeRindieron += seFueron;
    }

    public void RegistrarViaje(int pasajerosQueSubieron, int ocupacionDelBus)
    {
        totalTransportados += pasajerosQueSubieron;
        totalViajesRealizados++;
        sumaOcupacionAutobus += ocupacionDelBus;
    }


    public void ImprimirInformeFinal(Autobus bus)
    {
        Console.Clear();
        Console.WriteLine("==================================================");
        Console.WriteLine("       📊 INFORME FINAL DE LA SIMULACIÓN 📊       ");
        Console.WriteLine("==================================================\n");

        double porcentajeSinDinero = totalLlegadas > 0 ? ((double)totalRechazadosPorDinero / totalLlegadas) * 100 : 0;
        double porcentajeFrustracion = totalLlegadas > 0 ? ((double)totalSeRindieron / totalLlegadas) * 100 : 0;
        double ocupacionPromedio = totalViajesRealizados > 0 ? (double)sumaOcupacionAutobus / totalViajesRealizados : 0;
        double porcentajeOcupacion = (ocupacionPromedio / bus.CapacidadMaxima) * 100;

        Console.WriteLine("--- 🧍 DINÁMICA DE PASAJEROS ---");
        Console.WriteLine($"- Total de personas que intentaron viajar: {totalLlegadas}");
        Console.WriteLine($"- Pasajeros transportados con éxito:       {totalTransportados}");
        Console.WriteLine($"- Se fueron por impaciencia (Fila):        {totalSeRindieron} ({porcentajeFrustracion:F1}% del total)");
        Console.WriteLine($"- Rechazados por falta de dinero:          {totalRechazadosPorDinero} ({porcentajeSinDinero:F1}% del total)\n");

        Console.WriteLine("--- 🚌 RENDIMIENTO DE LA FLOTA ---");
        Console.WriteLine($"- Total de viajes realizados: {totalViajesRealizados}");
        Console.WriteLine($"- Ocupación promedio del bus: {ocupacionPromedio:F1} pasajeros / viaje");
        Console.WriteLine($"- Utilización de capacidad:   {porcentajeOcupacion:F1}%\n");

        Console.WriteLine("--- 💰 BALANCE FINANCIERO ---");
        Console.WriteLine($"- Balance final en caja: ${(bus.DineroRecaudado):F2}");
        
        if (bus.DineroRecaudado > 0)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(">> RESULTADO: RUTA RENTABLE <<");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(">> RESULTADO: RUTA CON PÉRDIDAS <<");
        }
        Console.ResetColor();
        
        Console.WriteLine("\n==================================================");
    }
}