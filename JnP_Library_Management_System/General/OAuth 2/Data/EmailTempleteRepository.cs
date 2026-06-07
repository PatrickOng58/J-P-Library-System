using JnP_Library_Management_System.General.SMTP.Controller;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JnP_Library_Management_System.General.SMTP.Data
{
    public class EmailTempleteRepository
    {
        private readonly string connectionString;

        public EmailTempleteRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        //public EmailTemplete GetEmailTemplate(string templateKey)
        //{
        //    using (SqlConnection conn = new SqlConnection(connectionString))
        //    {
        //        conn.Open();
        //        string query = "SELECT Subject, Title, Message, Footer FROM EmailTemplateSettings WHERE TemplateKey = @key";
        //        using (SqlCommand cmd = new SqlCommand(query, conn))
        //        {
        //            cmd.Parameters.AddWithValue("@key", templateKey);
        //            using (SqlDataReader reader = cmd.ExecuteReader())
        //            {
        //                if (reader.Read())
        //                {
        //                    return new EmailTemplete
        //                    {
        //                        TemplateKey = templateKey,
        //                        Subject = reader["Subject"].ToString(),
        //                        Title = reader["Title"].ToString(),
        //                        Message = reader["Message"].ToString(),
        //                        Footer = reader["Footer"].ToString()
        //                    };
        //                }
        //            }
        //        }
        //    }
        //    return null;
        //}
    }
}