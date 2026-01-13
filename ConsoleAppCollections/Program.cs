
using System.Collections;

namespace ConsoleAppCollections
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* #region ArraList() --LIST
             //new ArrayList
             IList arrList =new ArrayList();//Ilist is an parent class of the interface
             //add Elements
             arrList.Add(101);
             arrList.Add("sanjay");
             arrList.Add(true);
             arrList.Add(DateTime.Now);

             //print --Loop through
             foreach (object item in arrList)
             {
                 Console.WriteLine(item);
             }
             arrList.RemoveAt(2);//remove at index 2
             Console.WriteLine("After removing index 2");
             //print --Loop through
             foreach (object item in arrList)
             {
                 Console.WriteLine(item);
             }
             #endregion*/
            #region HASH TABLE
            /*
                        Hashtable myHTable = new Hashtable();
                        //add element
                        myHTable.Add("nameOne","Asbhar");
                        myHTable.Add("nameTwo", "Abhi");
                        myHTable.Add("nameThree", "Subi");
                        myHTable.Add("nameFour", "Bibi");
                        //printing
                        foreach (DictionaryEntry item in myHTable)
                        {
                            Console.WriteLine(item.Key+" "+item.Value);
                        }
            */
            #endregion

            #region List
            /*List<int> myList=new List<int>();

            //adding elements
            myList.Add(101);
            myList.Add(102);
            myList.Add(110);
            myList.Add(100);
            myList.Add(10);

            //traversing through the list
            foreach (int item in myList)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("After Sorting");
            myList.Sort();//sorting
            //traversing through
            foreach (int item in myList)
            {
                Console.WriteLine(item);
            }
            */
            #endregion
            #region Dictionary //dictionary only accepts unique keys but doesn't matter values

            IDictionary<int, string> myDict = new Dictionary<int, string>();
            //adding values to Ditionay
            myDict.Add(1, "abhi");
            myDict.Add(2, "subi");
            myDict.Add(3, "sibi");
            myDict.Add(4, "bibi");

            //traversing through the dictionary
            foreach (KeyValuePair<int, string>kvpair in myDict)
            {
                Console.WriteLine(kvpair.Key+" "+kvpair.Value);
            }
            #endregion

            Console.WriteLine("Press any to exit!!!...");
            Console.ReadKey();

        }
    }
}
