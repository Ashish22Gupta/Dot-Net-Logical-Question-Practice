//Pair with Given Sum
//arr = {2, 4, 3, 5, 7, 8}, target 9 → (2,7), (4,5)

using System;
namespace HelloWorld;
class Program
{
    public static void Main(string[] args){
		int[] arr = {2, 4, 3, 5, 7, 8};
		int i, j, arrLength=0, target = 9;
		
		foreach (int num in arr){
			arrLength++;
		}

		for(i=0;i<arrLength;i++){
			for(j=0;j<i;j++){
				if(arr[i]+arr[j]==target){
					Console.WriteLine(arr[i]+" + "+arr[j]+" = "+target);
				}
			}
		}
	}
}
