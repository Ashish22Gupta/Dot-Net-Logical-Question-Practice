//Move Zeros to End
//arr = {0, 1, 0, 3, 12} → {1, 3, 12, 0, 0}

using System;
namespace HelloWorld;
class Program
{
    public static void Main(string[] args){
	    int[] arr = {0, 1, 0, 3, 12};
	    int i, j=0, arrLength=0, temp;
			
		foreach (int num in arr){
			arrLength++;
		}

		Console.WriteLine("Array Before Moving Zero in end");
		for(i=0;i<arrLength;i++){
			Console.Write(arr[i]+" ");
		}

		for(i=0;i<arrLength;i++){
			if(arr[i]!=0){
				temp = arr[i];
				arr[i]=arr[j];
				arr[j]=temp;
				j++;
			}
		}

		Console.WriteLine("\n\nArray After Moving Zero in end");
		for(i=0;i<arrLength;i++){
			Console.Write(arr[i]+" ");
		}
	}
}
