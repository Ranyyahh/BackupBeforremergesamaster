using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BizzyQCU.Models
{
    public class Enterprise
    {
        public int EnterpriseId { get; set; }
        public string StoreName { get; set; }
        public string StoreDescription { get; set; }
        public string StoreLogo { get; set; }
        public string EnterpriseType { get; set; }
    }
}