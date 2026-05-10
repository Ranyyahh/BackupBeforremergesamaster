using System;
using System.Collections.Generic;
using System.Web.Mvc;
using MySql.Data.MySqlClient;
using BizzyQCU.Models;
using BizzyQCU.Models.Landingpage;

namespace BizzyQCU.Controllers
{
    public class HomeController : Controller
    {
        private readonly SimpleDb db = new SimpleDb();
        private string connString = "server=localhost;database=bizzyqcu;uid=root;pwd=;";

        public ActionResult Index()
        {
            if (Session["UserId"] != null && Session["Role"]?.ToString() == "enterprise")
            {
                return RedirectToAction("EnterpriseDashboard", "EnterpriseDashboard");
            }
            return View("Homepage");
        }

        public ActionResult Login()
        {
            return View();
        }

        public ActionResult Homepage()
        {
            return View();
        }

        // --- TRACKING ACTION ---
        public ActionResult Tracking(int? id)
        {
            if (id == null) return RedirectToAction("History");

            Order order = null;
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string query = @"SELECT o.*, e.store_name FROM orders o 
                                     JOIN enterprises e ON o.enterprise_id = e.enterprise_id 
                                     WHERE o.order_id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            order = new Order
                            {
                                OrderId = Convert.ToInt32(reader["order_id"]),
                                TotalAmount = Convert.ToDecimal(reader["total_amount"]),
                                Status = reader["status"].ToString(),
                                OrderNote = reader["order_note"]?.ToString() ?? "No notes",
                                CustomerLocation = reader["customer_location"]?.ToString() ?? "Not set",
                                StoreName = reader["store_name"].ToString()
                            };
                        }
                    }
                }
            }
            catch (Exception ex) { return Content("Error: " + ex.Message); }

            if (order == null) return HttpNotFound("Order ID not found.");
            return View(order);
        }

        // --- HISTORY ACTION ---
        public ActionResult History()
        {
            List<Order> historyList = new List<Order>();
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string query = @"SELECT o.*, e.store_name FROM orders o 
                                 JOIN enterprises e ON o.enterprise_id = e.enterprise_id 
                                 ORDER BY o.order_date DESC";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        historyList.Add(new Order
                        {
                            OrderId = Convert.ToInt32(reader["order_id"]),
                            OrderDate = Convert.ToDateTime(reader["order_date"]),
                            TotalAmount = Convert.ToDecimal(reader["total_amount"]),
                            Status = reader["status"].ToString(),
                            StoreName = reader["store_name"].ToString()
                        });
                    }
                }
            }
            return View(historyList);
        }

        public ActionResult About() { return View(); }
        public ActionResult RegisterStudent() { return View(); }
        public ActionResult RegisterEnterprise() { return View(); }
    }
}