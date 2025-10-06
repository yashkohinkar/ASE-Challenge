using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ASE_Challenge
{
    public partial class Employees : System.Web.UI.Page
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["EmployeeDB"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindProperties();
            }
        }

        private void BindProperties()
        {
            try
            {
                DataTable dt = new DataTable();

                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("GetData", conn))
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    conn.Open();
                    adapter.Fill(dt);
                }

                Repeater1.DataSource = dt;
                Repeater1.DataBind();
            }
            catch (Exception ex)
            {
                SetMessage("An error occurred while fetching employees: " + ex.Message, isError: true);
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtSearchId.Text.Trim(), out id))
            {
                SetMessage("Enter a valid numeric ID.", isError: true);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("usp_Employees_GetById", conn))
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);

                    DataTable dt = new DataTable();
                    conn.Open();
                    da.Fill(dt);

                    if (dt.Rows.Count == 0)
                    {
                        SetMessage("No employee found with that ID.", isError: true);
                    }

                    Repeater1.DataSource = dt;
                    Repeater1.DataBind();
                }
            }
            catch (Exception ex)
            {
                SetMessage("Search failed: " + ex.Message, isError: true);
            }
        }

        protected void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearchId.Text = string.Empty;
            lblMessage.Visible = false;
            BindProperties();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            try
            {
                string name = txtName.Text.Trim();
                string email = txtEmail.Text.Trim();
                string position = txtPosition.Text.Trim();

                if (ViewState["EditingEmployeeId"] is int editId && editId > 0)
                {
                    int rows = UpdateEmployeeSp(editId, name, email, position);
                    if (rows > 0 || rows == -1)
                    {
                        SetMessage("Employee updated successfully!", isError: false);
                        ViewState.Remove("EditingEmployeeId");
                        btnAdd.Text = "Add Employee";
                        ClearFields();
                        BindProperties();
                    }
                    else
                    {
                        SetMessage("No changes were saved. Please try again.", isError: true);
                    }
                }
                else
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    using (SqlCommand cmd = new SqlCommand("insertdata", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@Name", name);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Position", position);

                        conn.Open();
                        int rows = cmd.ExecuteNonQuery();

                        // If the stored procedure has SET NOCOUNT ON, ExecuteNonQuery returns -1 on success.
                        if (rows > 0 || rows == -1)
                        {
                            SetMessage("Employee added successfully!", isError: false);
                            ClearFields();
                            BindProperties();
                        }
                        else
                        {
                            SetMessage("No data was saved. Please try again.", isError: true);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                SetMessage("Error: " + ex.Message, isError: true);
            }
        }

        protected void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                var btn = (Button)sender;
                if (!int.TryParse(btn.CommandArgument, out int id))
                {
                    SetMessage("Invalid employee ID.", isError: true);
                    return;
                }

                DataRow row = LoadEmployeeByIdSp(id);
                if (row == null)
                {
                    SetMessage("Employee not found.", isError: true);
                    return;
                }

                txtName.Text = row["Name"].ToString();
                txtEmail.Text = row["Email"].ToString();
                txtPosition.Text = row["Position"].ToString();

                ViewState["EditingEmployeeId"] = id;
                btnAdd.Text = "Update Employee";
                lblMessage.Visible = false;
            }
            catch (Exception ex)
            {
                SetMessage("Error loading employee: " + ex.Message, isError: true);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                var btn = (Button)sender;
                if (!int.TryParse(btn.CommandArgument, out int id))
                {
                    SetMessage("Invalid employee ID.", isError: true);
                    return;
                }

                int rows = DeleteEmployeeSp(id);
                if (rows > 0 || rows == -1)
                {
                    SetMessage("Employee deleted successfully.", isError: false);

                    if (ViewState["EditingEmployeeId"] is int editId && editId == id)
                    {
                        ViewState.Remove("EditingEmployeeId");
                        btnAdd.Text = "Add Employee";
                        ClearFields();
                    }

                    BindProperties();
                }
                else
                {
                    SetMessage("Employee not found or already deleted.", isError: true);
                }
            }
            catch (Exception ex)
            {
                SetMessage("Error deleting employee: " + ex.Message, isError: true);
            }
        }

        private DataRow LoadEmployeeByIdSp(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("usp_Employees_GetById", conn))
            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);

                DataTable dt = new DataTable();
                conn.Open();
                da.Fill(dt);
                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }

        private int UpdateEmployeeSp(int id, string name, string email, string position)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("usp_Employees_Update", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Position", position);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        private int DeleteEmployeeSp(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("usp_Employees_Delete", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        private void ClearFields()
        {
            txtName.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtPosition.Text = string.Empty;
        }

        private void SetMessage(string text, bool isError)
        {
            lblMessage.Text = text;
            lblMessage.CssClass = isError ? "alert alert-danger mt-3 d-block" : "alert alert-success mt-3 d-block";
            lblMessage.Visible = true;
        }
    }
}