
using System.Data;
using Microsoft.Data.SqlClient;
using TradePositionService.Models;
using Microsoft.Extensions.Configuration;
using System.Diagnostics;

namespace TradePositionService.Repositories
{
    public class TradeRepository
    {
        private readonly string _connectionString;

        public TradeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public void SaveTradeAndUpdatePosition(TradeRequest trade)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_SaveTradeAndUpdatePosition", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Pass parameters to stored procedure
                    cmd.Parameters.AddWithValue("@TradeId", trade.TradeId);
                    cmd.Parameters.AddWithValue("@AccountId", trade.AccountId);
                    cmd.Parameters.AddWithValue("@Instrument", trade.Instrument);
                    cmd.Parameters.AddWithValue("@Side", trade.Side);
                    cmd.Parameters.AddWithValue("@Quantity", trade.Quantity);
                    cmd.Parameters.AddWithValue("@Price", trade.Price);
                    cmd.Parameters.AddWithValue("@TradeTime", trade.TradeTime);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }


        public IEnumerable<TradeRequest> GetTradesByAccount(string accountId)
        {
            var trades = new List<TradeRequest>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetTradesByAccount", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AccountId", accountId);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        trades.Add(new TradeRequest
                        {
                            TradeId = reader["TradeId"].ToString(),
                            AccountId = reader["AccountId"].ToString(),
                            Instrument = reader["Instrument"].ToString(),
                            Side = reader["Side"].ToString(),
                            Quantity = Convert.ToInt32(reader["Quantity"]),
                            Price = Convert.ToDecimal(reader["Price"]),
                            TradeTime = Convert.ToDateTime(reader["TradeTime"])
                        });
                    }
                }
            }
            return trades;
        }

        public IEnumerable<Position> GetPositionsByAccount(string accountId)
        {
            var positions = new List<Position>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetPositionsByAccount", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AccountId", accountId);

                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        positions.Add(new Position
                        {
                            AccountId = reader["AccountId"].ToString(),
                            Instrument = reader["Instrument"].ToString(),
                            NetQuantity = Convert.ToInt32(reader["NetQuantity"]),
                            AvgPrice = Convert.ToDecimal(reader["AvgPrice"])
                        });
                    }
                }
            }
            return positions;
        }

    }
}

