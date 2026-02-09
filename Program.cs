// Console.WriteLine("Escreva seu nome");
// string nome1 = Console.ReadLine();

// Console.WriteLine("Escreva sua idade");
// int idade1 = int.Parse(Console.ReadLine());

// Console.WriteLine("Escreva seu nome");
// string nome2 = Console.ReadLine();

// Console.WriteLine("Escreva sua idade");
// int idade2 = int.Parse(Console.ReadLine());

// if (idade1 > idade2)
// {
//     Console.WriteLine($"A pessoa mais velha é: {nome1}");
// }
// else if (idade1 == idade2)
// {
//     Console.WriteLine("Empate");
// }
// else if (idade2 > idade1)
// {
//     Console.WriteLine($"A pessoa mais velha é: {nome2}");
// }



// Console.WriteLine("Entre com seu usuário");
// string usuario = Console.ReadLine();

// Console.WriteLine("Entre com sua senha");
// string senha = Console.ReadLine();

// int tentativas = 3;

// if (usuario == "admin" && senha == "1234")
// {
//     Console.WriteLine("Usuário logado");
// }
// else
// {
//     for (int i = 0; i < 2; i++)
//     {
//         Console.WriteLine("senha ou usuário invalidos");

//         Console.WriteLine("Entre com seu usuário");
//         usuario = Console.ReadLine();
//         Console.WriteLine("Entre com sua senha");
//         senha = Console.ReadLine();

//         if (usuario == "admin" && senha == "1234")
//         {
//             Console.WriteLine("Usuário logado");
//             break;
//         }
//     }
// }




// ATIVIDADES
//1
// Console.WriteLine("Escreva o primeiro numero");
// double num1= double.Parse(Console.ReadLine());

// Console.WriteLine("Escreva o segundo numero");
// double num2= double.Parse(Console.ReadLine());

// double soma = num1 + num2;
// Console.WriteLine($"A soma dos numeros é: {soma}");

// double subtracao = num1 - num2;
// Console.WriteLine($"A subtração dos numeros é: {subtracao}");

// double divisao = num1 / num2;
// Console.WriteLine($"A divisao dos numeros é: {divisao}");

// double multiplicacao = num1 * num2;
// Console.WriteLine($"A multiplicação dos numeros é: {multiplicacao}");


//2
// Console.WriteLine("Escreva o numero");
// double numero = double.Parse(Console.ReadLine());

// Console.WriteLine("Dobro: " + (numero * 2));
// Console.WriteLine("Triplo: " + (numero * 3));


//3
// Console.WriteLine("Escreva seu nome:");
// string nome = Console.ReadLine();

// Console.WriteLine($"Seja muito bem-vindo(a), {nome}! Espero que você tenha uma ótima experiência!");

//4
// Console.WriteLine("Escreva sua idade para saber quantos anos você terá em 10 anos");
// int idade = int.Parse(Console.ReadLine());

// int idadeaMais= idade + 10;
// Console.WriteLine($"Em 10 anos você terá {idadeaMais} anos");


//5
// Console.Write("Digite um número: ");
// int numero = int.Parse(Console.ReadLine());

// if (numero % 2 == 0)
// {
//     Console.WriteLine("O número é PAR");
// }
// else
// {
//     Console.WriteLine("O número é ÍMPAR");
// }


//6
// Console.WriteLine("Escreva um número:");
// int numero1 = int.Parse(Console.ReadLine());

// Console.WriteLine("Escreva outro número:");
// int numero2 = int.Parse(Console.ReadLine());

// if (numero1 > numero2)
// {
//     Console.WriteLine($"O número maior é: {numero1}");
// }
// else if (numero1 < numero2)
// {
//     Console.WriteLine($"O número maior é: {numero2}");
// }
// else 
// {
//     Console.WriteLine("Os números são iguais");
// }


//7
// Console.WriteLine("Escreva sua nota");
// double nota =  double.Parse(Console.ReadLine());

// if (nota >= 7)
// {
//     Console.WriteLine("Aprovado");
// }

// else if (nota >= 5)
// {
//     Console.WriteLine("recuperação");
// }

// else
// {
//     Console.WriteLine("Reprovado");
// }


//8
// Console.WriteLine("digite sua idade");
// int idade = int.Parse(Console.ReadLine());

// if(idade < 18)
// {
//     Console.WriteLine("Você é menor de idade");
// }
// else if(idade < 60)
// {
//     Console.WriteLine("Você é adulto");
// }
// else 
// {
//     Console.WriteLine("Você é idoso");
// }


//9
// Console.WriteLine("digite o numero");
// int numero = int.Parse(Console.ReadLine());

// if(numero < 0)
// {
//     Console.WriteLine("Negativo");
// }
// else if(numero > 0)
// {
//     Console.WriteLine("Positivo");
// }
// else 
// {
//     Console.WriteLine("zero");
// }


//10
// for ( int i = 1; i <= 10; i++)
// {
//     Console.WriteLine(i);
// }


//11
// for(int i = 2; i <= 50; i += 2)
// {
//     Console.WriteLine(i);
// }


//12
// Console.WriteLine("Escreva seu numero");
// int n = int.Parse(Console.ReadLine());

// for(int i = 1; i <= 10; i ++)
// {
//     Console.WriteLine($"{n} X {i} = {n * i}");
// }


//13
// int soma = 0;

// Console.WriteLine("Escreva seus numeros(0 para parar)");
// int numero = int.Parse(Console.ReadLine());

// while (numero != 0)
// {
//     soma += numero;

//     Console.Write("Digite um número (0 para parar): ");
//     numero = int.Parse(Console.ReadLine());
// }

// Console.WriteLine("Soma total: " + soma);


//14
// int positivos = 0;

// for (int i = 1; i <= 5; i++)
// {
//     Console.Write($"Digite o {i}º número: ");
//     int numero = int.Parse(Console.ReadLine());

//     if (numero > 0)
//     {
//         positivos++;
//     }
// }

// Console.WriteLine("Você digitou " + positivos + " números positivos.");


//15
// Console.WriteLine("1-somar");
// Console.WriteLine("2-subtrair");
// Console.WriteLine("3-multiplicar");
// Console.WriteLine("4-dividir");
// int opcao = int.Parse(Console.ReadLine());

// Console.Write("Digite o primeiro número: ");
// double n1 = double.Parse(Console.ReadLine());

// Console.Write("Digite o segundo número: ");
// double n2 = double.Parse(Console.ReadLine());

// switch (opcao)
// {
//     case 1:
//         Console.WriteLine("Resultado: " + (n1 + n2));
//         break;

//     case 2:
//         Console.WriteLine("Resultado: " + (n1 - n2));
//         break;

//     case 3:
//         Console.WriteLine("Resultado: " + (n1 * n2));
//         break;

//     case 4:
//         if (n2 != 0)
//             Console.WriteLine("Resultado: " + (n1 / n2));
//         else
//             Console.WriteLine("Não é possível dividir por zero.");
//         break;

//     default:
//         Console.WriteLine("Opção inválida.");
//         break;
// }


//16
// Console.WriteLine("escreva um numero de 1 a 7: ");
// int numero = int.Parse(Console.ReadLine());

// switch (numero)
// {
//     case 1:
//         Console.WriteLine("Domingo");
//         break;
//     case 2:
//         Console.WriteLine("segunda-feira");
//         break;
//     case 3:
//         Console.WriteLine("Teça-feira");
//         break;
//     case 4:
//         Console.WriteLine("Quarta-feira");
//         break;
//     case 5:
//         Console.WriteLine("Quinta-feira");
//         break;
//     case 6:
//         Console.WriteLine("Sexta-feira");
//         break;
//     case 7:
//         Console.WriteLine("Sabado");
//         break;
// }


//17
// Console.Write("Escolha um = 1-Alimento, 2-Bebida, 3-Limpeza ");
// int codigo = int.Parse(Console.ReadLine());

// switch (codigo)
// {
//     case 1:
//         Console.WriteLine("Categoria: Alimento");
//         break;
//     case 2:
//         Console.WriteLine("Categoria: Bebida");
//         break;
//     case 3:
//         Console.WriteLine("Categoria: Limpeza");
//         break;
//     default:
//         Console.WriteLine("Código inválido!");
//         break;
// }


//18
// int soma = 0;
// int maior = 0;
// int numero;

// for (int i = 1; i <= 10; i++)
// {
//     Console.Write($"Digite o {i}º número: ");
//     numero = int.Parse(Console.ReadLine());

//     soma += numero;
//     if (numero > maior)
//     {
//         maior = numero;
//     }
// }
//     double media = soma / 10.0;

//     Console.WriteLine("Soma: " + soma);
//     Console.WriteLine("Média: " + media);
//     Console.WriteLine("Maior número: " + maior);


//19
// int soma = 0;
// int contador = 0;
// int idade;

// Console.Write("Digite uma idade (valor negativo para sair): ");
// idade = int.Parse(Console.ReadLine());

// while (idade >= 0)
// {
//     soma += idade;
//     contador++;

//     Console.Write("Digite outra idade (valor negativo para sair): ");
//     idade = int.Parse(Console.ReadLine());
// }

// if (contador > 0)
// {
//     double media = (double)soma / contador;
//     Console.WriteLine("\nMédia das idades: " + media);
// }
// else
// {
//     Console.WriteLine("\nNenhuma idade válida foi digitada.");
// }

