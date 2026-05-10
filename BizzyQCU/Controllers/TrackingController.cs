using System;
using System.Collections.Generic;
using System.Web.Mvc;
using MySql.Data.MySqlClient;
using BizzyQCU.Models;

namespace BizzyQCU.Controllers
{
    public class TrackingController : Controller
    {
        // Replace with your actual connection string details
        private string connString = "server=localhost;database=bizzyqcu;uid=root;pwd=;";

        // 1. LIVE TRACKING ACTION
        // The 'int? id' allows the page to load even if the ID is missing in the URL
        public ActionResult Tracking(int? id)
        {
            if (id == null)
            {
                // If no ID is provided, send them to the history page
                return RedirectToAction("History");
            }

            Order order = null;

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    // We JOIN with enterprises to get the Store Name (Courier)
                    string query = @"
                        SELECT o.*, e.store_name 
                        FROM orders o 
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
                                OrderNote = reader["order_note"] != DBNull.Value ? reader["order_note"].ToString() : "No notes",
                                CustomerLocation = reader["customer_location"] != DBNull.Value ? reader["customer_location"].ToString() : "Not specified",
                                StoreName = reader["store_name"].ToString()
                            };
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log the error if database connection fails
                    ViewBag.Error = "Database error: " + ex.Message;
                }
            }

            if (order == null)
            {
                // If the ID was valid but not found in the DB, show an error or 404
                return HttpNotFound("Order ID " + id + " does not exist.");
            }

            return View(order);
        }

        // 2. ORDER HISTORY ACTION
        public ActionResult History()
        {
            List<Order> historyList = new List<Order>();

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    // Pulls all orders and joins enterprise name for the history cards
                    string query = @"
                        SELECT o.*, e.store_name 
                        FROM orders o 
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
                catch (Exception ex)
                {
                    ViewBag.Error = "Could not load history: " + ex.Message;
                }
            }

            return View(historyList);
        }
    }
}