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
        [HttpPost]
        public ActionResult Reorder(int id)
        {
            try
            {
                
                int newOrderId = id; 


                return RedirectToAction("Tracking", new { id = newOrderId });
            }
            catch (Exception ex)
            {
                return Content("Reorder failed: " + ex.Message);
            }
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
        // GET: Home/CheckoutReorder/5
        public ActionResult Checkout(int? reorderId)
        {
            var model = new Order(); // Default empty order

            if (reorderId.HasValue)
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    // Fetch the specific past order details
                    string query = "SELECT store_name, total_amount, customer_location FROM orders WHERE order_id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", reorderId.Value);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            model.StoreName = reader["store_name"].ToString();
                            model.TotalAmount = Convert.ToDecimal(reader["total_amount"]);
                            model.CustomerLocation = reader["customer_location"].ToString();
                        }
                    }
                }
            }
            return View(model);
        }
        [HttpPost]
        public ActionResult FinalizeOrder(decimal total, string location, string note)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    // Assuming you have a way to get the enterprise_id from the reordered item
                    // For now, we use a placeholder enterprise_id = 1
                    string query = @"INSERT INTO orders (total_amount, status, order_note, customer_location, order_date, enterprise_id) 
                            VALUES (@total, 'Pending', @note, @loc, NOW(), 1);";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@total", total);
                    cmd.Parameters.AddWithValue("@note", note ?? "");
                    cmd.Parameters.AddWithValue("@loc", location ?? "Not Specified");

                    cmd.ExecuteNonQuery();
                    long newId = cmd.LastInsertedId;

                    return Json(new { success = true, orderId = newId });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public ActionResult PlaceOrder(Order model)
        {
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string query = @"INSERT INTO orders (total_amount, status, order_note, customer_location, order_date, enterprise_id) 
                        VALUES (@total, 'Preparing', @note, @loc, NOW(), 1)"; 
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@total", model.TotalAmount);
                cmd.Parameters.AddWithValue("@note", model.OrderNote ?? "");
                cmd.Parameters.AddWithValue("@loc", model.CustomerLocation);

                cmd.ExecuteNonQuery();
                long newId = cmd.LastInsertedId;

                return RedirectToAction("Tracking", new { id = newId });
            }
        }

        public ActionResult About() { return View(); }
        public ActionResult RegisterStudent() { return View(); }
        public ActionResult RegisterEnterprise() { return View(); }
    }
}