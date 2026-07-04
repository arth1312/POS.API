using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.IO;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using System.Net.Http;

namespace POS.Helpers
{
    public class GeneralFunctions
    {
        private readonly string _connStr;

        public GeneralFunctions(IConfiguration configuration)
        {
            _connStr = configuration.GetConnectionString("DefaultConnection") 
                      ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        }

        public string ExecuteScalarQuery(string query)
        {
            string result = string.Empty;
            using var conn = new SqlConnection(_connStr);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;
            var scalar = cmd.ExecuteScalar();
            if (scalar != null && scalar != DBNull.Value)
            {
                result = scalar.ToString() ?? string.Empty;
            }
            return result;
        }

        public DataTable GetDataTableFromQuery(string query)
        {
            var dataTable = new DataTable();
            using var conn = new SqlConnection(_connStr);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dataTable);
            return dataTable;
        }

        public DataSet GetDataSetFromQuery(string query)
        {
            var dataSet = new DataSet();
            using var conn = new SqlConnection(_connStr);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dataSet);
            return dataSet;
        }

        public DataSet GetDataSetFromParams(string storedProcedure, IDictionary<string, string> parameters)
        {
            var dataSet = new DataSet();
            using var conn = new SqlConnection(_connStr);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = storedProcedure;
            cmd.CommandType = CommandType.StoredProcedure;
            foreach (var param in parameters)
            {
                cmd.Parameters.AddWithValue("@" + param.Key, param.Value);
            }
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dataSet);
            return dataSet;
        }

        public bool SendMail(string smtpServer, string fromMail, string toMail, string toBcc, string mailSubject, string mailBody, int smtpPort, string fromPass, bool ssl)
        {
            try
            {
                using var mail = new MailMessage();
                using var smtpClient = new SmtpClient(smtpServer);
                mail.From = new MailAddress(fromMail);
                mail.To.Add(toMail);
                if (!string.IsNullOrWhiteSpace(toBcc))
                {
                    mail.Bcc.Add(toBcc);
                }
                mail.Subject = mailSubject;
                mail.Body = mailBody;
                mail.IsBodyHtml = true;
                smtpClient.Port = smtpPort;
                smtpClient.Credentials = new System.Net.NetworkCredential(fromMail, fromPass);
                smtpClient.EnableSsl = ssl;
                smtpClient.Send(mail);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool SendMultipleMail(string smtpServer, string fromMail, string toMail, string toBcc, string mailSubject, string mailBody, int smtpPort, string fromPass, bool ssl, string toCc, List<Attachment>? attachments)
        {
            try
            {
                using var mail = new MailMessage();
                using var smtpClient = new SmtpClient(smtpServer);
                mail.From = new MailAddress(fromMail);
                mail.To.Add(toMail);

                if (!string.IsNullOrWhiteSpace(toBcc))
                {
                    foreach (var item in toBcc.Split(',', StringSplitOptions.RemoveEmptyEntries))
                    {
                        mail.Bcc.Add(item.Trim());
                    }
                }

                if (!string.IsNullOrWhiteSpace(toCc))
                {
                    foreach (var item in toCc.Split(',', StringSplitOptions.RemoveEmptyEntries))
                    {
                        mail.CC.Add(item.Trim());
                    }
                }

                if (attachments != null)
                {
                    foreach (var attachment in attachments)
                    {
                        mail.Attachments.Add(attachment);
                    }
                }

                mail.Subject = mailSubject;
                mail.Body = mailBody;
                mail.IsBodyHtml = true;
                smtpClient.Port = smtpPort;
                smtpClient.Credentials = new System.Net.NetworkCredential(fromMail, fromPass);
                smtpClient.EnableSsl = ssl;
                smtpClient.Send(mail);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public MemoryStream? GetStreamFromUrl(string url)
        {
            try
            {
                using var client = new HttpClient();
                var imageData = client.GetByteArrayAsync(url).GetAwaiter().GetResult();
                return new MemoryStream(imageData);
            }
            catch
            {
                return null;
            }
        }

        public async Task<DataSet> GetDataSetFromQueryAsync(string query)
        {
            var dataSet = new DataSet();
            await using var conn = new SqlConnection(_connStr);
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dataSet);
            return dataSet;
        }

        public async Task<DataTable> GetDataTableFromQueryAsync(string query)
        {
            var dataTable = new DataTable();
            await using var conn = new SqlConnection(_connStr);
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = query;
            cmd.CommandType = CommandType.Text;
            await using var reader = await cmd.ExecuteReaderAsync();
            dataTable.Load(reader);
            return dataTable;
        }

        public async Task<DataSet> GetDataSetFromParamsAsync(string storedProcedure, IDictionary<string, object> parameters)
        {
            var dataSet = new DataSet();
            await using var conn = new SqlConnection(_connStr);
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = storedProcedure;
            cmd.CommandType = CommandType.StoredProcedure;
            foreach (var param in parameters)
            {
                cmd.Parameters.AddWithValue("@" + param.Key, param.Value ?? DBNull.Value);
            }
            using var da = new SqlDataAdapter(cmd);
            da.Fill(dataSet);
            return dataSet;
        }

        public async Task<DataSet> GetDataSetFromParamsAsync(string storedProcedure, IDictionary<string, string> parameters)
        {
            var objParams = new Dictionary<string, object>();
            foreach (var kvp in parameters) objParams.Add(kvp.Key, kvp.Value);
            return await GetDataSetFromParamsAsync(storedProcedure, objParams);
        }

        public DataTable GetMailConfiguration(string moduleName)
        {
            return GetDataTableFromQuery($"exec usp_GetEmailConfiguration '{moduleName}'");
        }

        public DataSet ResendCode(string id, string type)
        {
            return GetDataSetFromQuery($"exec usp_ResendCode '{id}','{type}'");
        }
    }
}
