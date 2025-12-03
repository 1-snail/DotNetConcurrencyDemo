using DotNetConcurrencyDemo.Utilitis;
using System.Diagnostics;

public class MultiplyMatrics
{

    public static void Execute()
    {
        int size = 1000;
        var matA = InitializeMatrics(200,size);
        var matB = InitializeMatrics(size,200);

        using(var e = new ExecuteTime("循环执行"))
        {
            
            MultiplyMatricsSequential(matA,matB,out double[,] result);

        }

        using(var e = new ExecuteTime("并行执行"))
        {
            MultiplyMatricsParallel(matA,matB);
        }

       
    }

    /// <summary>
    /// 非并行循环
    /// </summary>
    /// <param name="matA"></param>
    /// <param name="matB"></param>
    /// <param name="matResult"></param>
    static void MultiplyMatricsSequential(double[,] matA,double[,] matB, out double[,] matResult)
    {
        
        int matARow = matA.GetLength(0);
        int matACol = matA.GetLength(1);
        int matBCol = matB.GetLength(1);
        
        matResult = new double[matARow,matBCol];
        for (int i = 0; i < matARow; i++)
        {
            for (int j = 0; j < matBCol; j++)
            {
                double temp = 0;
                for (int k = 0; k < matACol; k++)
                {
                    temp += matA[i,k] * matB[k,j];
                }
                matResult[i,j]=temp;
            }
        }

    }

    /// <summary>
    /// 并行循环
    /// </summary>
    /// <param name="matA"></param>
    /// <param name="matB"></param>
    /// <returns></returns>
    public static double[,]  MultiplyMatricsParallel(double[,] matA,double[,] matB)
    {
        int matARow = matA.GetLength(0);
        int matACol = matA.GetLength(1);
        int matBCol = matB.GetLength(1);
        var matResult = new double[matARow,matBCol];

        try
        {
            
            Parallel.For(0, matARow, i =>
            {
                for (int j = 0; j < matBCol; j++)
                {
                    double temp = 0;
                    for (int k = 0; k < matACol; k++)
                    {
                        temp += matA[i,k] * matB[k,j];
                    }
                    matResult[i,j]=temp;
                }
            });

        }
        catch(AggregateException ae)
        {
            foreach (var ex in ae.InnerExceptions)
            {
                
            }
        }
        return matResult;
    }

    /// <summary>
    /// 初始化矩阵
    /// </summary>
    /// <param name="row"></param>
    /// <param name="col"></param>
    /// <returns></returns>
    static double[,] InitializeMatrics(int row,int col)
    {
        Random random =new Random();
        var matric=new double[row,col];
        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < col; j++)
            {
                matric[i,j] = random.Next(100);
            }
        }
        return matric;
    }

    /// <summary>
    /// 展示矩阵
    /// </summary>
    /// <param name="matrics"></param>
    static void ShowMatrics(double[,] matrics)
    {
        System.Console.Write(" [ ");
        for (int i = 0; i < matrics.GetLength(0); i++)
        {
            for (int j = 0; j < matrics.GetLength(1); j++)
            {
                System.Console.Write($"{matrics[i,j]}");
                if(i != matrics.GetLength(0)-1 && j != matrics.GetLength(1))
                {
                    System.Console.Write($" , ");
                }
            }
            System.Console.Write("\n  ");
        }
        System.Console.Write(" ] ");
    }
}