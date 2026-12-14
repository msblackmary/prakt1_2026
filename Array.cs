using System.Data;

namespace практ1
{
    
    public static class VisualArray
    {
        
        public static DataTable ToDataTable(int[] mas)
        {
            
            DataTable table = new DataTable();

           
            table.Columns.Add("Значение", typeof(int));

            
            for (int i = 0; i < mas.Length; i++)
            {
                
                table.Rows.Add(mas[i]);
            }

            
            return table;
        }
    }
}