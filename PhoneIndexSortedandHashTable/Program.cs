namespace PhoneIndexSortedandHashTable
{
    internal class Program
    {
        static void Main(string[] args)
        {

            SortedList<string, string> PhoneIndex = new SortedList<string, string>();

            //adding phone idexes
            PhoneIndex.Add("mira","9444685973");
            PhoneIndex.Add("Ishida", "9444684963");
            PhoneIndex.Add("mori", "9444685966");
            PhoneIndex.Add("brotha", "944468563");


            //printing all indexes
            Console.WriteLine("Phone Index:");
            foreach (var entry in PhoneIndex)
            {
                Console.WriteLine($"Name: {entry.Key}, Phone Number: {entry.Value}");
            }
            Console.ReadKey();

        }
    }
}
