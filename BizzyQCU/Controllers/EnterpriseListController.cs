using System;
using System.Collections.Generic;
using System.Web.Mvc;
using BizzyQCU.Models;
using MySql.Data.MySqlClient;

namespace BizzyQCU.Controllers
{
    public class EnterpriseListController : Controller
    {
        private string connectionString = "server=localhost;port=3306;database=bizzyqcu;user=root;password=;";

        public ActionResult EnterpriseList()
        {
            List<Enterprise> enterprises = GetEnterprisesFromMySql();
            return View(enterprises);
        }

        private List<Enterprise> GetEnterprisesFromMySql()
        {
            List<Enterprise> list = new List<Enterprise>();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT store_name, store_logo, enterprise_type FROM enterprises WHERE status = 'approved'";
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string dbType = reader["enterprise_type"].ToString().ToLower();
                            string categoryKey = "";

                            // Map various DB strings to fixed keys
                            if (dbType.Contains("food")) categoryKey = "food";
                            else if (dbType.Contains("merch")) categoryKey = "merch";
                            else if (dbType.Contains("print")) categoryKey = "printing";
                            else if (dbType.Contains("service")) categoryKey = "service";

                            list.Add(new Enterprise
                            {
                                StoreName = reader["store_name"].ToString(),
                                StoreLogo = reader["store_logo"].ToString(),
                                EnterpriseType = categoryKey // Sent to view as "food", "merch", etc.
                            });
                        }
                    }
                }
            }
            return list;
        }
    }
}