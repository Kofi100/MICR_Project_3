using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Linq;

namespace BusinessLogic
{
    public class CSVWriter : IWriter
    {
        #region IWriter Members
        /// <summary>
        /// Converts Data Table to CSV format
        /// </summary>
        /// <param name="inputData"></param>
        public byte[] Write(List<dynamic> inputData)
        {
            byte[] fileByte = null!;

            if (inputData != null && inputData.Count > 0)
            {
                var Columns = ((IDictionary<string, object>)inputData[0]).Keys.ToList();
                int ColumnCount = Columns.Count;
                int RowCount = inputData.Count;
                using (MemoryStream outputData = new MemoryStream())
                {            
                    using (StreamWriter sw = new StreamWriter(outputData))
                    {
                        //Write CSV file header
                        StringBuilder sb = new StringBuilder();
                        if (IsWriteHeader)
                        {
                            for (int i = 0; i < ColumnCount; i++)
                            {
                                if (i < (ColumnCount - 1))
                                {
                                    sb.Append(Columns[i] + ",");
                                }
                                else
                                {
                                    sb.Append(Columns[i]);
                                }
                            }
                            sw.WriteLine(sb.ToString());
                        }
                        //Write CSV file content
                        sb.Remove(0, sb.Length);
                        for (int i = 0; i < RowCount; i++)
                        {
                            var row = (IDictionary<string, object>)inputData[i];
                            for (int j = 0; j < ColumnCount; j++)
                            {
                                //string data = (row[Columns[j]] is null) ? "" : row[Columns[j]].ToString();
                                string? data = (row[Columns[j]] is null) ? "" : row[Columns[j]].ToString();
                                if (j < (ColumnCount - 1))
                                {
                                    sb.Append((data!.Contains(',') ? "\"" + data + "\"" : data) + ",");

                                }
                                else
                                {
                                    sb.Append((data!.Contains(',') ? "\"" + data + "\"" : data));
                                }
                            }
                            sw.WriteLine(sb.ToString());
                            sb.Remove(0, sb.Length);
                        }
                        sw.Flush();
                        outputData.Flush();
                        fileByte = outputData.ToArray();
                    }
                }
            }
            return fileByte;
        }

        //Auto-Generated Property
        public bool IsWriteHeader { get; set; }
        #endregion
    }
}
