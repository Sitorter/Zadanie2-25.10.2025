Console.Write("Podaj imie: ");
String name = Console.ReadLine();

Console.Write("Podaj liczbe wiadomosci: ");
int liczba = Convert.ToInt32(Console.ReadLine());

string sformatowanaLiczba = liczba.ToString("D2");

Console.WriteLine("Uzytkownik "+name+" ma "+sformatowanaLiczba+" wiadomosci.");