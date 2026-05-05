using System.Data;
using Spectre.Console;

namespace Assignment_4;

class Program
{
    static void Main()
    {
        string filePath = "archive/DigiDB_digimonlist.csv";

        //Loads the file
        using StreamReader reader = new(filePath);
        string line;
        // Reads the header and makes a list with each category
        string[] header = reader.ReadLine().Split(",");

        List<Dictionary<string, string>> digimon = [];
        Console.WriteLine(header);
        while ((line = reader.ReadLine()) != null)
        {
            //Creates a Digimon object using 12 categories as keys and read content as value
            string[] lineSplit = line.Split(",");
            digimon.Add(new Dictionary<string, string>
            {
                {header[0] , lineSplit[0]},
                {header[1], lineSplit[1]},
                {header[2], lineSplit[2]},
                {header[3], lineSplit[3]},
                {header[4], lineSplit[4]},
                {header[5], lineSplit[5]},
                {header[6], lineSplit[6]},
                {header[7], lineSplit[7]},
                {header[8], lineSplit[8]},
                {header[9], lineSplit[9]},
                {header[10], lineSplit[10]},
                {header[11], lineSplit[11]},
                {header[12], lineSplit[12]},
            });
        }


        // Initializes menu while loop booleans
        bool mainMenuActive = true;
        bool categoriesMenuActive = true;
        bool stagesMenuActive = true;

        // Main menu.
        while (mainMenuActive)
        {
            var mainMenuOption = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                    .Title("\n[blue]Select what you want to see:[/]")
                    .AddChoices("Digimon categories", "Digimon stages", "Exit"));

            switch (mainMenuOption)
            {
                case "Digimon categories":
                    categoriesMenuActive = true;
                    categoriesMenu();
                    break;
                case "Digimon stages":
                    stagesMenuActive = true;
                    stagesMenu();
                    break;
                case "Exit":
                    mainMenuActive = false;
                    break;
            }
        }

        // Categories menu
        void categoriesMenu()
        {
            while (categoriesMenuActive)
            {
                //Asks the user what category they want information on
                var selectCategory = AnsiConsole.Prompt(
                        new SelectionPrompt<string>()
                        .Title("\n[blue]Select option/category:[/]")
                        .AddChoices("Return", "Exit", $"{header[0]}", $"{header[1]}", $"{header[2]}", $"{header[3]}", $"{header[4]}", $"{header[5]}", $"{header[6]}", $"{header[7]}", $"{header[8]}", $"{header[9]}", $"{header[10]}", $"{header[11]}", $"{header[12]}"));

                // Lists all the
                string[] names = [.. digimon.Select(d => d[header[1]])];
                string[] results = null;
                switch (selectCategory)
                {
                    case "Return":
                        categoriesMenuActive = false;
                        break;
                    case "Exit":
                        categoriesMenuActive = false;
                        mainMenuActive = false;
                        break;

                    case var _ when selectCategory == header[0]:
                        results = [.. digimon.Select(d => d[header[0]])];
                        for (int i = 0; i < names.Length; i++)
                        {
                            AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                        }
                        break;
                    case var _ when selectCategory == header[1]:
                        results = [.. digimon.Select(d => d[header[1]])];
                        for (int i = 0; i < names.Length; i++)
                        {
                            AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                        }
                        break;
                    case var _ when selectCategory == header[2]:
                        results = [.. digimon.Select(d => d[header[2]])];
                        for (int i = 0; i < names.Length; i++)
                        {
                            AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                        }
                        break;
                    case var _ when selectCategory == header[3]:
                        results = [.. digimon.Select(d => d[header[3]])];
                        for (int i = 0; i < names.Length; i++)
                        {
                            AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                        }
                        break;
                    case var _ when selectCategory == header[4]:
                        results = [.. digimon.Select(d => d[header[4]])];
                        for (int i = 0; i < names.Length; i++)
                        {
                            AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                        }
                        break;
                    case var _ when selectCategory == header[5]:
                        results = [.. digimon.Select(d => d[header[5]])];
                        for (int i = 0; i < names.Length; i++)
                        {
                            AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                        }
                        break;
                    case var _ when selectCategory == header[6]:
                        results = [.. digimon.Select(d => d[header[6]])];
                        for (int i = 0; i < names.Length; i++)
                        {
                            AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                        }
                        break;
                    case var _ when selectCategory == header[7]:
                        results = [.. digimon.Select(d => d[header[7]])];
                        for (int i = 0; i < names.Length; i++)
                        {
                            AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                        }
                        break;
                    case var _ when selectCategory == header[8]:
                        results = [.. digimon.Select(d => d[header[8]])];
                        for (int i = 0; i < names.Length; i++)
                        {
                            AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                        }
                        break;
                    case var _ when selectCategory == header[9]:
                        results = [.. digimon.Select(d => d[header[9]])];
                        for (int i = 0; i < names.Length; i++)
                        {
                            AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                        }
                        break;
                    case var _ when selectCategory == header[10]:
                        results = [.. digimon.Select(d => d[header[10]])];
                        for (int i = 0; i < names.Length; i++)
                        {
                            AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                        }
                        break;
                    case var _ when selectCategory == header[11]:
                        results = [.. digimon.Select(d => d[header[11]])];
                        for (int i = 0; i < names.Length; i++)
                        {
                            AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                        }
                        break;
                    case var _ when selectCategory == header[12]:
                        results = [.. digimon.Select(d => d[header[12]])];
                        for (int i = 0; i < names.Length; i++)
                        {
                            AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                        }
                        break;
                }
            }
        }

        // Stages menu
        void stagesMenu()
        {
            while (stagesMenuActive)
            {   // Asks the user
                var mainStagesMenuOption = AnsiConsole.Prompt(
                    prompt: new SelectionPrompt<string>()
                    .Title(title: "\n[blue]Select stage:[/]")
                    .AddChoices("Return", "Exit", "Baby", "In-Training", "Rookie", "Champion", "Ultimate", "Mega", "Ultra", "Armor")
                );

                switch (mainStagesMenuOption)
                {
                    case "Return":
                        stagesMenuActive = false;
                        break;
                    case "Exit":
                        stagesMenuActive = false;
                        mainMenuActive = false;
                        break;

                    // Sets up two lists. One with the name of the digimons, and one with the results.
                    default:
                        string[] names = [.. digimon.Where(d => d[header[2]] == mainStagesMenuOption).Select(d => d[header[1]])];
                        string[] results = [.. digimon.Where(d => d[header[2]] == mainStagesMenuOption).Select(d => d[header[2]])];

                        for (int i = 0; i < results.Length; i++)
                        {
                            AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                        }
                        break;
                }
            }
        }
    }
}
