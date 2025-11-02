using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace NooraniQaida.Models
{

    public class HistoryRecord
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // Stores the 0-based index of the last read page
        public int LastReadPageIndex { get; set; }

        // Stores the date/time of the last read action
        public DateTime LastReadDate { get; set; }
    }
}
