using GIK299_L2_Labbgrupp39;

var temperatureService = new TemperatureService();

while (true)
{
    PrintMenu();

    var choice = ReadInteger("Ange ditt val: ", 0, 9);

    Console.WriteLine();

    switch (choice)
    {
        case 1:
            PrintTemperatures();
            break;
        case 2:
            PrintAverageTemperature();
            break;
        case 3:
            PrintWarmestDays();
            break;
        case 4:
            PrintColdestDays();
            break;
        case 5:
            PrintMedianTemperature();
            break;
        case 6:
            PrintSortedTemperatures();
            break;
        case 7:
            PrintTemperaturesAbove();
            break;
        case 8:
            PrintTemperaturesForDay();
            break;
        case 9:
            PrintMostCommonTemperature();
            break;
        case 0:
            Console.WriteLine("Programmet avslutas.");
            return;
    }

    Console.WriteLine("\nTryck på valfri tangent för att fortsätta.");
    Console.ReadKey(true);
    Console.Clear();
}

void PrintMenu()
{
    Console.WriteLine("""
                      Temperaturanalys för maj:

                      1. Visa samtliga temperaturer
                      2. Visa medeltemperaturen
                      3. Visa högsta temperaturen
                      4. Visa lägsta temperaturen
                      5. Visa mediantemperaturen
                      6. Sortera temperaturerna
                      7. Filtrera temperaturerna
                      8. Visa temperatur för en specifik dag
                      9. Visa vanligast förekommande temperatur
                      0. Avsluta

                      """);
}

void PrintTemperatures()
{
    temperatureService.GetTemperatures()
        .ForEachIndexed((index, temperature) => Console.WriteLine($"Dag {index + 1}: {temperature}°C"));
}

void PrintAverageTemperature()
{
    var average = temperatureService.CalculateAverageTemperature();

    Console.WriteLine($"Medeltemperaturen för maj: {average:F2}°C");
}

void PrintWarmestDays()
{
    var (temperature, days) = temperatureService.GetWarmestDays();

    Console.WriteLine(
        $"Den högsta temperaturen var {temperature}°C på {(days.Count == 1 ? "dag" : "dagarna")} {string.Join(", ", days)}.");
}

void PrintColdestDays()
{
    var (temperature, days) = temperatureService.GetColdestDays();

    Console.WriteLine(
        $"Den lägsta temperaturen var {temperature}°C på {(days.Count == 1 ? "dag" : "dagarna")} {string.Join(", ", days)}.");
}

void PrintMedianTemperature()
{
    var median = temperatureService.CalculateMedianTemperature();

    Console.WriteLine($"Mediantemperaturen är {median}°C.");
}

void PrintSortedTemperatures()
{
    Console.WriteLine("""
                      1. Stigande ordning
                      2. Fallande ordning
                      """);

    var choice = ReadInteger("Ange sorteringsordning: ", 1, 2);

    var temperatures = temperatureService.GetSortedTemperatures(choice == 1);

    foreach (var (day, temperature) in temperatures)
    {
        Console.WriteLine($"Dag {day}: {temperature}°C");
    }
}

void PrintTemperaturesAbove()
{
    var threshold = ReadInteger("Ange ett tröskelvärde: ");

    var temperatures = temperatureService.GetTemperaturesAbove(threshold);

    if (temperatures.Count == 0)
    {
        Console.WriteLine("Inga dagar överstiger det angivna tröskelvärdet.");
        return;
    }

    Console.WriteLine($"Dagar med temperatur över {threshold}°C:");

    foreach (var (day, temperature) in temperatures)
    {
        Console.WriteLine($"Dag {day}: {temperature}°C");
    }
}

void PrintTemperaturesForDay()
{
    var day = ReadInteger("Ange en dag i maj (1-31): ", 1, 31);

    var (current, previous, next) = temperatureService.GetTemperaturesForDay(day);

    Console.WriteLine($"""
                       Den {day} maj: {current}°C
                       {(previous.HasValue
                           ? $"Den {day - 1} maj: {previous.Value}°C"
                           : "Det finns ingen föregående dag i maj.")}
                       {(next.HasValue
                           ? $"Den {day + 1} maj: {next.Value}°C"
                           : "Det finns ingen efterföljande dag i maj.")}
                       """);
}

void PrintMostCommonTemperature()
{
    var (temperatures, frequency) = temperatureService.GetMostCommonTemperatures();

    if (frequency == 1)
    {
        Console.WriteLine("Ingen temperatur förekommer mer än en gång.");
        return;
    }

    Console.WriteLine(temperatures.Count == 1
        ? $"Den vanligaste temperaturen är {temperatures[0]}°C ({frequency} gånger)."
        : $"De vanligaste temperaturerna är {string.Join(", ", temperatures)}°C ({frequency} gånger vardera).");
}

// Återanvändbar funktion för validering av integer input med möjlighet att ange ett tillåtet intervall.
int ReadInteger(
    string prompt,
    int min = int.MinValue,
    int max = int.MaxValue)
{
    while (true)
    {
        Console.Write(prompt);

        if (int.TryParse(Console.ReadLine(), out var value) && value >= min && value <= max) return value;

        Console.WriteLine("Ogiltig inmatning. Försök igen.");
    }
}