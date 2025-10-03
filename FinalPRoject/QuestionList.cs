using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.IO;
using System.Collections.Generic;

namespace FinalPRoject
{
    internal class QuestionList : List<Question>
    {
        public string LogFilePath { get; set; }

        public new void Add(Question item)
        {
            // First, add the item to the list as usual.
            base.Add(item);

            // Then, write the question's details to the log file.
            using (StreamWriter writer = File.AppendText(LogFilePath))
            {
                writer.WriteLine("--- New Question Added ---");
                writer.WriteLine($"Header: {item.Header}");
                writer.WriteLine($"Body: {item.Body}");
                writer.WriteLine($"Marks: {item.Marks}");
                writer.WriteLine("--------------------------");
            }
        }
    }
}