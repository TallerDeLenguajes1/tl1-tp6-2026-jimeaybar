// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

int a;
int b;
a=10;
b=a;
Console.WriteLine("valor de a:"+a);
Console.WriteLine("valor de b:"+b);

int num, invertido=0;
string entrada;
Console.WriteLine("Ingrese un numero:");
entrada=Console.ReadLine();

while(!int.TryParse(entrada, out num)){
    Console.WriteLine("Error no es un numero");
    Console.WriteLine("Ingrese un número nuevamente:");
    entrada=Console.ReadLine();
}

while(num > 0){
    int ultimo= num%10;
    invertido = (invertido * 10) + ultimo;
    num = num /10;
}

Console.WriteLine("Numero invertido:"+invertido);

//Calculadora V1
int opcion;
do
{
    Console.WriteLine(" ");
    Console.WriteLine("***CALCULADORA***");
    Console.WriteLine("1.SUMA");
    Console-WriteLine("2.RESTA");
    Console.WriteLine("3.MULTIPLICACION");
    Console.WriteLine("4.DIVISION");
    Console.WriteLine("5.SALIR");
    Console.WriteLine("Elija una opcion");
    string buf = Console.ReadLine();
    int.TryParse(buf, out opcion);

        Console.WriteLine("Ingrese un numero");
        int numero1;
        string buff1 = Console.ReadLine();
        int.TryParse(buff1, out numero1);

        Console.WriteLine("Ingrese otro numero");
        int numero2;
        string buff2 = Console.ReadLine();
        int.TryParse(buff2, out numero2);

    switch (opcion)
    {
        case 1:
            int suma = numero1 + numero2;
            Console.WriteLine("RESULTADO SUMA:" + suma);
            break;
        case 2:
            int resta = numero1 - numero2;
            Console.WriteLine("RESULTADO RESTA:" + resta);
        case 3:
            int mult = numero1 * numero2;
            Console.WriteLine("RESULTADO MULTIPLICACION:" + multi);
        case 4:
            float division;
            if(numero2 != 0)
            {
                division = (float)numero1/ numero2;
                Console.WriteLine("RESULTADO DIVISION:" + division);
            }else
            {
                Console.WriteLine("numero2 es igual a 0");
            }
            break;
        default:
            Console.WriteLine("opcion salir");
            break;
    }

}while(opcion != 5);
