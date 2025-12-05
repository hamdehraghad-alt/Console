string name = " ";
string email = " ";


do
{
    Console.Write("vad heter du");
    name = Console.ReadLine()!;
    if (string.IsNullOrEmpty(name))
    {
        Console.WriteLine("You must write your name ");
        Console.ReadKey();
        Console.Clear();
    }
}
while (string.IsNullOrEmpty(name));

do
{
    Console.clear();
    Console.Write("vad din e.postaddress");
    email = Console.ReadLine()!;
    if (string.IsNullOrEmpty(email))
    {
        Console.WriteLine("You must write your email ");
        Console.ReadKey();
        Console.Clear();
    }
}
while (string.IsNullOrEmpty(email));
Console.ReadKey();
