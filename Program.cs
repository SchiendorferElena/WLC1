//Elena Schiendorfer
//b - Harshad Zahlen

string stay = "";

while (stay != "X") {
    Console.Clear();
    string number;
    int sum = 0;
    int isHarshard = 0;
    int numeral = 0;
    
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Hier können sie herausfinden, ob eine Zahl eine Harshad-Zahl ist.");
    Console.WriteLine("Geben sie eine Zahl ein: ");
    Console.ForegroundColor = ConsoleColor.White;
    number = Console.ReadLine()!;
    int[] cyphers = new int[number.Length];
    for (int i = 0; i < number.Length; i++) {
        cyphers[i] = number[i];
        sum += cyphers[i] - 48;
        numeral = int.Parse(number);
    }
    isHarshard = numeral % sum;
    Console.ForegroundColor = ConsoleColor.Cyan;
    if (isHarshard == 0) Console.WriteLine("Die Zahl ist eine Harshad-Zahl");
    if (isHarshard != 0) Console.WriteLine("Die Zahl ist keine Harshad-Zahl");
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Wollen sie eine weitere Zahl bestimmen? (X für Nein)");
    Console.ForegroundColor = ConsoleColor.White;
    stay = Console.ReadLine()!;
}
Console.ResetColor();

