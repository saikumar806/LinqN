using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqN
{
    /*
     * LINQ :Language integrated query .
     * it is a powerful feature in c# that lets query data direct
     * within the language.
     * Wehter its from arrays,collections,database.
     * xml, or any other source. it was
     * introduced in .net framework 3.5 and visual studio 2008.
     * 
     * Type safe and compile time checked.
     * works with Ienumerable and IQuerable
     * Supports both query and syntax and method Syntax.
     * 
     * Linq allows developrs to write queries to retrieve ,manippulate,a
     * and transform different data sources such as databases ,collections,xml 
     * and in memory objects .
     * 
     * Linq to Objects: Works with in memory collections like arrays, lists.
     * 
     * Linq to SQl:Queries SQL server database.
     * 
     * Linqto XML:Reads and writesXML data.
     * 
     * Linq to Entities: Works with entity framework modesl
     * 
     * Lint to Dataset:Queries ADO.net datasets.
     */
    internal class Program
    {
        static void Main(string[] args)
        {
            //List<string> Comments = new List<string>
            //{
            //    "It is a great video",
            //    "Good Explanation",
            //    "Nice visuals",
            //    "LinQ"
            //};
            //var filtered=from comment in Comments
            //             where comment.Contains("LinQ")
            //             select comment;
            //Console.WriteLine("filtered comments");
            //Console.WriteLine(filtered);
            //foreach (var comment in filtered)
            //{
            //    Console.WriteLine(comment);
            //}

            //Linq To objects: allows to query in memory collections like arrays
            /*
             * lists or any type. that Implements IEnumerable<T>/
             * Its perfect for filtering,sorting, grouping and transforming data 
             * without needing a database or external source.
             * 
             * Linq To Objects: provies developer with the means to
             * conduct queries against an in memory collection of objects.
             * 
             * It is Readable ,declarative syntax replaces complex loops.
             * it is efficient ,built in filtering ,ordering
             * and grouping.
             * Portable: Works across any 
             * IEnumerable<T> collection.
             * 
             * IEnumerable :System.Collection
             * it is client side filtering after data is loaded.
             * In memory collections like lists,arrays etc.
             * Slower performance for large datasets.
             * Best for Linq to Objects.
             * 
             * Iquerable:System.Linq
             * It is server side filtering before data is loaded.
             * Remote data sources like databases.
             * Faset for large datasets due to query optimization.
             * Linq to SQl /Entity Framework.
             * 
             */

            string[] tools = { "Table", "Screw", "Planer", "Jointer", "Drill", "sander" };
            //Linq ro Object Query
            var filteredtools=from t in tools
                              where t.StartsWith("P")
                              select t;
            Console.WriteLine("Tool string with P");
            foreach (var tool in filteredtools)
            {
                Console.WriteLine(tool);

            }
        }
    }
}
