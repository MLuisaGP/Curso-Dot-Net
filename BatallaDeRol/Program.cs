// int hero = 10;
// int monster = 10;
// Random random = new Random();
// int ataque = 0;
// bool turnoHeroe = true;

// do
// {
//     ataque = random.Next(1, 11);
//     //Heroe ataca primero
//     if (turnoHeroe)
//     {
//         monster -= ataque;
//         Console.WriteLine($"Monster was damaged and lost {ataque} health and now has {monster} health.");
//     }
//     else
//     {
//         hero -= ataque;
//         Console.WriteLine($"Hero was damaged and lost {ataque} health and now has {hero} health.");
//     }
//     turnoHeroe = !turnoHeroe;

// } while (hero > 0 && monster > 0);

// if (hero > 0)
// {
//     Console.WriteLine($"Hero wins!");
// }
// else
// {
//     Console.WriteLine($"Monster wins!");
// }


// string? readResult;
// bool validEntry = false;
// Console.WriteLine("Enter a string containing at least three characters:");
// do
// {
//     readResult = Console.ReadLine();
//     if (readResult != null)
//     {
//         if (readResult.Length >= 3)
//         {
//             validEntry = true;
//         }
//         else
//         {
//             Console.WriteLine("Your input is invalid, please try again.");
//         }
//     }
// } while (validEntry == false);

// //Valores numericos
// int numericValue = 0;
// bool validNumber = false;

// validNumber = int.TryParse(readResult, out numericValue);
// Console.WriteLine(validNumber);



//=====================================//
//============PROYECTO 1===============//
//=====================================//

// int inputInt()
// {
//     string valor = "";
//     int numeric = 0;
//     bool validNumber = false;
//     do
//     {
//         valor = Console.ReadLine();
//         validNumber = int.TryParse(valor, out numeric);
//         if(validNumber)continue;
//         Console.WriteLine("Ingrese un numero valido.");

//     } while (!validNumber);
//     return numeric;
// }

// int valor = 0;
// do
// {
//     Console.WriteLine("Ingrese un numero entre el 5 y el 10");
//     valor = inputInt();
//     // valor = int
// } while (valor<=5 || valor>=10);

// Console.WriteLine($"El valor {valor} se ha aceptado");

//=====================================//
//============PROYECTO 2===============//
//=====================================//
string[]roles = ["administrador", "director","usuario"];
Console.WriteLine("Favor de ingresar tu rol [Administrador, Director o Usuario]");
string rol = "";
rol = Console.ReadLine();

while (!roles.Contains(rol.ToLower()))
{
    Console.WriteLine($"El rol \"{rol}\" no es valido. Favor de ingresar tu rol [Administrador, Director o Usuario] ");
    rol = Console.ReadLine();
}
Console.WriteLine($"Tu valor de entrada{rol} ha sido aceptado.");