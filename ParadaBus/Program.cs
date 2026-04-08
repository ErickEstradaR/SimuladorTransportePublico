using ParadaBus;

class MotorSimulacion
{
    static void Main()
    {
        Console.WriteLine("=== SIMULADOR DE TRANSPORTE PÚBLICO ===");
        
        Console.Write("Ingrese la capacidad del autobús ");
        int capacidad = int.Parse(Console.ReadLine() ?? "40");

        Console.Write("Ingrese la tarifa del pasaje (Ej. 250 o 450): ");
        double tarifa = double.Parse(Console.ReadLine() ?? "25.5");

        Console.Write("Ingrese el costo de combustible por viaje (2300 pesos): ");
        double costoViaje = double.Parse(Console.ReadLine() ?? "150");

        Console.Write("Velocidad de simulación en milisegundos (Ej. 1000 para rápido, 3000 normal): ");
        int velocidadMs = int.Parse(Console.ReadLine() ?? "2000");

        Random rng = new Random();
        Autobus miBus = new Autobus(capacidad, costoViaje, tarifa);
        Parada paradaA = new Parada("San Francisco", rng);
        Parada paradaB = new Parada("Santiago", rng);
        SistemaReportes reportes = new SistemaReportes();

        int horas = 6;
        int minutos = 0;
        bool vaHaciaParadaB = true;

        Console.Clear();
        Console.WriteLine("Iniciando jornada a las 06:00 de la mañana");
        Thread.Sleep(1500);

        while (horas < 22 && !Console.KeyAvailable)
        {
            Console.Clear();
            Parada paradaActual = vaHaciaParadaB ? paradaA : paradaB;
            Parada proximaParada = vaHaciaParadaB ? paradaB : paradaA;
            
            bool esHoraPico = (horas >= 7 && horas <= 8) || (horas >= 17 && horas <= 18);

            Console.WriteLine($"=== RELOJ: {horas:D2}:{minutos:D2} | ESTACIÓN {paradaActual.Nombre.ToUpper()} ===");
            if (esHoraPico) Console.WriteLine(">> ALERTA: HORA PICO <<");

             var (llegaron, sinDinero) = paradaActual.GenerarLlegadas(esHoraPico);
            reportes.RegistrarLlegadas(llegaron, sinDinero);

            int seFueron = paradaActual.ActualizarPaciencia();
            reportes.RegistrarFrustracion(seFueron);

            int bajaron = miBus.BajarTodosLosPasajeros();
            
            int espacioLibre = miBus.AsientosDisponibles;
            var afortunados = paradaActual.EntregarPasajeros(espacioLibre);
            miBus.SubirPasajeros(afortunados);
            
            reportes.RegistrarViaje(afortunados.Count, miBus.OcupacionActual);
            Console.WriteLine($"\nFlujo en la parada:");
            Console.WriteLine($"+ Llegaron: {llegaron}");
            Console.WriteLine($"- Sin pasaje: {sinDinero}");
            Console.WriteLine($"- Se cansaron de esperar: {seFueron}");
            Console.WriteLine($"= Fila actual esperando: {paradaActual.CantidadEnFila}");

            Console.WriteLine($"\nMovimiento del Bus:");
            Console.WriteLine($"- Se bajaron: {bajaron}");
            Console.WriteLine($"+ Subieron: {afortunados.Count}");
            Console.WriteLine($"= Ocupación: [{miBus.OcupacionActual}/{miBus.CapacidadMaxima}]");
            
            Console.WriteLine($"\nBalance en tiempo real: ${miBus.DineroRecaudado:F2}");
            Console.WriteLine($"Viajando hacia -> {proximaParada.Nombre}...");

            miBus.RegistrarGastoDeViaje();
            vaHaciaParadaB = !vaHaciaParadaB; 
            
            minutos += 30; 
            if (minutos >= 60)
            {
                horas++;
                minutos = 0;
            }

            Thread.Sleep(velocidadMs);
        }

        reportes.ImprimirInformeFinal(miBus);
    }
}