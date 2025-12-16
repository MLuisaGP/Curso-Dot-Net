// //FizzBuzz

// //Valores de salida del 1 al 100
// string mensaje = "";
// for (int i = 1; i <= 10; i++)
// {
//     if (i % 3 == 0)
//         mensaje = "Fizz";
//     if (i % 5 == 0)
//         mensaje += "Buzz";
//     Console.WriteLine($"{i} - {mensaje}");
//     mensaje = "";
// }

// Random random= new Random();

// int current = random.Next(1, 11);
// // do
// // {
// //     current = random.Next(1,11);
// //     Console.WriteLine(current);
// // }while(current != 7);

// // while (current >= 3)
// // {
// //     Console.WriteLine(current);
// //     current = random.Next(1,11);
// // }
// // Console.WriteLine($"Last number: {current}");


// do
// {
//     current = random.Next(1,11);
//     if(current>=8)continue;
//     Console.WriteLine(current);
// }while(current!=7);


//===========================================================================//
//Proyecto de código 1: escritura de código que valida la entrada de enteros//
//=========================================================================//
// Console.WriteLine("Enter an integer value between 5 and 10");
// string? readResult;
// bool validEntry = false;
// do
// {
//     readResult = Console.ReadLine();
//     bool validNumber = int.TryParse(readResult, out int numericValue);
//     if (validNumber)
//     {
//         if (numericValue >= 5 && numericValue <= 10)
//         {
//             validEntry = true;
//         Console.WriteLine($"Your input value ({numericValue}) has been accepted.");
//         }
//         else
//         {
//         Console.WriteLine($"You entered {numericValue}. Please enter a number between 5 and 10.");
//         }
//     }
//     else
//     {
//         Console.WriteLine("Sorry, you entered an invalid number, please try again");
//     }
// } while (!validEntry);

//==========================================================================//
//Proyecto de código 2: escritura de código que valida la entrada de cadena//
//========================================================================//
// Console.WriteLine("Enter your role name (Administrator, Manager, or User)");
// string? readResult;
// bool validEntry = false;
// string[] roles = ["administrator", "manager", "user"];

// do
// {
//     readResult = Console.ReadLine();
//     if(readResult != null)
//     {
//         string normaliceResult = readResult.Trim().ToLower();

//         if (roles.Contains(normaliceResult))
//         {
//             Console.WriteLine($"Your input value ({readResult}) has been accepted.");
//             validEntry =true;
//         }
//         else
//         {
//             Console.WriteLine($"The role name that you entered, \"{readResult}\" is not valid. Enter your role name (Administrator, Manager, or User)");
//         }
//     }
// } while (!validEntry);


//============================================================================================//
//Proyecto de código 3: escritura de código que procesa el contenido de una matriz de cadenas//
//==========================================================================================//
string[] myStrings = ["I like pizza. I like roast chicken. I like salad", "I like all three of the menu choices"];
foreach (var sentence in myStrings)
{
    string current = sentence;
    string newSentence = sentence;
    int periodLocation;
    do
    {
       periodLocation = newSentence.IndexOf('.');
        if (periodLocation > 0)
        {
            current = newSentence.Substring(0, periodLocation);
            newSentence = newSentence.Remove(0, periodLocation+1);

        }
        Console.WriteLine(current.TrimStart());
    } while (periodLocation != -1);
}