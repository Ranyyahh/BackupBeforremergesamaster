using System;
using System.Collections.Generic;
using System.Web.Mvc;
using MySql.Data.MySqlClient;
using BizzyQCU.Models;

namespace BizzyQCU.Controllers
{
    public class CheckoutController : Controller
    {
        // Use the same connection string as your TrackingController
        private string connString = "server=localhost;database=bizzyqcu;uid=root;pwd=;";

        // GET: Checkout
        // The 'int? reorderId' allows us to catch the ID from the Reorder button
        // CheckoutController.cs
        public ActionResult Checkout(int? reorderId)
        {
            Order model = new Order();
            if (reorderId.HasValue)
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    // Verify your database column names match these:
                    string query = @"
                SELECT o.*, e.store_name 
                FROM orders o 
                JOIN enterprises e ON o.enterprise_id = e.enterprise_id 
                WHERE o.order_id = @id";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", reorderId.Value);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            model.TotalAmount = Convert.ToDecimal(reader["total_amount"]);
                            model.StoreName = reader["store_name"].ToString();
                            model.CustomerLocation = reader["customer_location"].ToString();
                        }
                    }
                }
            }
            return View("CheckoutPage", model);
        }

        // POST: Checkout/FinalizeOrder
        // This is called when the "Place Order" button is clicked
        [HttpPost]
        public ActionResult FinalizeOrder(decimal total, string location, string note)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    // Insert the new order into the database
                    // Note: You may need to adjust enterprise_id logic based on your session/cart
                    string query = @"
                        INSERT INTO orders (total_amount, status, order_note, customer_location, order_date, enterprise_id) 
                        VALUES (@total, 'Pending', @note, @loc, NOW(), 1);";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@total", total);
                    cmd.Parameters.AddWithValue("@note", note ?? "");
                    cmd.Parameters.AddWithValue("@loc", location ?? "");

                    cmd.ExecuteNonQuery();
                    long newOrderId = cmd.LastInsertedId;

                    return Json(new { success = true, orderId = newOrderId });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // Backward-compatible endpoint
        public ActionResult CheckoutPage()
        {
            return RedirectToAction("Checkout");
        }
    }
}