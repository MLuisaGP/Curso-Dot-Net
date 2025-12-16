// See https://aka.ms/new-console-template for more information
using System.Diagnostics;

Console.WriteLine("What is your name?");
var name = Console.ReadLine(); //Se utiliza var solamente cuando se declara directamente
var currentDate = DateTime.Now;//con hora 
// var currentDateWithoutTime = DateTime.Today;//sin hora
// var currentDatePersonalizada = DateTime(anio,mes,dia);
//*Documentacion de datetime https://learn.microsoft.com/en-us/dotnet/api/system.datetime?view=net-8.0

Console.WriteLine($"{Environment.NewLine}Hello, {name}, on {currentDate:d}");
Console.WriteLine($"{Environment.NewLine}Press any key to exit...");

/** Console.ReadKey(true);
*true.- La tecla No se muestra en la consola ( modo "silecioso")
*false.- La tecla si se muestra en la consola.(por defecto)
**/
Console.ReadKey(true);


//Environment.NewLine es el /n pero este sirve para cualquier sistema operativo, en windows el \n no funciona correctamente y tendrias que utilizar el \r\n
string texto = "Primera linea" + Environment.NewLine + "Seguda Linea";
Console.WriteLine(texto);
// //Console.WriteLine() TIENE SALTO DE LINEA
// Console.WriteLine("Hola");
// Console.WriteLine("Mundo");
// //Console.WriteLine() Sin SALTO DE LINEA
// Console.Write("Hola");
// Console.Write("Mundo");
// //Ejemplo Convinado
// Console.Write("Nombre: ");
// Console.WriteLine("Luisa");
// Console.Write("Edad: ");
// Console.WriteLine("28 años");

// Console.WriteLine("¿Cual es tu mascota?");
// int mascota = Console.Read(); //Lee solo un caracter, en numero entero que representa su codigo Unicode /ASCII (SOLO TOMARA LA PRIMERA LETRA Y REGRESA INTEGER)
// Console.WriteLine(Convert.ToChar(mascota));


/*JUEGO DETECTAR TECLAS ESPECIFICAS*/
Console.WriteLine("Presiona A para recibir un saludo o S para salir");
var tecla = Console.ReadKey(true).Key;
//*Encontrar el enum de consolekey https://learn.microsoft.com/en-us/dotnet/api/system.consolekey?view=net-8.0
switch (tecla)
{
    case (ConsoleKey.S):
        Console.Write("Adios");
        break;
    case (ConsoleKey.A):
        Console.Write("Hola");
        break;
    default:
        Console.Write("Error de tecla");
        break;
}
