public DateTime Date { get; set; }
public string Title { get; set; }
public string Content { get; set; }

while (true)
{
    Console.WriteLine("\n--- Päiväkirja ---");
    Console.WriteLine("1. Lisää merkintä");
    Console.WriteLine("2. Näytä merkinnät");
    Console.WriteLine("3. Muokkaa merkintää");
    Console.WriteLine("4. Poista merkintä");
    Console.WriteLine("5. Lopeta");

    string choice = Console.ReadLine();

    switch (choice)
    {
        case "1": diaryApp.AddEntry(); break;
        case "2": diaryApp.ShowEntries(); break;
        case "3": diaryApp.EditEntry(); break;
        case "4": diaryApp.DeleteEntry(); break;
        case "5": return; 
        default: Console.WriteLine("Virheellinen valinta!"); break;
    }
}
