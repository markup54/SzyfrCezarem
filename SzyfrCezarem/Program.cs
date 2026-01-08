// See https://aka.ms/new-console-template for more information
using SzyfrCezarem;

Console.WriteLine("Podaj tekst do zaszyfrowania");
string tekstDoszyfrowania  = Console.ReadLine();
Console.WriteLine("Podaj klucz");
int klucz = int.Parse(Console.ReadLine());

Console.WriteLine("zaszyfrowany tekst: "+Szyfr.szyfrujCezarem(klucz,tekstDoszyfrowania));
