// 1
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];
// for(int i = 0; i<a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// foreach (var item in arr)
// {
//     System.Console.WriteLine(item);
// }

// 2
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];
// for(int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// Console.WriteLine(arr[0]);

// 3
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];
// for(int i = 0; i < a; i++)
// {
//     Convert.ToInt32(Console.ReadLine());
// }
// System.Console.WriteLine(arr.Length);

// 4
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];

// for(int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i = 0; i < a; i++)
// {
//     if(arr[i]%2 % 2 != 0)
//     {
//         Console.WriteLine(i);
//     }
// }

// 5
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];
// var b = 0;

// for (int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
//     b += arr[i];
// }

// Console.WriteLine(b);

// 6
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];

// for(int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i = 0; i < a; i++)
// {
//     if(arr[i] % 2 == 0)
//     {
//         System.Console.WriteLine(arr[i]);
//     }
// }

// 7
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];

// for(int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i = 0; i < a; i++)
// {
//     if(arr[i] % 2 != 0)
//     {
//         System.Console.WriteLine(arr[i]);
//     }
// }

// 8
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];
// var c = 10000000000;

// for(int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i = 0; i < a; i++)
// {
//     if(arr[i] < c) c = arr[i];
// }
// System.Console.WriteLine(c);

// 9
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];

// for(int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i = 0; i < a; i++)
// {
//     if(arr[i] > 0)
//     {
//         arr[i] = 0;
//     }
//     System.Console.WriteLine(arr[i]);
// }

// 10
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];

// for(int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// for(int i = a - 1; i >= 0; i--)
// {
//     System.Console.WriteLine(arr[i]);
// }

// 11
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];
// double b = -1000000000;

// for(int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
//     if(arr[i] > b) b = arr[i];
// }
// System.Console.WriteLine(b);

// 12
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];

// for(int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }
// int b = Convert.ToInt32(Console.ReadLine());
// int c = 0;

// for(int i = 0; i < a; i++)
// {
//     if(arr[i] == b)c++;
// }

// System.Console.WriteLine(c);

// 13
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];

// for(int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// double b = 1;
// for(int i = 0; i < a-1; i++)
// {
//     b*= arr[i];
//     Console.Write(arr[i] + "*");
// }
// int c = arr.Length;
// System.Console.WriteLine(c + "=" + b*c);

// 14
// int a = Convert.ToInt32(Console.ReadLine());
// int[] arr = new int[a];

// for(int i = 0; i < a; i++)
// {
//     arr[i] = Convert.ToInt32(Console.ReadLine());
// }

// int b = 0;
// for(int i = 0; i < a; i++)
// {
//     if(arr[i] > 0 && b > 0)
//     {
//         System.Console.WriteLine("Yes");
//         break;
//     }
//     else
//     {
//         System.Console.WriteLine("No");
//         break;
//     }
//     b = arr[i];
// }