bool active = false;

do
{
    Console.Clear();
    Console.WriteLine("What distance do you want to calculate (m)?");
    double distance = 0.0;
    try
    {
        distance = Math.Abs(double.Parse(Console.ReadLine()));
    }
    catch
    {
        Console.WriteLine("That is not a valid distance!");
        bool invalid = true;
        do
        {
            try
            {
                Console.WriteLine("What distance do you want to calculate (m)?");
                distance = Math.Abs(double.Parse(Console.ReadLine()));
                invalid = false;
            }
            catch
            {
                Console.WriteLine("That is not a valid distance!");
            }
        } while (invalid);
    }
    Console.WriteLine("What metric do you want to convert to? (doughnuts / pizzas / burgers)");

    string metric = Console.ReadLine().ToLower();

    double distanceCM = distance * 100;

    double newLength = -1.0;

    if (metric == "doughnuts" || metric == "doughnut" || metric == "donut" || metric == "donuts")
    {
        newLength = distanceCM / 9.5;
    }
    else if (metric == "pizzas" || metric == "pizza")
    {
        newLength = distanceCM / 29.21;
    }
    else if (metric == "burgers" || metric == "burger")
    {
        newLength = distanceCM / 8.0;
    }

    if (newLength == -1)
    {
        Console.WriteLine($"Your input was invalid please input 'doughnuts', 'pizzas' or 'burgers' not '{metric}'");
    }
    else
    {
        Console.WriteLine($"Length in {metric} is {Math.Round(newLength,2)}");
    }

    Thread.Sleep(100);

    Console.WriteLine("Press any enter to redo (or type 'q' to quit)...");
    string entered = Console.ReadLine().ToLower();

    if (entered != "q")
    {
        active = true;
    }
    

} while (active == true);
