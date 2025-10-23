using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.ManagedDataAccess.Client;

namespace passLDB
{
    public partial class Form1 : Form
    {
       

        public Form1()
        {
            InitializeComponent();
        }

        private void TXTDN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar==13) 
            {
                String sql = "SELECT invoice||' '||inv_no dn_no,shipping_qty,tcom,FORWARD FROM SFISM4.R_BPCS_INVOICE_T WHERE INVOICE ='"+TXTDN.Text+"'";
                DataTable dt = DB.fill_data(sql);
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("xem lai du lieu sao vao");
                }
                else
                {
                    dataGridView1.DataSource = DB.fill_data(sql);
                }

                String sql1 = "SELECT SERIAL_NUMBER,MO_nUMBER,MODEL_NAME,SHIPPING_SN,MCARTON_nO,IMEI,SHIPPING_SN2,VERSION_CODE,wip_group FROM SFISM4.Z107 WHERE SHIP_NO IN(SELECT tcom FROM SFISM4.R_BPCS_INVOICE_T WHERE INVOICE ='" + TXTDN.Text + "')";
                DataTable dt1 = DB.fill_data(sql1);
                if (dt1.Rows.Count == 0)
                {
                    MessageBox.Show("xem lai du lieu sao vao");
                }
                else
                {
                    dataGridView2.DataSource = DB.fill_data(sql1);
                }
            }
            TBNCHEC.Enabled = true;
        }

        private void TBNCHEC_Click(object sender, EventArgs e)
        {
            
            string sql = "SELECT SERIAL_NUMBER, MO_NUMBER, MODEL_NAME, SHIPPING_SN, MCARTON_NO, IMEI, SHIPPING_SN2, VERSION_CODE,wip_group " +
                         "FROM SFISM4.Z107 " +
                         "WHERE SHIP_NO IN (SELECT tcom FROM SFISM4.R_BPCS_INVOICE_T WHERE INVOICE ='" + TXTDN.Text + "')";
            DataTable dt = DB.fill_data(sql);

           
            foreach (DataRow row in dt.Rows)
            {
                string serialNumber = row["SERIAL_NUMBER"].ToString();
                string shippingSn = row["SHIPPING_SN"].ToString();
                string shippingSn2 = row["SHIPPING_SN2"].ToString();

                if (string.IsNullOrEmpty(shippingSn) || shippingSn.ToUpper() == "N/A")
                {

                    string updateSql = @"
                                UPDATE SFISM4.Z107
                                SET 
                                    SHIPPING_SN = '" + serialNumber + "' WHERE SERIAL_NUMBER = '" + serialNumber + "' AND (SHIPPING_SN IS NULL OR UPPER(SHIPPING_SN)='N/A')";

                    DB.excute_sql(updateSql);
                }

                if (string.IsNullOrEmpty(shippingSn2) || shippingSn2.ToUpper() == "N/A")
                {
                    string updateSql1 = @"
                                UPDATE SFISM4.Z107
                                SET 
                                    SHIPPING_SN2 = '" + serialNumber + "' WHERE SERIAL_NUMBER = '" + serialNumber + "' AND (SHIPPING_SN2 IS NULL OR UPPER(SHIPPING_SN2)='N/A')";

                    DB.excute_sql(updateSql1);
                }
            }


            MessageBox.Show("Đã cập nhật các dòng có SHIPPING_SN và SHIPPING_SN2 bị thiếu hoặc sai!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

            string reloadSql = "SELECT SERIAL_NUMBER, MO_NUMBER, MODEL_NAME, SHIPPING_SN, MCARTON_NO, IMEI, SHIPPING_SN2, VERSION_CODE,wip_group " +
                               "FROM SFISM4.Z107 WHERE SHIP_NO IN (SELECT tcom FROM SFISM4.R_BPCS_INVOICE_T WHERE INVOICE ='" + TXTDN.Text + "')";
            DataTable reloadDt = DB.fill_data(reloadSql);
            dataGridView2.DataSource = reloadDt;
            TBNPAS.Enabled = true;
        }

        private void TBNPAS_Click(object sender, EventArgs e)
        {
            Form inputForm = new Form()
            {
                Width = 350,
                Height = 200,
                Text = "Nhập đầu đơn",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterScreen,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(240, 248, 255) // M¨¤u xanh nh?t d?u m?t
            };

            Label label = new Label()
            {
                Left = 20,
                Top = 20,
                Width = 300,
                Text = "Vui lòng nhập đầu đơn:",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.DarkSlateBlue,
                BackColor = Color.Transparent
            };

            TextBox textBox = new TextBox()
            {
                Left = 20,
                Top = 55,
                Width = 300,
                Font = new Font("Segoe UI", 10),
                BackColor = Color.WhiteSmoke,
                ForeColor = Color.Black
            };

            Button btnOK = new Button()
            {
                Text = "xác nhận",
                Left = 120,
                Width = 100,
                Height = 30,
                Top = 100,
                BackColor = Color.MediumSlateBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                DialogResult = DialogResult.OK
            };
            btnOK.FlatAppearance.BorderSize = 0;

            inputForm.Controls.Add(label);
            inputForm.Controls.Add(textBox);
            inputForm.Controls.Add(btnOK);

            inputForm.AcceptButton = btnOK;

            if (inputForm.ShowDialog() == DialogResult.OK)
            {
                if(string.IsNullOrEmpty(textBox.Text))
                {
                    MessageBox.Show("không được để trống");
                    return;
                }    
                string password = textBox.Text;

                string sql_insert = @"INSERT 
                                    INTO SFISM4.R_SYSTEM_LOG_T VALUES('i','PASS_LDB','"+TXTDN.Text+"','"+password+"', SYSDATE) ";
                DB.excute_sql(sql_insert);
            }
            else
            {
                return;
            }    

            string sql = "SELECT B.invoice||' '||B.inv_no dn_no,B.TCOM TCOM, A.SERIAL_NUMBER serial_number,A.MO_nUMBER mo_number,A.MODEL_NAME model_name,A.SHIPPING_SN shipping_sn,to_char(a.in_station_Time,'YYYY/MM/DD HH24:MI:SS') in_station_time,A.MCARTON_nO mcarton_No,A.IMEI imei,A.SHIPPING_SN2 shipping_sn2,A.VERSION_CODE version_code FROM SFISM4.Z107 A, SFISM4.R_BPCS_INVOICE_T B WHERE A.SHIP_nO=B.TCOM AND B.INVOICE ='" + TXTDN.Text + "'";
            DataTable dt = DB.fill_data(sql);
            string TCOM = dt.Rows[0]["TCOM"].ToString();

            string sql1 = @"select*from SFISM4.P_TMP_CUSTOMER_T where serial_Number in(
                                    SELECT serial_Number FROM SFISM4.Z107 where ship_No = '" + TCOM + "')";
            DataTable dt1 = DB.fill_data(sql1);

            if (dt1.Rows.Count != 0)
            {
                string sql2 = @"select*from SFISM4.P_TMP_CUSTOMER_T@sfcodbh where serial_Number in(
                                    SELECT serial_Number FROM SFISM4.Z107 where ship_No = '" + TCOM + "')";
                DataTable dt2 = DB.fill_data(sql2);

                if (dt2.Rows.Count != 0)
                {

                    string dele = @"delete SFISM4.P_TMP_CUSTOMER_T@sfcodbh where serial_Number in(
                                       SELECT serial_Number FROM SFISM4.Z107 where ship_No = '" + TCOM + "')";

                    DB.excute_sql(dele);

                    string inser = @"insert into SFISM4.P_TMP_CUSTOMER_T@sfcodbh
                                        select*from SFISM4.P_TMP_CUSTOMER_T where serial_Number in(
                                    SELECT serial_Number FROM SFISM4.Z107 where ship_No = '" + TCOM + "')";

                    DB.excute_sql(inser);

                    string del = @"delete SFISM4.P_TMP_CUSTOMER_T where serial_Number in(
                                       SELECT serial_Number FROM SFISM4.Z107 where ship_No = '" + TCOM + "')";

                    DB.excute_sql(del);
                }
                else
                {
                    string inser = @"insert into SFISM4.P_TMP_CUSTOMER_T@sfcodbh
                                        select*from SFISM4.P_TMP_CUSTOMER_T where serial_Number in(
                                    SELECT serial_Number FROM SFISM4.Z107 where ship_No = '" + TCOM + "')";

                    DB.excute_sql(inser);

                    string del = @"delete SFISM4.P_TMP_CUSTOMER_T where serial_Number in(
                                       SELECT serial_Number FROM SFISM4.Z107 where ship_No = '" + TCOM + "')";

                    DB.excute_sql(del);
                }
                
            }

            foreach (DataRow row in dt.Rows) 
            {
               
                string invoice = row["dn_no"].ToString();
                string PALLET_NO = row["imei"].ToString();
                string CARTON_NO = row["mcarton_No"].ToString();
                string SHIPPING_SN = row["shipping_sn"].ToString();
                string MACID = row["shipping_sn2"].ToString();
                string SERIAL_NUMBER = row["serial_number"].ToString();
                string MO_NUMBER = row["mo_number"].ToString();
                string MODEL_NAME = row["model_name"].ToString();
                string SHIPPING_TIME = row["in_station_time"].ToString();
                string VERSION_CODE = row["version_code"].ToString();
                string TCOM1 = row["TCOM"].ToString();

                

                
                    try
                    {
                        string INSERT = @"INSERT ALL INTO SFISM4.P_TMP_CUSTOMER_T VALUES('" + invoice + "','" + PALLET_NO + "','" + CARTON_NO + "','" + SHIPPING_SN + "','" + MACID + "','" + SERIAL_NUMBER + "','" + MO_NUMBER + "','" + MODEL_NAME + "',sysdate,'',null,null,'" + VERSION_CODE + "','0','','','') SELECT 1 FROM DUAL";

                        DB.excute_sql(INSERT);
                    }
                    catch
                    {
                        MessageBox.Show("insert error");
                        return;
                    }


            }

            

            string update = @"
                                UPDATE SFISM4.Z107
                                SET wip_group = 'SHIPPING', IN_STATION_TIME = SYSDATE WHERE SHIP_NO ='"+ TCOM + "'";

            DB.excute_sql(update);

            string update1= @"
                                UPDATE SFISM4.R_BPCS_INVOICE_T
                                SET FORWARD = 'Y' WHERE  tcom ='" + TCOM + "'";

            DB.excute_sql(update1);

            string sql5 = "SELECT invoice||' '||inv_no dn_no,shipping_qty,tcom,FORWARD FROM SFISM4.R_BPCS_INVOICE_T WHERE INVOICE ='" + TXTDN.Text + "'";
            DataTable dt5 = DB.fill_data(sql5);

            dataGridView1.DataSource = dt5;

            String sql6 = "SELECT SERIAL_NUMBER,MO_nUMBER,MODEL_NAME,SHIPPING_SN,MCARTON_nO,IMEI,SHIPPING_SN2,VERSION_CODE,wip_group FROM SFISM4.Z107 WHERE SHIP_NO IN(SELECT tcom FROM SFISM4.R_BPCS_INVOICE_T WHERE INVOICE ='" + TXTDN.Text + "')";
            DataTable dt6 = DB.fill_data(sql6);

            dataGridView2.DataSource = dt6;

            MessageBox.Show("thành công mĩ mãn!!");


        }
    }
}
