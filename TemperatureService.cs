namespace GIK299_L2_Labbgrupp39;

public class TemperatureService
{
    private readonly int[] _temperatures = new int[31];

    public TemperatureService()
    {
        // Genererar temperaturdata för maj för att simulera data
        // som annars hade kunnat hämtas från ett externt API.
        PopulateTemperatureData();
    }

    // Möjliggör testning med förutbestämda temperaturvärden.
    public TemperatureService(int[] temperatures)
    {
        if (temperatures.Length != _temperatures.Length)
            throw new ArgumentException("Exakt 31 temperaturer krävs.");

        Array.Copy(temperatures, _temperatures, temperatures.Length);
    }

    public int[] GetTemperatures()
    {
        // Returnerar en kopia för att skydda originalarrayen
        // från externa förändringar.
        return (int[])_temperatures.Clone();
    }

    public double CalculateAverageTemperature()
    {
        var sum = 0;

        foreach (var temperature in _temperatures)
        {
            sum += temperature;
        }

        // Konverterar summan till double för att undvika heltalsdivision.
        return (double)sum / _temperatures.Length;
    }

    public (int Temperature, List<int> Days) GetWarmestDays()
    {
        var max = int.MinValue;
        var days = new List<int>();

        // Nollställer listan när ett nytt extremvärde hittas.
        // Om flera dagar delar samma extremvärde sparas samtliga dagar.
        _temperatures.ForEachIndexed((index, temperature) =>
        {
            if (temperature > max)
            {
                max = temperature;
                days.Clear();
                days.Add(index + 1);
            }
            else if (temperature == max)
            {
                days.Add(index + 1);
            }
        });

        return (max, days);
    }

    public (int Temperature, List<int> Days) GetColdestDays()
    {
        var min = int.MaxValue;
        var days = new List<int>();

        // Nollställer listan när ett nytt extremvärde hittas.
        // Om flera dagar delar samma extremvärde sparas samtliga dagar.
        _temperatures.ForEachIndexed((index, temperature) =>
        {
            if (temperature < min)
            {
                min = temperature;
                days.Clear();
                days.Add(index + 1);
            }
            else if (temperature == min)
            {
                days.Add(index + 1);
            }
        });

        return (min, days);
    }

    public double CalculateMedianTemperature()
    {
        // Kopierar arrayen före sortering för att bevara
        // originalarrayens kronologiska ordning.
        var temperaturesClone = (int[])_temperatures.Clone();
        Array.Sort(temperaturesClone);

        var middle = temperaturesClone.Length / 2;

        // Använder den ternära operatorn för att skilja mellan
        // beräkningarna beroende på om antalet dagar är jämnt eller udda.
        return temperaturesClone.Length % 2 == 0
            ? (temperaturesClone[middle - 1] +
               (double)temperaturesClone[middle]) / 2
            : temperaturesClone[middle];
    }

    public (int Day, int Temperature)[] GetSortedTemperatures(
        bool ascending = true)
    {
        // Skapar en temporär array med tupler för att bevara
        // kopplingen mellan dag och temperatur vid sortering,
        // utan att förändra originalarrayens ordning.
        var temperatures =
            new (int Day, int Temperature)[_temperatures.Length];

        _temperatures.ForEachIndexed((index, temperature) =>
        {
            temperatures[index] = (index + 1, temperature);
        });

        Array.Sort(temperatures, (a, b) => ascending
            ? a.Temperature.CompareTo(b.Temperature)
            : b.Temperature.CompareTo(a.Temperature));

        return temperatures;
    }

    public List<(int Day, int Temperature)> GetTemperaturesAbove(
        int threshold)
    {
        var temperatures = new List<(int Day, int Temperature)>();

        _temperatures.ForEachIndexed((index, temperature) =>
        {
            if (temperature > threshold)
            {
                temperatures.Add((index + 1, temperature));
            }
        });

        return temperatures;
    }

    public (int Current, int? Previous, int? Next)
        GetTemperaturesForDay(int day)
    {
        if (day < 1 || day > _temperatures.Length)
            throw new ArgumentOutOfRangeException(nameof(day));

        var index = day - 1;

        // Nullable int används för att representera avsaknaden
        // av en föregående eller efterföljande dag i maj.
        int? previous = day > 1
            ? _temperatures[index - 1]
            : null;

        int? next = day < _temperatures.Length
            ? _temperatures[index + 1]
            : null;

        return (_temperatures[index], previous, next);
    }

    public (List<int> Temperatures, int Frequency)
        GetMostCommonTemperatures()
    {
        // Använder en Dictionary för att lagra varje unik
        // temperatur tillsammans med dess antal förekomster.
        var frequencies = new Dictionary<int, int>();

        foreach (var temperature in _temperatures)
        {
            frequencies.TryGetValue(temperature, out var count);
            frequencies[temperature] = count + 1;
        }

        var maxFrequency = 0;
        var modes = new List<int>();

        foreach (var (temperature, frequency) in frequencies)
        {
            if (frequency > maxFrequency)
            {
                maxFrequency = frequency;
                modes.Clear();
                modes.Add(temperature);
            }
            else if (frequency == maxFrequency)
            {
                modes.Add(temperature);
            }
        }

        return (modes, maxFrequency);
    }

    private void PopulateTemperatureData()
    {
        for (var i = 0; i < _temperatures.Length; i++)
        {
            _temperatures[i] = Random.Shared.Next(-10, 30);
        }
    }
}