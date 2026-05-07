Operation op = Add;
Console.WriteLine($"Add: {op(3, 4)}"); 
op = Multiply;
Console.WriteLine($"Multiply: {op(3, 4)}");

int Add(int a, int b) => a + b;
int Multiply(int a, int b) => a * b;

delegate int Operation(int x, int y);