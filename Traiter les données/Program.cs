// See https://aka.ms/new-console-template for more information

using CoursSupDeVinci;

String path = @"C:\Users\Vladimir\RiderProjects\Traiter les données\Traiter les données\donne.csv";

Dictionary<int,Person> persons = new Dictionary<int, Person>(); 

string[] lignes = File.ReadAllLines(path);

for (int i = 1; i < lignes.Length; i++)
{
    String line = lignes[i];
    Person person = new Person();
    
    person.Lastname = line.Split(',')[1];
    person.Firstname = line.Split(',')[2];
    person.Birthdate = ConvertToDateTime(line.Split(',')[3]);
    person.Taille = int.Parse(line.Split(',')[5]);
    
    List<String> details = line.Split(',')[4].Split(';').ToList();
    
    person.AdressDetails = new Detail(details[0], int.Parse(details[1]), details[2]);
    
    persons.Add(int.Parse(line.Split(',')[0]), person);
}

DateTime ConvertToDateTime(String date)
{
    if (DateTime.TryParse(date, out DateTime birthdate))
    {
        return  birthdate;
    }
    else
    {
        Console.WriteLine($"La date de P1 est mal renseignée");
        return DateTime.Now;
    }
}

//exericice 3.5
    //initialisation d'une instance de classe
    Supdevinci sup = new Supdevinci();
    //on met les données dans chacune des variables de la classe
    sup.Liste = new Dictionary<string, Person>();
    Console.WriteLine("Quel est le nom ?");
    sup.Nom = Console.ReadLine();
    Console.WriteLine("Quel est l'école ?");
    sup.Ecole = Console.ReadLine();
    Console.WriteLine("Quel est le niveau ?");
    sup.Niveau = Console.ReadLine();

//phrase de conclusion
Console.WriteLine($"Bienvenue à {sup.Ecole}, la classe de {sup.Niveau} de {sup.Nom} vous souhaitent le bonjour !");
    foreach (var person in persons.Values)
    {
        Console.WriteLine($"{person.Firstname} {person.Lastname}");
    }
    
//exercice 4
    //calcul de la moyenne d'une taille
    int moyenneTailles = (int)persons.Values.Average(p => p.Taille);

    //création de la liste "grands" qui est une liste Person
    List<Person> grands = new List<Person>();
    //Pour chaque person
    foreach (Person person in persons.Values)
    {   
        //vérification de la taille
        if (person.Taille > moyenneTailles)
        {   
            //vérification de l'adresse
            if (person.AdressDetails.City == "Nantes")
            {
                //ajout de la person à la liste
                grands.Add(person);
            }
        }
    }
    //mettre les persons du plus grand au plus petit par ordre de taille
    var grandstri = grands.OrderByDescending(p => p.Taille).ToList();

    //phrase de conclusion
    Console.WriteLine("Les plus grands nantais de la classes sont : ");
    foreach (Person grand in grandstri)
    {
        Console.WriteLine($"{grand.Firstname} qui fait {(float)grand.Taille / 100}m");
        
    }