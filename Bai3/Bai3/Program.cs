using System;
using System.Collections;

class Bai3
{
    #region Enum Date
    //enum date
    //{
    //    hai =2,
    //    ba =3,
    //    tu =4,
    //    nam =5,
    //    sau =6,
    //    bay =7,
    //    chunhat =8
    //}
    #endregion Enum Date
    #region Struct TamGiac
    public struct TamGiac
    {
        public double a;
        public double b;
        public double c;
        public TamGiac(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }
        public double ChuVi()
        {
            return a + b + c;
        }
        public double DienTich()
        {
            double p = ChuVi() / 2;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }
    }
    #endregion Struct TamGiac

    static void changeValue(ref int x)
    {
        x++;
    }

    static int sum(params int[] values) { 
        int t =0;
        foreach (int val in values) { 
            t += val;
        }
        return t;
    }
    //Sets
        //ArrayList
        //List<T>
        //Dictionary<TKey, TValue>
        //HashSet<T>
        //Queue<T>
        //SortedSet<T>
        //Hashtable
        //Stack<T>
    static void Main(string[] args)
    {
        #region vd1
        //Console.WriteLine("Hello World!");
        //foreach (Date date in Enum.GetValues(typeof(Date)))
        //{
        //    Console.WriteLine($"{date} = {(int)date}");
        //}
        #endregion vd1
        #region vd2
        //TamGiac tg = new TamGiac(3, 4, 5);
        //double cv = tg.ChuVi();
        //double dt = tg.DienTich();
        //Console.WriteLine($"Chu vi: {cv}, Dien tich: {dt}");
        //Console.ReadKey();
        //TamGiac[] tamGiacs = new TamGiac[3];
        //tamGiacs[0] = new TamGiac(3, 4, 5);
        //tamGiacs[1] = tg;
        #endregion vd2
        #region Dimension Array
        int[,] arr = new int[3, 4] { { 1, 2, 3, 4 }, { 5, 6, 7, 8 }, { 9, 10, 11, 12 } };
        //for (int i = 0; i < arr.GetLength(0); i++)
        //{
        //    for (int j = 0; j < arr.GetLength(1); j++)
        //    {
        //        Console.Write(arr[i, j] + "\t");
        //    }
        //    Console.WriteLine();
        //}
        //foreach (int val in arr)
        //{
        //    Console.Write(val + "\t");
        //}
        #endregion Dimension Array
        #region Jagged Array
        int[][] jaggedArray = new int[3][];
        jaggedArray[0] = new int[] { 1, 2, 3 };
        jaggedArray[1] = new int[] { 4, 5 };
        jaggedArray[2] = new int[] { 6, 7, 8, 9 };
        //for (int i = 0; i < jaggedArray.Length; i++)
        //{
        //    for (int j = 0; j < jaggedArray[i].Length; j++)
        //    {
        //        Console.Write(jaggedArray[i][j] + "\t");
        //    }
        //    Console.WriteLine();
        //}
        #endregion Jagged Array
        #region Switch Expression
        //char N = 'A';
        //switch (N) {
        //    case 'A':
        //    case 'a':
        //    case 'E':
        //    case 'e':
        //    case 'I':
        //    case 'i':
        //    case 'O':
        //    case 'o':
        //    case 'U':
        //    case 'u':
        //        Console.WriteLine($"{N} la nguyen am");
        //        break;
        //    default:
        //        Console.WriteLine($"{N} la phu am");
        //        break;
        //}
        #endregion Switch Expression 
        #region ref
        //int a = 0;
        //changeValue(ref a);
        //Console.WriteLine(a);
        #endregion ref
        #region params
        //int s = sum(1, 2, 3, 4, 5);
        //Console.WriteLine(s);
        #endregion params
        #region arrayList
        //ArrayList list = new ArrayList();
        //TamGiac tg1 = new TamGiac(3, 4, 5);
        //list.Add(tg1);
        //TamGiac tg2;
        //list.Add(tg2 = new TamGiac(6, 8, 10));
        //foreach (TamGiac tg in list)
        //{
        //    Console.WriteLine($"Chu vi: {tg.ChuVi()}, Dien tich: {tg.DienTich()}");
        //}
        #endregion arrayList
        #region List<T>
        //List<TamGiac> list = new List<TamGiac>();
        //TamGiac tg1 = new TamGiac(3, 4, 5);
        //list.Add(tg1);
        //TamGiac tg2 = new TamGiac(6,8,10);
        //list.Add(tg2);
        //Console.WriteLine($"So luong tam giac: {list.Count}");
        //Console.WriteLine("a= {0}, b= {1}, c= {2}", list[0].a, list[0].b, list[0].c);
        #endregion List<T>
        #region Dictionary<TKey, TValue>
        Dictionary<String, TamGiac> dic = new Dictionary<string, TamGiac>();
        dic.Add("tg1", new TamGiac(3, 4, 5));
        dic.Add("tg2", new TamGiac(6, 8, 10));
        //foreach (var item in dic)
        //{
        //    Console.WriteLine($"{item.Key}: Chu vi= {item.Value.ChuVi()}, Dien tich= {item.Value.DienTich()}");
        //}
        //foreach (String key in dic.Keys)
        //{
        //    Console.WriteLine(key);
        //}
        #endregion Dictionary<TKey, TValue>
        #region DicEnumeration
        IDictionaryEnumerator e = dic.GetEnumerator();
        while (e.MoveNext())
        {
            Console.WriteLine($"{e.Key}: Chu vi= {((TamGiac)e.Value).ChuVi()}, Dien tich= {((TamGiac)e.Value).DienTich()}");
        }
    }
        #endregion DicEnumeration
}