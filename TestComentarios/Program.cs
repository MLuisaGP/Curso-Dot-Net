/*
    This reverse a text and counts the number 
    of 'o' charactes it contains, 
    then prints the results to the console.
*/
string originalMessage = "The quick brown fox jumps over the lazy dog.";

char[] message = originalMessage.ToCharArray();
Array.Reverse(message);

int letterCount = 0;
foreach (char letter in message)
{
    if (letter == 'o')
    {
        letterCount++;
    }
}

string newMessage = new(message);

Console.WriteLine(newMessage);
Console.WriteLine($"'o' appears {letterCount} times.");