// Console.WriteLine("a" != "a ");
// Console.WriteLine("a" != "A");
// Console.WriteLine(1 != 2);
// string myValue = "a";
// Console.WriteLine(myValue != "a");

// string value1 = " a";
// string value2 = "A ";

// Console.WriteLine(value1.Trim().ToUpper() != value2.Trim().ToUpper());

// string pangram = "The quick brown fox jumps over the lazy dog.";
// Console.WriteLine(pangram.Contains("fox"));
// Console.WriteLine(!pangram.Contains("fox"));

//*Operador condicional
// <evaluate this condition> ? <if condition is true, return this value> : <if condition is false, return this value>

// int saleAmount = 1001;
// int discount = saleAmount > 1000 ? 100 : 50;
// Console.WriteLine($"Discount: {discount}euro");

//* Desafio Moneda
//Random coin = new Random();
//int flip = coin.Next(1, 3);
//string headTail = flip==1 ? "Head" : "Tail";
//Console.WriteLine($"It's {headTail}");

string permission = "Admin|Manager";
int level = 55;

string permissionFormate = permission.ToLower();
string message;

if (permissionFormate.Contains("admin"))
{
    message = level > 55 ? "Welcome, Super Admin user." : "Welcome, Admin user.";
}
else if (permissionFormate.Contains("manager") && level > 20)
{
    message = "Contact an Admin for access.";
}
else
{
    message = "You do not have sufficient privileges.";
}

Console.WriteLine(message);