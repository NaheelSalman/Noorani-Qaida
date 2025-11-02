using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NooraniQaida.Models;
// Services/ReadingHistoryService.cs (New File)
using SQLite;
using System.IO;
using System.Threading.Tasks;
using NooraniQaida.Context;

namespace NooraniQaida.Services
{

    public class ReadingHistoryService
    {
        private SQLiteAsyncConnection _database;

        private async Task Init()
        {
            if (_database != null)
                return;

            // Use the path defined in Constants.cs
            _database = new SQLiteAsyncConnection(Constants.DatabasePath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

            // Create the table if it doesn't exist
            await _database.CreateTableAsync<HistoryRecord>();
        }

        // Get the single, most recent history record
        public async Task<HistoryRecord> GetLastHistoryAsync()
        {
            await Init();
            // Since we only track the latest read, we can just grab the top entry, 
            // assuming we only ever keep one record (or the one with the highest ID).
            // Here, we just take the first, assuming we use Update/InsertOrReplace.
            return await _database.Table<HistoryRecord>().OrderByDescending(x => x.LastReadDate).FirstOrDefaultAsync();
        }

        // Insert a new record or update the existing one
        public async Task SaveHistoryAsync(int pageIndex)
        {
            await Init();

            // Retrieve the current history record (we will only keep one)
            var existingRecord = await _database.Table<HistoryRecord>().FirstOrDefaultAsync();

            if (existingRecord == null)
            {
                // Insert new record
                var newRecord = new HistoryRecord
                {
                    LastReadPageIndex = pageIndex,
                    LastReadDate = DateTime.Now
                };
                await _database.InsertAsync(newRecord);
            }
            else
            {
                // Update existing record
                existingRecord.LastReadPageIndex = pageIndex;
                existingRecord.LastReadDate = DateTime.Now;
                await _database.UpdateAsync(existingRecord);
            }
        }

        // Used by the Start Reading button to clear history (start from page 1)
        public async Task ClearHistoryAsync()
        {
            await Init();
            await _database.DeleteAllAsync<HistoryRecord>();
        }
    }
}
