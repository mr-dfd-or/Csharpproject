
using System;

class Clothing
{
    public int Id;
    public string Type;
    public string Subtype;
    public string Color;
    public string Size;
    public string Brand;
    public string Condition;
    public Clothing Next;

    public Clothing(int id, string type, string subtype, string color,
                    string size, string brand, string condition)
    {
        Id = id;
        Type = type;
        Subtype = subtype;
        Color = color;
        Size = size;
        Brand = brand;
        Condition = condition;
        Next = null;
    }

    public void Display()
    {
        Console.WriteLine(
            "ID: " + Id +
            " | Category: " + Type +
            " | Type: " + Subtype +
            " | Color: " + Color +
            " | Size: " + Size +
            " | Brand: " + Brand +
            " | Condition: " + Condition);
    }
}

class OutfitItem
{
    public Clothing Item;
    public OutfitItem Next;

    public OutfitItem(Clothing item)
    {
        Item = item;
        Next = null;
    }
}

class Outfit
{
    public int Id;
    public string Name;
    public OutfitItem Items;
    public DateTime WornDate;
    public Outfit Next;

    public Outfit(int id, string name)
    {
        Id = id;
        Name = name;
        Items = null;
        WornDate = DateTime.MinValue;
        Next = null;
    }

    public void AddItem(Clothing clothing)
    {
        OutfitItem newItem = new OutfitItem(clothing);

        if (Items == null)
        {
            Items = newItem;
        }
        else
        {
            OutfitItem current = Items;

            while (current.Next != null)
            {
                current = current.Next;
            }

            current.Next = newItem;
        }
    }

    public void Display()
    {
        Console.WriteLine("\nOutfit ID: " + Id);
        Console.WriteLine("Outfit Name: " + Name);

        OutfitItem current = Items;

        while (current != null)
        {
            current.Item.Display();
            current = current.Next;
        }
    }
}

class Program
{
    static Clothing wardrobe = null;
    static Outfit outfits = null;

    static int clothingId = 1;
    static int outfitId = 1;

    static void Main()
    {
        int choice;

        do
        {
            Console.WriteLine("\n===== WARDROBE MANAGEMENT SYSTEM V1 =====");
            Console.WriteLine("1. Add Clothing");
            Console.WriteLine("2. View Wardrobe");
            Console.WriteLine("3. Update Clothing");
            Console.WriteLine("4. Remove Clothing");
            Console.WriteLine("5. Search Clothing");
            Console.WriteLine("6. Create Outfit");
            Console.WriteLine("7. View Outfits");
            Console.WriteLine("8. Wear Outfit Today");
            Console.WriteLine("9. View Outfit History");
            Console.WriteLine("10. Exit");

            choice = ReadNumber("Enter choice: ", 1, 10);

            switch (choice)
            {
                case 1:
                    AddClothing();
                    break;

                case 2:
                    ViewWardrobe();
                    break;

                case 3:
                    UpdateClothing();
                    break;

                case 4:
                    RemoveClothing();
                    break;

                case 5:
                    SearchClothing();
                    break;

                case 6:
                    CreateOutfit();
                    break;

                case 7:
                    ViewOutfits();
                    break;

                case 8:
                    WearOutfit();
                    break;

                case 9:
                    ViewHistory();
                    break;

                case 10:
                    Console.WriteLine("Goodbye!");
                    break;
            }

        } while (choice != 10);
    }

    static int ReadNumber(string message, int min, int max)
    {
        int number;

        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out number))
            {
                if (number >= min && number <= max)
                {
                    return number;
                }
            }

            Console.WriteLine("Invalid choice. Try again.");
        }
    }

    static string ReadOther(string message)
    {
        string value;

        do
        {
            Console.Write(message);
            value = Console.ReadLine();

            if (value == null || value.Trim() == "")
            {
                Console.WriteLine("This field is required.");
            }

        } while (value == null || value.Trim() == "");

        return value.Trim();
    }

    static string ChooseCategory()
    {
        Console.WriteLine("\nChoose Clothing Category:");
        Console.WriteLine("1. Shirt");
        Console.WriteLine("2. T-Shirt");
        Console.WriteLine("3. Pants");
        Console.WriteLine("4. Shoes");
        Console.WriteLine("5. Jacket");
        Console.WriteLine("6. Suit");
        Console.WriteLine("7. Sweater");
        Console.WriteLine("8. Shorts");
        Console.WriteLine("9. Accessories");
        Console.WriteLine("10. Other");

        int choice = ReadNumber("Enter choice: ", 1, 10);

        switch (choice)
        {
            case 1: return "Shirt";
            case 2: return "T-Shirt";
            case 3: return "Pants";
            case 4: return "Shoes";
            case 5: return "Jacket";
            case 6: return "Suit";
            case 7: return "Sweater";
            case 8: return "Shorts";
            case 9: return "Accessories";
            case 10: return ReadOther("Enter custom category: ");
        }

        return "Other";
    }

    static string ChooseSubtype(string category)
    {
        Console.WriteLine("\nChoose Specific Type:");

        if (category == "Shirt")
        {
            Console.WriteLine("1. Dress Shirt");
            Console.WriteLine("2. Casual Shirt");
            Console.WriteLine("3. Oxford Shirt");
            Console.WriteLine("4. Flannel Shirt");
            Console.WriteLine("5. Linen Shirt");
            Console.WriteLine("6. Other");
        }
        else if (category == "T-Shirt")
        {
            Console.WriteLine("1. Plain T-Shirt");
            Console.WriteLine("2. Graphic T-Shirt");
            Console.WriteLine("3. Oversized T-Shirt");
            Console.WriteLine("4. Polo T-Shirt");
            Console.WriteLine("5. V-Neck T-Shirt");
            Console.WriteLine("6. Other");
        }
        else if (category == "Pants")
        {
            Console.WriteLine("1. Jeans");
            Console.WriteLine("2. Cargo Pants");
            Console.WriteLine("3. Chinos");
            Console.WriteLine("4. Joggers");
            Console.WriteLine("5. Dress Pants");
            Console.WriteLine("6. Track Pants");
            Console.WriteLine("7. Wide-Leg Pants");
            Console.WriteLine("8. Other");
        }
        else if (category == "Shoes")
        {
            Console.WriteLine("1. Sneakers");
            Console.WriteLine("2. Formal Shoes");
            Console.WriteLine("3. Loafers");
            Console.WriteLine("4. Boots");
            Console.WriteLine("5. Sandals");
            Console.WriteLine("6. Running Shoes");
            Console.WriteLine("7. Other");
        }
        else if (category == "Jacket")
        {
            Console.WriteLine("1. Denim Jacket");
            Console.WriteLine("2. Leather Jacket");
            Console.WriteLine("3. Bomber Jacket");
            Console.WriteLine("4. Blazer");
            Console.WriteLine("5. Windbreaker");
            Console.WriteLine("6. Other");
        }
        else if (category == "Suit")
        {
            Console.WriteLine("1. Formal Suit");
            Console.WriteLine("2. Casual Suit");
            Console.WriteLine("3. Tuxedo");
            Console.WriteLine("4. Two-Piece Suit");
            Console.WriteLine("5. Three-Piece Suit");
            Console.WriteLine("6. Other");
        }
        else if (category == "Sweater")
        {
            Console.WriteLine("1. Hoodie");
            Console.WriteLine("2. Cardigan");
            Console.WriteLine("3. Pullover");
            Console.WriteLine("4. Sweatshirt");
            Console.WriteLine("5. Other");
        }
        else if (category == "Shorts")
        {
            Console.WriteLine("1. Cargo Shorts");
            Console.WriteLine("2. Denim Shorts");
            Console.WriteLine("3. Athletic Shorts");
            Console.WriteLine("4. Chino Shorts");
            Console.WriteLine("5. Other");
        }
        else if (category == "Accessories")
        {
            Console.WriteLine("1. Belt");
            Console.WriteLine("2. Tie");
            Console.WriteLine("3. Watch");
            Console.WriteLine("4. Hat");
            Console.WriteLine("5. Scarf");
            Console.WriteLine("6. Other");
        }
        else
        {
            return ReadOther("Enter specific type: ");
        }

        int choice = ReadNumber("Enter choice: ", 1, 10);

        if (choice == 10)
        {
            return ReadOther("Enter specific type: ");
        }

        if (category == "Shirt")
        {
            switch (choice)
            {
                case 1: return "Dress Shirt";
                case 2: return "Casual Shirt";
                case 3: return "Oxford Shirt";
                case 4: return "Flannel Shirt";
                case 5: return "Linen Shirt";
            }
        }

        if (category == "T-Shirt")
        {
            switch (choice)
            {
                case 1: return "Plain T-Shirt";
                case 2: return "Graphic T-Shirt";
                case 3: return "Oversized T-Shirt";
                case 4: return "Polo T-Shirt";
                case 5: return "V-Neck T-Shirt";
            }
        }

        if (category == "Pants")
        {
            switch (choice)
            {
                case 1: return "Jeans";
                case 2: return "Cargo Pants";
                case 3: return "Chinos";
                case 4: return "Joggers";
                case 5: return "Dress Pants";
                case 6: return "Track Pants";
                case 7: return "Wide-Leg Pants";
            }
        }

        if (category == "Shoes")
        {
            switch (choice)
            {
                case 1: return "Sneakers";
                case 2: return "Formal Shoes";
                case 3: return "Loafers";
                case 4: return "Boots";
                case 5: return "Sandals";
                case 6: return "Running Shoes";
            }
        }

        if (category == "Jacket")
        {
            switch (choice)
            {
                case 1: return "Denim Jacket";
                case 2: return "Leather Jacket";
                case 3: return "Bomber Jacket";
                case 4: return "Blazer";
                case 5: return "Windbreaker";
            }
        }

        if (category == "Suit")
        {
            switch (choice)
            {
                case 1: return "Formal Suit";
                case 2: return "Casual Suit";
                case 3: return "Tuxedo";
                case 4: return "Two-Piece Suit";
                case 5: return "Three-Piece Suit";
            }
        }

        if (category == "Sweater")
        {
            switch (choice)
            {
                case 1: return "Hoodie";
                case 2: return "Cardigan";
                case 3: return "Pullover";
                case 4: return "Sweatshirt";
            }
        }

        if (category == "Shorts")
        {
            switch (choice)
            {
                case 1: return "Cargo Shorts";
                case 2: return "Denim Shorts";
                case 3: return "Athletic Shorts";
                case 4: return "Chino Shorts";
            }
        }

        if (category == "Accessories")
        {
            switch (choice)
            {
                case 1: return "Belt";
                case 2: return "Tie";
                case 3: return "Watch";
                case 4: return "Hat";
                case 5: return "Scarf";
            }
        }

        return ReadOther("Enter specific type: ");
    }

    static string ChooseColor()
    {
        Console.WriteLine("\nChoose Color:");
        Console.WriteLine("1. Black");
        Console.WriteLine("2. White");
        Console.WriteLine("3. Blue");
        Console.WriteLine("4. Navy Blue");
        Console.WriteLine("5. Gray");
        Console.WriteLine("6. Red");
        Console.WriteLine("7. Green");
        Console.WriteLine("8. Brown");
        Console.WriteLine("9. Beige");
        Console.WriteLine("10. Yellow");
        Console.WriteLine("11. Pink");
        Console.WriteLine("12. Purple");
        Console.WriteLine("13. Orange");
        Console.WriteLine("14. Other");

        int choice = ReadNumber("Enter choice: ", 1, 14);

        switch (choice)
        {
            case 1: return "Black";
            case 2: return "White";
            case 3: return "Blue";
            case 4: return "Navy Blue";
            case 5: return "Gray";
            case 6: return "Red";
            case 7: return "Green";
            case 8: return "Brown";
            case 9: return "Beige";
            case 10: return "Yellow";
            case 11: return "Pink";
            case 12: return "Purple";
            case 13: return "Orange";
            case 14: return ReadOther("Enter custom color: ");
        }

        return "Other";
    }

    static string ChooseSize()
    {
        Console.WriteLine("\nChoose Size:");
        Console.WriteLine("1. XS");
        Console.WriteLine("2. S");
        Console.WriteLine("3. M");
        Console.WriteLine("4. L");
        Console.WriteLine("5. XL");
        Console.WriteLine("6. XXL");
        Console.WriteLine("7. XXXL");
        Console.WriteLine("8. Numeric Size");
        Console.WriteLine("9. One Size");
        Console.WriteLine("10. Other");

        int choice = ReadNumber("Enter choice: ", 1, 10);

        switch (choice)
        {
            case 1: return "XS";
            case 2: return "S";
            case 3: return "M";
            case 4: return "L";
            case 5: return "XL";
            case 6: return "XXL";
            case 7: return "XXXL";
            case 8: return ReadOther("Enter numeric size: ");
            case 9: return "One Size";
            case 10: return ReadOther("Enter custom size: ");
        }

        return "Other";
    }

    static string ChooseBrand()
    {
        Console.WriteLine("\nChoose Brand:");
        Console.WriteLine("1. Nike");
        Console.WriteLine("2. Adidas");
        Console.WriteLine("3. Puma");
        Console.WriteLine("4. Levi's");
        Console.WriteLine("5. Zara");
        Console.WriteLine("6. H&M");
        Console.WriteLine("7. Uniqlo");
        Console.WriteLine("8. Tommy Hilfiger");
        Console.WriteLine("9. Calvin Klein");
        Console.WriteLine("10. No Brand");
        Console.WriteLine("11. Other");

        int choice = ReadNumber("Enter choice: ", 1, 11);

        switch (choice)
        {
            case 1: return "Nike";
            case 2: return "Adidas";
            case 3: return "Puma";
            case 4: return "Levi's";
            case 5: return "Zara";
            case 6: return "H&M";
            case 7: return "Uniqlo";
            case 8: return "Tommy Hilfiger";
            case 9: return "Calvin Klein";
            case 10: return "No Brand";
            case 11: return ReadOther("Enter custom brand: ");
        }

        return "Other";
    }

    static string ChooseCondition()
    {
        Console.WriteLine("\nChoose Condition:");
        Console.WriteLine("1. New");
        Console.WriteLine("2. Excellent");
        Console.WriteLine("3. Good");
        Console.WriteLine("4. Fair");
        Console.WriteLine("5. Damaged");

        int choice = ReadNumber("Enter choice: ", 1, 5);

        switch (choice)
        {
            case 1: return "New";
            case 2: return "Excellent";
            case 3: return "Good";
            case 4: return "Fair";
            case 5: return "Damaged";
        }

        return "Good";
    }

    static void AddClothing()
    {
        string type = ChooseCategory();
        string subtype = ChooseSubtype(type);
        string color = ChooseColor();
        string size = ChooseSize();
        string brand = ChooseBrand();
        string condition = ChooseCondition();

        Clothing newClothing = new Clothing(
            clothingId++, type, subtype, color, size, brand, condition);

        if (wardrobe == null)
        {
            wardrobe = newClothing;
        }
        else
        {
            Clothing current = wardrobe;

            while (current.Next != null)
            {
                current = current.Next;
            }

            current.Next = newClothing;
        }

        Console.WriteLine("\nClothing added successfully!");
    }

    static void ViewWardrobe()
    {
        if (wardrobe == null)
        {
            Console.WriteLine("Wardrobe is empty.");
            return;
        }

        Clothing current = wardrobe;

        while (current != null)
        {
            current.Display();
            current = current.Next;
        }
    }

    static Clothing FindClothing(int id)
    {
        Clothing current = wardrobe;

        while (current != null)
        {
            if (current.Id == id)
            {
                return current;
            }

            current = current.Next;
        }

        return null;
    }

    static void UpdateClothing()
    {
        ViewWardrobe();

        if (wardrobe == null)
        {
            return;
        }

        int id = ReadNumber("Enter clothing ID: ", 1, clothingId - 1);

        Clothing clothing = FindClothing(id);

        if (clothing == null)
        {
            Console.WriteLine("Clothing not found.");
            return;
        }

        Console.WriteLine("\nChoose field to update:");
        Console.WriteLine("1. Category and specific type");
        Console.WriteLine("2. Color");
        Console.WriteLine("3. Size");
        Console.WriteLine("4. Brand");
        Console.WriteLine("5. Condition");

        int choice = ReadNumber("Enter choice: ", 1, 5);

        switch (choice)
        {
            case 1:
                clothing.Type = ChooseCategory();
                clothing.Subtype = ChooseSubtype(clothing.Type);
                break;

            case 2:
                clothing.Color = ChooseColor();
                break;

            case 3:
                clothing.Size = ChooseSize();
                break;

            case 4:
                clothing.Brand = ChooseBrand();
                break;

            case 5:
                clothing.Condition = ChooseCondition();
                break;
        }

        Console.WriteLine("Clothing updated successfully!");
    }

    static void RemoveClothing()
    {
        ViewWardrobe();

        if (wardrobe == null)
        {
            return;
        }

        int id = ReadNumber("Enter clothing ID: ", 1, clothingId - 1);

        Clothing current = wardrobe;
        Clothing previous = null;

        while (current != null)
        {
            if (current.Id == id)
            {
                Console.WriteLine("Selected clothing:");
                current.Display();

                Console.WriteLine("1. Confirm Remove");
                Console.WriteLine("2. Cancel");

                int confirm = ReadNumber("Enter choice: ", 1, 2);

                if (confirm == 2)
                {
                    Console.WriteLine("Removal cancelled.");
                    return;
                }

                if (previous == null)
                {
                    wardrobe = current.Next;
                }
                else
                {
                    previous.Next = current.Next;
                }

                Console.WriteLine("Clothing removed!");
                return;
            }

            previous = current;
            current = current.Next;
        }

        Console.WriteLine("Clothing not found.");
    }

    static void SearchClothing()
    {
        if (wardrobe == null)
        {
            Console.WriteLine("Wardrobe is empty.");
            return;
        }

        Console.WriteLine("\nSearch By:");
        Console.WriteLine("1. Category");
        Console.WriteLine("2. Specific Type");
        Console.WriteLine("3. Color");
        Console.WriteLine("4. Size");
        Console.WriteLine("5. Brand");
        Console.WriteLine("6. Condition");

        int choice = ReadNumber("Enter choice: ", 1, 6);

        string search = ReadOther("Enter search term: ").ToLower();

        Clothing current = wardrobe;
        bool found = false;

        while (current != null)
        {
            bool match = false;

            switch (choice)
            {
                case 1:
                    match = current.Type.ToLower().Contains(search);
                    break;
                case 2:
                    match = current.Subtype.ToLower().Contains(search);
                    break;
                case 3:
                    match = current.Color.ToLower().Contains(search);
                    break;
                case 4:
                    match = current.Size.ToLower().Contains(search);
                    break;
                case 5:
                    match = current.Brand.ToLower().Contains(search);
                    break;
                case 6:
                    match = current.Condition.ToLower().Contains(search);
                    break;
            }

            if (match)
            {
                current.Display();
                found = true;
            }

            current = current.Next;
        }

        if (!found)
        {
            Console.WriteLine("No clothing found.");
        }
    }

    static void CreateOutfit()
    {
        if (wardrobe == null)
        {
            Console.WriteLine("Add clothing before creating an outfit.");
            return;
        }

        Console.WriteLine("\nChoose Outfit Name:");
        Console.WriteLine("1. Casual");
        Console.WriteLine("2. Formal");
        Console.WriteLine("3. School");
        Console.WriteLine("4. Sport");
        Console.WriteLine("5. Party");
        Console.WriteLine("6. Business");
        Console.WriteLine("7. Travel");
        Console.WriteLine("8. Other");

        int choice = ReadNumber("Enter choice: ", 1, 8);

        string name;

        switch (choice)
        {
            case 1: name = "Casual"; break;
            case 2: name = "Formal"; break;
            case 3: name = "School"; break;
            case 4: name = "Sport"; break;
            case 5: name = "Party"; break;
            case 6: name = "Business"; break;
            case 7: name = "Travel"; break;
            case 8: name = ReadOther("Enter custom outfit name: "); break;
            default: name = "Casual"; break;
        }

        Outfit newOutfit = new Outfit(outfitId++, name);

        ViewWardrobe();

        string answer;

        do
        {
            int id = ReadNumber("Enter clothing ID to add: ", 1, clothingId - 1);

            Clothing clothing = FindClothing(id);

            if (clothing != null)
            {
                newOutfit.AddItem(clothing);
                Console.WriteLine("Item added to outfit.");
            }
            else
            {
                Console.WriteLine("Clothing not found.");
            }

            Console.WriteLine("1. Add Another Item");
            Console.WriteLine("2. Finish Outfit");

            int next = ReadNumber("Enter choice: ", 1, 2);

            answer = next == 1 ? "yes" : "no";

        } while (answer == "yes");

        if (newOutfit.Items == null)
        {
            Console.WriteLine("Outfit must contain at least one clothing item.");
            return;
        }

        if (outfits == null)
        {
            outfits = newOutfit;
        }
        else
        {
            Outfit current = outfits;

            while (current.Next != null)
            {
                current = current.Next;
            }

            current.Next = newOutfit;
        }

        Console.WriteLine("Outfit created successfully!");
    }

    static void ViewOutfits()
    {
        if (outfits == null)
        {
            Console.WriteLine("No outfits created.");
            return;
        }

        Outfit current = outfits;

        while (current != null)
        {
            current.Display();
            current = current.Next;
        }
    }

    static void WearOutfit()
    {
        if (outfits == null)
        {
            Console.WriteLine("No outfits available.");
            return;
        }

        ViewOutfits();

        int id = ReadNumber("Enter outfit ID: ", 1, outfitId - 1);

        Outfit current = outfits;

        while (current != null)
        {
            if (current.Id == id)
            {
                if (current.WornDate.Date == DateTime.Today)
                {
                    Console.WriteLine("This outfit was already worn today.");
                    Console.WriteLine("1. Change Today's Outfit");
                    Console.WriteLine("2. Keep Current Outfit");

                    int choice = ReadNumber("Enter choice: ", 1, 2);

                    if (choice == 2)
                    {
                        return;
                    }
                }

                Outfit other = outfits;

                while (other != null)
                {
                    if (other.Id != current.Id &&
                        other.WornDate.Date == DateTime.Today)
                    {
                        other.WornDate = DateTime.MinValue;
                    }

                    other = other.Next;
                }

                current.WornDate = DateTime.Today;

                Console.WriteLine("Today's outfit recorded!");
                return;
            }

            current = current.Next;
        }

        Console.WriteLine("Outfit not found.");
    }

    static void ViewHistory()
    {
        Outfit current = outfits;
        bool found = false;

        while (current != null)
        {
            if (current.WornDate != DateTime.MinValue)
            {
                Console.WriteLine(current.Name + " - " +
                    current.WornDate.ToShortDateString());

                found = true;
            }

            current = current.Next;
        }

        if (!found)
        {
            Console.WriteLine("No outfit history available.");
        }
    }
}
