using System.Data;
using Spectre.Console;

namespace Assignment_4;

class Program
{
    static void Main()
    {
        string filePath = "archive/DigiDB_digimonlist.csv";

        using StreamReader reader = new(filePath);
        string line;
        string[] header = reader.ReadLine().Split(",");
        //int counter = 0;

        List<Dictionary<string, string>> digimon = [];
        Console.WriteLine(header);
        while ((line = reader.ReadLine()) != null)
        {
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
            //Console.WriteLine(digimon[counter][header[9]]);
            //counter++;
        }

        var selectCategory = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                .Title("\n[blue]Select category:[/]")
                .AddChoices($"{header[0]}", $"{header[1]}", $"{header[2]}", $"{header[3]}", $"{header[4]}", $"{header[5]}", $"{header[6]}", $"{header[7]}", $"{header[8]}", $"{header[9]}", $"{header[10]}", $"{header[11]}", $"{header[12]}"));


        string[] names = null;
        string[] results = null;
        switch (selectCategory)
        {
            case var _ when selectCategory == header[0]:
                names = [.. digimon.Select(d => d[header[1]])];
                results = [.. digimon.Select(d => d[header[0]])];
                for (int i = 0; i < names.Length; i++)
                {
                    AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                }
                break;
            case var _ when selectCategory == header[1]:
                names = [.. digimon.Select(d => d[header[1]])];
                results = [.. digimon.Select(d => d[header[1]])];
                for (int i = 0; i < names.Length; i++)
                {
                    AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                }
                break;
            case var _ when selectCategory == header[2]:
                names = [.. digimon.Select(d => d[header[1]])];
                results = [.. digimon.Select(d => d[header[2]])];
                for (int i = 0; i < names.Length; i++)
                {
                    AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                }
                break;
            case var _ when selectCategory == header[3]:
                names = [.. digimon.Select(d => d[header[1]])];
                results = [.. digimon.Select(d => d[header[3]])];
                for (int i = 0; i < names.Length; i++)
                {
                    AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                }
                break;
            case var _ when selectCategory == header[4]:
                names = [.. digimon.Select(d => d[header[1]])];
                results = [.. digimon.Select(d => d[header[4]])];
                for (int i = 0; i < names.Length; i++)
                {
                    AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                }
                break;
            case var _ when selectCategory == header[5]:
                names = [.. digimon.Select(d => d[header[1]])];
                results = [.. digimon.Select(d => d[header[5]])];
                for (int i = 0; i < names.Length; i++)
                {
                    AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                }
                break;
            case var _ when selectCategory == header[6]:
                names = [.. digimon.Select(d => d[header[1]])];
                results = [.. digimon.Select(d => d[header[6]])];
                for (int i = 0; i < names.Length; i++)
                {
                    AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                }
                break;
            case var _ when selectCategory == header[7]:
                names = [.. digimon.Select(d => d[header[1]])];
                results = [.. digimon.Select(d => d[header[7]])];
                for (int i = 0; i < names.Length; i++)
                {
                    AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                }
                break;
            case var _ when selectCategory == header[8]:
                names = [.. digimon.Select(d => d[header[1]])];
                results = [.. digimon.Select(d => d[header[8]])];
                for (int i = 0; i < names.Length; i++)
                {
                    AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                }
                break;
            case var _ when selectCategory == header[9]:
                names = [.. digimon.Select(d => d[header[1]])];
                results = [.. digimon.Select(d => d[header[9]])];
                for (int i = 0; i < names.Length; i++)
                {
                    AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                }
                break;
            case var _ when selectCategory == header[10]:
                names = [.. digimon.Select(d => d[header[1]])];
                results = [.. digimon.Select(d => d[header[10]])];
                for (int i = 0; i < names.Length; i++)
                {
                    AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                }
                break;
            case var _ when selectCategory == header[11]:
                names = [.. digimon.Select(d => d[header[1]])];
                results = [.. digimon.Select(d => d[header[11]])];
                for (int i = 0; i < names.Length; i++)
                {
                    AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                }
                break;
            case var _ when selectCategory == header[12]:
                names = [.. digimon.Select(d => d[header[1]])];
                results = [.. digimon.Select(d => d[header[12]])];
                for (int i = 0; i < names.Length; i++)
                {
                    AnsiConsole.MarkupLine($"[yellow]{names[i]}:[/] {results[i]}");
                }
                break;
        }
    }
}
