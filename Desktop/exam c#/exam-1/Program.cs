// 1
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int [a];
// int b = 0, cnt = 0;
// for(int i=0; i<a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
//     if(b == arr[i]) cnt++;
//     b = arr[i];
// }
// Console.WriteLine(cnt);

// 2
// int a = Convert.ToInt32(Console.ReadLine());
// int [] arr = new int [a];
// for(int i=0; i<a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// int b = Convert.ToInt32(Console.ReadLine());
// for(int i=0; i<a; i++)
// {
//     if(i == b) continue;
//     Console.Write(arr[i]+" ");
// }

// 3
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];
// int max = 0, min = 1000000000, med = 0, med1 = 0, med2 = 0;
// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for (int i = 0; i < a; i++)
// {
//     if (arr[i] > max) max = arr[i];
//     if (arr[i] < min) min = arr[i];
// }
// for (int i = 0; i < a; i++)
// {
//     if (arr[i] > min && arr[i] < max) med2 = arr[i];
//     if(med2>med1) med1 = med2; 
// }
// System.Console.WriteLine(med1);

// 4
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];
// for(int i=0; i<a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// for(int i=0; i<a; i++)
// {
//     if(arr[i] > 0) arr[i] = 0;
//     Console.Write(arr[i]+" ");
// }

// 5
// int cnt = 0;
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];
// for(int i=0; i<a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// int b = Convert.ToInt32(Console.ReadLine());
// for(int i=0; i<a; i++)
// {
//     if(arr[i] == b) cnt++;
// }
// System.Console.WriteLine(cnt);

// 6
// void Fibonacci(int a)
// {
//     int b = 0, c = 0, d = 0;
//     for(int i=0; i<=a; i++)
//     {
        
//         b = c + b;
//         c = b;
//         d = b + c;
//         System.Console.Write(d);
//     }
// }
// Fibonacci(5);

// 7
// int SumOfDigits(int a)
// {
//     int b = 0;
//     for(int i = a; i>0; i/=10)
//     {
//         b = b + i%10;
//     }
//     return b;
// }
// System.Console.WriteLine("The sum of the digits of the number 1234 is : " + SumOfDigits(1234));

// 8
// void Swap(ref int a, ref int b)
// {
//     int c = a;
//     a = b;
//     b = c;
// }

// 9
// void IncrementArrayElements(ref int[] arr, ref int n)
// {
    
// }

