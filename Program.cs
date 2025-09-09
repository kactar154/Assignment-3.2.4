//4. Write a function that takes 4 numbers as input to calculate the total and average.
//(Make use of params array to pass arguments and out parameters to return both total and average to main method).





using System.Diagnostics.CodeAnalysis;
using System.Security;
Console.WriteLine("Enter in 4 numbers");
int input1 = Convert.ToInt32(Console.ReadLine());
int input2 = Convert.ToInt32(Console.ReadLine());
int input3 = Convert.ToInt32(Console.ReadLine());
int input4 = Convert.ToInt32(Console.ReadLine());

void GetSum(int a,int b, int c, int d, out int average, out int total)
{
    total = a + b + c + d;
    average = a + b + c + d / 4;
    Console.WriteLine($"The average of {a},{b},{c},{d}, is {average}");
    Console.WriteLine($"The total is {total}");

}


GetSum(input1,input2, input3, input4,out int average,out int total);


