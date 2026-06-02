using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using WhatsAppReminder.Models;

namespace WhatsAppReminder.Services
{
    public class DatabaseService
    {
        private DatabaseConfig _config;

        public DatabaseService(DatabaseConfig config)
        {
            _config = config;
        }

        private string GetConnectionString()
        {
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder
            {
                DataSource = _config.ServerName,
                InitialCatalog = _config.DatabaseName,
                ConnectTimeout = _config.ConnectionTimeout ?? 30
            };

            if (_config.UseWindowsAuthentication)
            {
                builder.IntegratedSecurity = true;
            }
            else
            {
                builder.UserID = _config.Username;
                builder.Password = _config.Password;
            }

            return builder.ConnectionString;
        }

        public bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Database connection failed: " + ex.Message);
            }
        }

        public List<string> GetAvailableDatabases()
        {
            List<string> databases = new List<string>();
            try
            {
                using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT name FROM sys.databases WHERE database_id > 4 ORDER BY name", conn);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            databases.Add(reader["name"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching databases: " + ex.Message);
            }
            return databases;
        }

        public List<string> GetAvailableTablesAndViews()
        {
            List<string> objects = new List<string>();
            try
            {
                using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    string query = @"SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES 
                                   WHERE TABLE_TYPE IN ('BASE TABLE', 'VIEW') 
                                   ORDER BY TABLE_NAME";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            objects.Add(reader["TABLE_NAME"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching tables/views: " + ex.Message);
            }
            return objects;
        }

        public List<OutstandingReceivable> GetOutstandingReceivables()
        {
            List<OutstandingReceivable> receivables = new List<OutstandingReceivable>();
            try
            {
                string query = $@"SELECT * FROM 
                            (
                                SELECT kode_cust AS KodePelanggan,
                                       nama_cust AS NamaPelanggan,
                                       No_Ref AS NoFaktur,
                                       CONVERT(VARCHAR(10), Tgl_Ref, 103) AS TglFaktur,
                                       CONVERT(VARCHAR(10), tgl_jt, 103) AS JatuhTempo,
                                       SUM(Debet_MU) - SUM(kredit_mu) AS SisaPiutang
                                FROM {_config.TableViewName}
                                GROUP BY Kode_Cust, Nama_Cust, No_Ref, Tgl_Ref, tgl_jt
                            ) xx
                            WHERE SisaPiutang > 0
                            ORDER BY KodePelanggan, JatuhTempo";

                using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            receivables.Add(new OutstandingReceivable
                            {
                                KodePelanggan = reader["KodePelanggan"].ToString(),
                                NamaPelanggan = reader["NamaPelanggan"].ToString(),
                                NoFaktur = reader["NoFaktur"].ToString(),
                                TglFaktur = reader["TglFaktur"].ToString(),
                                JatuhTempo = reader["JatuhTempo"].ToString(),
                                SisaPiutang = Convert.ToDecimal(reader["SisaPiutang"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching outstanding receivables: " + ex.Message);
            }
            return receivables;
        }

        public List<CustomerWhatsAppMapping> GetCustomerWhatsAppMappings()
        {
            List<CustomerWhatsAppMapping> mappings = new List<CustomerWhatsAppMapping>();
            try
            {
                string query = @"SELECT KodePelanggan, NamaPelanggan, NoWhatsApp, LastUpdated 
                              FROM CustomerWhatsAppMapping 
                              ORDER BY KodePelanggan";

                using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            mappings.Add(new CustomerWhatsAppMapping
                            {
                                KodePelanggan = reader["KodePelanggan"].ToString(),
                                NamaPelanggan = reader["NamaPelanggan"].ToString(),
                                NoWhatsApp = reader["NoWhatsApp"].ToString(),
                                LastUpdated = Convert.ToDateTime(reader["LastUpdated"])
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching customer WhatsApp mappings: " + ex.Message);
            }
            return mappings;
        }

        public bool InsertCustomerWhatsAppMapping(CustomerWhatsAppMapping mapping)
        {
            try
            {
                string query = @"INSERT INTO CustomerWhatsAppMapping (KodePelanggan, NamaPelanggan, NoWhatsApp, LastUpdated)
                              VALUES (@KodePelanggan, @NamaPelanggan, @NoWhatsApp, @LastUpdated)";

                using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@KodePelanggan", mapping.KodePelanggan);
                    cmd.Parameters.AddWithValue("@NamaPelanggan", mapping.NamaPelanggan);
                    cmd.Parameters.AddWithValue("@NoWhatsApp", mapping.NoWhatsApp);
                    cmd.Parameters.AddWithValue("@LastUpdated", DateTime.Now);
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Error inserting WhatsApp mapping: " + ex.Message);
            }
        }
    }
}
