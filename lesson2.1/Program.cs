int [,] matrix= {{1,2},
                 {3,4}  };
                
Console.WriteLine($"Element at (0,1): {matrix[0,1]}");
//jagged array
int[][] jagged = new int [2][];
jagged[0] = new int[] {1,2,3};
jagged[1] = new int[] {4,5};
Console.WriteLine($"Element at jagged[1][1]: {jagged[1][1]}");