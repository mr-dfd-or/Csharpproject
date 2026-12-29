using System;
using System.IO;

class Clothing
{
    public int Id;
    public string Type;
    public string SubType;
    public string Color;
    public string Description;
    public Clothing Next;

    public Clothing(int id, string type, string subType,
        string color, string description)
    {
        Id = id;
        Type = type;
        SubType = subType;
        Color = color;
        Description = description;
        Next = null;
    }
}

class Outfit
{
    public int Id;
    public string Name;
    public string Clothes;
    public Outfit Next;

    public Outfit(int id, string name, string clothes)
    {
        Id = id;
        Name = name;
        Clothes = clothes;
        Next = null;
    }
}

class History
{
    public string Date;
    public int OutfitId;
    public string OutfitName;
    public History Next;

    public History(string date, int outfitId, string outfitName)
    {
        Date = date;
        OutfitId = outfitId;
        OutfitName = outfitName;
        Next = null;
    }
}

class Program
{
    static Clothing firstClothing = null;
    static Outfit firstOutfit = null;
    static History firstHistory = null;

    static int clothingId = 1;
    static int outfitId = 1;

    static string clothingFile = "clothing.txt";
    static string outfitFile = "outfits.txt";
    static string historyFile = "history.txt";

    static void Main()
    {
        LoadClothing();
        LoadOutfits();
        LoadHistory();

        int choice;

        do
        {
            Console.WriteLine("\n===== WARDROBE MANAGEMENT SYSTEM V2 =====");
            Console.WriteLine("1. Add Clothing");
            Console.WriteLine("2. View Clothing");
            Console.WriteLine("3. Search Clothing");
            Console.WriteLine("4. Update Clothing");
            Console.WriteLine("5. Remove Clothing");
            Console.WriteLine("6. Create Outfit");
            Console.WriteLine("7. View Outfits");
            Console.WriteLine("8. Record Today's Outfit");
            Console.WriteLine("9. Change Today's Outfit");
            Console.WriteLine("10. View Outfit History");
            Console.WriteLine("0. Exit");
            Console.Write("Choose: ");

            choice = ReadNumber();

            switch (choice)
            {
                case 1: AddClothing(); break;
                case 2: ViewClothing(); break;
                case 3: SearchClothing(); break;
                case 4: UpdateClothing(); break;
                case 5: RemoveClothing(); break;
                case 6: CreateOutfit(); break;
                case 7: ViewOutfits(); break;
                case 8: RecordToday(); break;
                case 9: ChangeToday(); break;
                case 10: ViewHistory(); break;
                case 0:
                    SaveAll();
                    Console.WriteLine("Data saved. Goodbye!");
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

        } while (choice != 0);
    }

    static int ReadNumber()
    {
        int number;

        while (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.Write("Enter a valid number: ");
        }

        return number;
    }

    static string ReadRequired(string message)
    {
        string value;

        do
        {
            Console.Write(message);
            value = Console.ReadLine();

            if (value == null)
                value = "";

            value = value.Trim();

            if (value == "")
                Console.WriteLine("This field is required.");

        } while (value == "");

        return value;
    }

    static string ChooseType()
    {
        Console.WriteLine("\n1. Shirt");
        Console.WriteLine("2. T-Shirt");
        Console.WriteLine("3. Pants");
        Console.WriteLine("4. Jeans");
        Console.WriteLine("5. Suit");
        Console.WriteLine("6. Jacket");
        Console.WriteLine("7. Shoes");
        Console.WriteLine("8. Sweater");
        Console.WriteLine("9. Other");

        int choice;

        do
        {
            Console.Write("Choose type: ");
            choice = ReadNumber();

        } while (choice < 1 || choice > 9);

        switch (choice)
        {
            case 1: return "Shirt";
            case 2: return "T-Shirt";
            case 3: return "Pants";
            case 4: return "Jeans";
            case 5: return "Suit";
            case 6: return "Jacket";
            case 7: return "Shoes";
            case 8: return "Sweater";
            default: return ReadRequired("Enter type: ");
        }
    }

    static Clothing FindClothing(int id)
    {
        Clothing current = firstClothing;

        while (current != null)
        {
            if (current.Id == id)
                return current;

            current = current.Next;
        }

        return null;
    }

    static Outfit FindOutfit(int id)
    {
        Outfit current = firstOutfit;

        while (current != null)
        {
            if (current.Id == id)
                return current;

            current = current.Next;
        }

        return null;
    }

    static void AddClothing()
    {
        string type = ChooseType();
        string subType = ReadRequired("Enter subtype: ");
        string color = ReadRequired("Enter color: ");
        string description = ReadRequired("Enter description: ");

        Clothing item = new Clothing(
            clothingId++, type, subType, color, description);

        if (firstClothing == null)
            firstClothing = item;
        else
        {
            Clothing current = firstClothing;

            while (current.Next != null)
                current = current.Next;

            current.Next = item;
        }

        SaveClothing();
        Console.WriteLine("Clothing added and saved.");
    }

    static void ViewClothing()
    {
        Clothing current = firstClothing;

        if (current == null)
        {
            Console.WriteLine("Wardrobe is empty.");
            return;
        }

        while (current != null)
        {
            ShowClothing(current);
            current = current.Next;
        }
    }

    static void ShowClothing(Clothing item)
    {
        Console.WriteLine("\nID: " + item.Id);
        Console.WriteLine("Type: " + item.Type);
        Console.WriteLine("Subtype: " + item.SubType);
        Console.WriteLine("Color: " + item.Color);
        Console.WriteLine("Description: " + item.Description);
    }

    static void SearchClothing()
    {
        string keyword = ReadRequired("Enter type or color: ");
        Clothing current = firstClothing;
        bool found = false;

        while (current != null)
        {
            if (current.Type.IndexOf(keyword,
                    StringComparison.OrdinalIgnoreCase) >= 0 ||
                current.Color.IndexOf(keyword,
                    StringComparison.OrdinalIgnoreCase) >= 0)
            {
                ShowClothing(current);
                found = true;
            }

            current = current.Next;
        }

        if (!found)
            Console.WriteLine("No matching clothing found.");
    }

    static void UpdateClothing()
    {
        ViewClothing();

        Console.Write("Enter ID to update: ");
        int id = ReadNumber();

        Clothing item = FindClothing(id);

        if (item == null)
        {
            Console.WriteLine("Clothing not found.");
            return;
        }

        item.Type = ChooseType();
        item.SubType = ReadRequired("Enter subtype: ");
        item.Color = ReadRequired("Enter color: ");
        item.Description = ReadRequired("Enter description: ");

        SaveClothing();
        Console.WriteLine("Clothing updated and saved.");
    }

    static void RemoveClothing()
    {
        ViewClothing();

        Console.Write("Enter ID to remove: ");
        int id = ReadNumber();

        Clothing current = firstClothing;
        Clothing previous = null;

        while (current != null)
        {
            if (current.Id == id)
            {
                if (previous == null)
                    firstClothing = current.Next;
                else
                    previous.Next = current.Next;

                SaveClothing();
                Console.WriteLine("Clothing removed and saved.");
                return;
            }

            previous = current;
            current = current.Next;
        }

        Console.WriteLine("Clothing not found.");
    }

    static void CreateOutfit()
    {
        ViewClothing();

        string name = ReadRequired("Enter outfit name: ");
        string clothes = ReadRequired("Enter clothing IDs separated by commas: ");

        Outfit item = new Outfit(outfitId++, name, clothes);

        if (firstOutfit == null)
            firstOutfit = item;
        else
        {
            Outfit current = firstOutfit;

            while (current.Next != null)
                current = current.Next;

            current.Next = item;
        }

        SaveOutfits();
        Console.WriteLine("Outfit created and saved.");
    }

    static void ViewOutfits()
    {
        Outfit current = firstOutfit;

        if (current == null)
        {
            Console.WriteLine("No outfits created.");
            return;
        }

        while (current != null)
        {
            Console.WriteLine("\nID: " + current.Id);
            Console.WriteLine("Name: " + current.Name);
            Console.WriteLine("Clothing IDs: " + current.Clothes);

            current = current.Next;
        }
    }

    static void RecordToday()
    {
        string today = DateTime.Now.ToString("yyyy-MM-dd");

        History current = firstHistory;

        while (current != null)
        {
            if (current.Date == today)
            {
                Console.WriteLine("Already recorded today.");
                Console.WriteLine("Use Change Today's Outfit.");
                return;
            }

            current = current.Next;
        }

        ViewOutfits();

        Console.Write("Enter outfit ID: ");
        int id = ReadNumber();

        Outfit item = FindOutfit(id);

        if (item == null)
        {
            Console.WriteLine("Outfit not found.");
            return;
        }

        AddHistory(today, item);
        SaveHistory();

        Console.WriteLine("Today's outfit recorded.");
    }

    static void ChangeToday()
    {
        string today = DateTime.Now.ToString("yyyy-MM-dd");

        History current = firstHistory;

        while (current != null)
        {
            if (current.Date == today)
                break;

            current = current.Next;
        }

        if (current == null)
        {
            Console.WriteLine("No outfit recorded today.");
            return;
        }

        ViewOutfits();

        Console.Write("Enter new outfit ID: ");
        int id = ReadNumber();

        Outfit item = FindOutfit(id);

        if (item == null)
        {
            Console.WriteLine("Outfit not found.");
            return;
        }

        current.OutfitId = item.Id;
        current.OutfitName = item.Name;

        SaveHistory();

        Console.WriteLine("Today's outfit changed and saved.");
    }

    static void AddHistory(string date, Outfit item)
    {
        History record = new History(date, item.Id, item.Name);

        if (firstHistory == null)
            firstHistory = record;
        else
        {
            History current = firstHistory;

            while (current.Next != null)
                current = current.Next;

            current.Next = record;
        }
    }

    static void ViewHistory()
    {
        History current = firstHistory;

        if (current == null)
        {
            Console.WriteLine("No history found.");
            return;
        }

        while (current != null)
        {
            Console.WriteLine("\nDate: " + current.Date);
            Console.WriteLine("Outfit ID: " + current.OutfitId);
            Console.WriteLine("Outfit Name: " + current.OutfitName);

            current = current.Next;
        }
    }

    static void SaveClothing()
    {
        using (StreamWriter writer = new StreamWriter(clothingFile))
        {
            Clothing current = firstClothing;

            while (current != null)
            {
                writer.WriteLine(
                    current.Id + "|" +
                    current.Type + "|" +
                    current.SubType + "|" +
                    current.Color + "|" +
                    current.Description);

                current = current.Next;
            }
        }
    }

    static void SaveOutfits()
    {
        using (StreamWriter writer = new StreamWriter(outfitFile))
        {
            Outfit current = firstOutfit;

            while (current != null)
            {
                writer.WriteLine(
                    current.Id + "|" +
                    current.Name + "|" +
                    current.Clothes);

                current = current.Next;
            }
        }
    }

    static void SaveHistory()
    {
        using (StreamWriter writer = new StreamWriter(historyFile))
        {
            History current = firstHistory;

            while (current != null)
            {
                writer.WriteLine(
                    current.Date + "|" +
                    current.OutfitId + "|" +
                    current.OutfitName);

                current = current.Next;
            }
        }
    }

    static void SaveAll()
    {
        SaveClothing();
        SaveOutfits();
        SaveHistory();
    }

    static void LoadClothing()
    {
        if (!File.Exists(clothingFile))
            return;

        string[] lines = File.ReadAllLines(clothingFile);

        foreach (string line in lines)
        {
            string[] data = line.Split('|');

            if (data.Length != 5)
                continue;

            Clothing item = new Clothing(
                int.Parse(data[0]), data[1], data[2], data[3], data[4]);

            if (firstClothing == null)
                firstClothing = item;
            else
            {
                Clothing current = firstClothing;

                while (current.Next != null)
                    current = current.Next;

                current.Next = item;
            }

            if (item.Id >= clothingId)
                clothingId = item.Id + 1;
        }
    }

    static void LoadOutfits()
    {
        if (!File.Exists(outfitFile))
            return;

        string[] lines = File.ReadAllLines(outfitFile);

        foreach (string line in lines)
        {
            string[] data = line.Split('|');

            if (data.Length != 3)
                continue;

            Outfit item = new Outfit(
                int.Parse(data[0]), data[1], data[2]);

            if (firstOutfit == null)
                firstOutfit = item;
            else
            {
                Outfit current = firstOutfit;

                while (current.Next != null)
                    current = current.Next;

                current.Next = item;
            }

            if (item.Id >= outfitId)
                outfitId = item.Id + 1;
        }
    }

    static void LoadHistory()
    {
        if (!File.Exists(historyFile))
            return;

        string[] lines = File.ReadAllLines(historyFile);

        foreach (string line in lines)
        {
            string[] data = line.Split('|');

            if (data.Length != 3)
                continue;

            History item = new History(
                data[0], int.Parse(data[1]), data[2]);

            if (firstHistory == null)
                firstHistory = item;
            else
            {
                History current = firstHistory;

                while (current.Next != null)
                    current = current.Next;

                current.Next = item;
            }
        }
    }
}