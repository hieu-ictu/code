using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace passLDB
{
    class DB
    {
        private static OracleConnection conn;
        private static OracleCommand cmd;
        //private static OracleDataAdapter add;
        private static DataTable dt;

        public static void open_conn()
        {
            string string_conn = "Data Source = (DESCRIPTION = (ADDRESS_LIST = (ADDRESS = (PROTOCOL = TCP)(HOST = 10.220.99.135)(PORT = 1527)))(CONNECT_DATA = (SID = vnsfc)(SERVER = DEDICATED))); User ID = sfis1; Password = dog2007#!";
            conn = new OracleConnection(string_conn);
            try
            {
                conn.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public static void close_conn()
        {
            if (conn != null)
            {
                conn.Close();
            }
        }

        public static DataTable fill_data(string sql)
        {
            open_conn();
            OracleDataAdapter add = new OracleDataAdapter(sql, conn);
            dt = new DataTable();
            try
            {
                add.Fill(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                add.Dispose();
                conn.Close();
                conn.Dispose();
            }
            return dt;
            close_conn();
        }

        public static void excute_sql(string sql)
        {
            OracleDataAdapter add = new OracleDataAdapter(sql, conn);
            open_conn();
            cmd = new OracleCommand(sql, conn);
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Waring ! - Not connect !", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                Application.Exit();
            }
            finally
            {
                add.Dispose();
                conn.Close();
                conn.Dispose();
            }
        }

        public static OracleDataReader Read_data(string sql)
        {
            open_conn();
            cmd = new OracleCommand(sql, conn);
            try
            {
                return cmd.ExecuteReader();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
            finally
            {
                cmd.Dispose();
            }
        }
    }
}
