using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4
{
    internal class Collections
    {
        /// <summary> 
        /// Kiểu tập hợp ArrayList 
        /// </summary> 
        /// <param name="i">int</param> 
        /// <param name="diem">double</param> 
        /// <param name="hoten">String</param> 
        static void MyStringCollection(params String[] value)
        {
            StringCollection list = new StringCollection();
            foreach (String item in value)
                list.Add(item);

            for (int k = 0; k < list.Count; k++)
                Console.WriteLine(list[k]);
        }
        static void MyArrayList(params object[] value)
        {
            ArrayList list = new ArrayList();
            foreach (object item in value)
                list.Add(item);

            for (int k = 0; k < list.Count; k++)
                Console.WriteLine(list[k]);
        }
        static void MySortedList(params object[] value)
        {
            SortedList list = new SortedList();
            int i = 0;
            foreach (object item in value)
                list.Add((object)i, item);

            for (int k = 0; k < list.Count; k++)
                Console.WriteLine(list[k]);
        }
        public static void Run(string[] args)
        {

            string[] name = { "Ha Giang", "Ha Nam", "Ha Noi", "Ha Tay" };
            for (IEnumerator e = name.GetEnumerator(); e.MoveNext(); Console.WriteLine(e.Current)) ;

            foreach (string s in name)
                Console.WriteLine(s);

            int i = 100;
            float f = 99.99f;
            ArrayList arraylist = new ArrayList();
            arraylist.Add("Ha Nam");
            arraylist.Add(i);
            arraylist.Add(f);
            for (int index = 0; index < arraylist.Count; index++)
                Console.WriteLine(arraylist[index]);


            StringDictionary strListDictionary = new StringDictionary();
            strListDictionary.Add("A", "Ha Nam");
            strListDictionary.Add("B", "Ha Giang");
            strListDictionary.Add("C", "Ha Noi");

            foreach (DictionaryEntry d in strListDictionary)
                Console.WriteLine("Key: {0} ==> Value: {1}", d.Key, d.Value);


            Console.ReadKey();
        }
    }
}
