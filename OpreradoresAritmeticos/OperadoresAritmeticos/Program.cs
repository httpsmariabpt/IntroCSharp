//Operadores Aritmeticos

/* 
  + = soma 
  - = subtração 
  * = multplicação 
  / = divisão 

*/

//entradas dos dados 
int soma = 2 + 2;
int subtracao = 10 - 5;
int multiplicacao = 3 * 7;
double divisao = 3 / 2.5;

//saida dos daddos 
Console.WriteLine($"2 + 2 = {soma}");
Console.WriteLine($"10 - 5 = {subtracao}");
Console.WriteLine($"3 * 7 = {multiplicacao}");
Console.WriteLine($"3 / 2.5 = {divisao}");

//utilizando operadores aritmeticos com variaveis 
int num1, num2, resultado;
Console.WriteLine("insira a primeira Nota");
num1 = Convert.ToInt16(Console.ReadLine());

Console.WriteLine("Insira a segunda Nota");
num2 = Convert.ToInt16(Console.ReadLine());

resultado = num1 + num2;
Console.WriteLine($"A soma das notas é: {resultado}");
