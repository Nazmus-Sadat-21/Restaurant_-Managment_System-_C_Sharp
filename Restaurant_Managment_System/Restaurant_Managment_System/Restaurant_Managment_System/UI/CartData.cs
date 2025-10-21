using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant_Managment_System.UI
{
    internal static class CartData
    {

        public static DataTable CartTable { get; set; }

        static CartData()
        {
            CartTable = new DataTable();
            CartTable.Columns.Add("ID", typeof(int));
            CartTable.Columns.Add("Name", typeof(string));
            CartTable.Columns.Add("Price", typeof(decimal));
            CartTable.Columns.Add("Quantity", typeof(int));
            CartTable.Columns.Add("Total", typeof(decimal));
        }

        public static void AddItem(int id, string name, decimal price, int quantity)
        {
            foreach (DataRow row in CartTable.Rows)
            {
                if ((int)row["ID"] == id)
                {
                    int qty = (int)row["Quantity"] + quantity;
                    row["Quantity"] = qty;
                    row["Total"] = qty * price;
                    return;
                }
            }

            CartTable.Rows.Add(id, name, price, quantity, price * quantity);
        }

        public static decimal GetGrandTotal()
        {
            decimal total = 0;
            foreach (DataRow row in CartTable.Rows)
            {
                total += (decimal)row["Total"];
            }
            return total;
        }
    }
}
