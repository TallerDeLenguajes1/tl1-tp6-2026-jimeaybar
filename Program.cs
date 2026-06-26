// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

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

//Ejercicio 4

Console.WriteLine("Ingrese una cadena de texto");
string cadena1 = Console.ReadLine();
int longitud = cadena1.Length;

Console.WriteLine("Ingrese una segunda cadena de texto");
string cadena2 = Console.ReadLine();
string concatenacion = cadena1 + cadena2;

Console.WriteLine("Ingrese la posicion inicial de la subcadena");
int inicio;
string buff6 = Console.ReadLine();
int.TryParse(buff6, out inicio);

Console.WriteLine("Ingrese la cantidad de caracteres a extraer");
string buff7 = Console.ReadLine();
int cantidad;
int.TryParse(buff7, out cantidad);

if(cantidad >=0 && inicio + cantidad <= cadena1.Length)
{
    string subcadena = cadena1.Substring(inicio, cantidad);
    Console.WriteLine($"Subcadena extraida: {subcantidad}");
}else
{
    Console.WriteLine("La posicion inicial o cantidad de caracteres a extraer excedientes");
}
int opcion2;
Console.WriteLine(" ");
    Console.WriteLine("****CALCULADORA****");
    Console.WriteLine("1.SUMA");
    Console.WriteLine("2.RESTA");
    Console.WriteLine("3.MULTIPLICACION");
    Console.WriteLine("4.DIVICION");
    Console.WriteLine("5.SALIR");
    Console.WriteLine("Elija una opcion:");
    string buff8 = Console.ReadLine();
    int.TryParse(buff8, out opcion2);

        Console.WriteLine("Ingrese un numero:");
        int num1;
        string buff9 = Console.ReadLine();
        int.TryParse(buff9 , out num1);

        Console.WriteLine("ingrese otro numero:");
        int num2;
        string buff10 = Console.ReadLine();
        int.TryParse(buff10, out num2);
    

    switch (opcion2)
    {
        case 1:
            int suma = num1 + num2;
            Console.WriteLine($"la suma de {num1} y de {num2} es igual a: {suma}");
            break;
        case 2:
            int resta = num1 - num2;
            Console.WriteLine($"la resta de {num1} y de {num2} es igual a: {resta}");
            break;
        case 3:
            int mult = num1 * num2;
            Console.WriteLine($"la multiplicacion  de {num1} y de {num2} es igual a: {mult}");
            break;
        case 4:
            float division;
            if (num2 != 0)
            {
                division =(float)num1 / num2;
                Console.WriteLine($"la division de {num1} y de {num2} es igual a: {division}");
            }
            else
            {
                Console.WriteLine("num2 es igual a 0");
            }
            break;
        default:
            Console.WriteLine("opcion salir");
            break;

    }

    foreach (char caracter in cadena1)
    {
        Console.WriteLine(caracter);
    }

Console.WriteLine("Ingrese una ocurrencia de una palabra determinada: ");
string ocuurencia = Console.ReadLine();

int posicionOcurrencia = cadena1.IndexOf(ocurrencia);
Console.WriteLine($"La cadena '{cadena1} se encuentra en la posicion: {posicionOcurrencia}'");

string CadenaMayuscula = cadena1.ToUpper();
string CadenaMinuscula = cadena1.ToLower();

Console.WriteLine(CadenaMayuscula);
Console.WriteLine(CadenaMinuscula);

Console.WriteLine("Ingrese caracteres separadores ( , / ; .");
string separador = Console.ReadLine();

string[] partes = cadena1.Split(separador);

foreach (string parte in partes)
{
    Console.WriteLine(parte);
}

Console.WriteLine("Ingrese una operacion a resolver en texto (elemplo: 582+2)");
string operacion = Console.ReadLine();
char signo = '\0';

foreach( char operador in operacion)
{
    if(operador == '+' || operador == '-' || operador == '*' || operador == '/')
    {
        signo = operador;
        break;
    }
}

string[] partesOperacion = operacion.Split(signo);

if(partesOperacion.Length == 2)
{
    int num01 = int.Parse(partesOperacion[0]);
    int num02 = int.Parse(partesOperacion[1]);
    int resul = 0;

    switch (signo)
    {
        case '+':
            resul = num01 + num02;
            break;
        case '-':
            resul = num01 - num02;
            break;
        case '*':
            resul = num01 * num02;
            break;
        case '/':
            resul = num02 != 0 ? num01 / num02 : 0;
            break;
    }

    Console.WriteLine("Resultado: " + resul);
}else
{
    Console.WriteLine("Formato incorrecto.");
}