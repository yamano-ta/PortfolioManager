using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Security.Cryptography;
using System.Text;
using System.Transactions;

namespace DBAccess.DBAccess
{
    public class MySqlAccess : IDisposable
    {
        //定数
        private readonly string connectionString;

        private MySqlConnection mySqlconnection;

        private MySqlTransaction? mySqlTransaction;


        /// <summary>
        /// コンストラクタ
        /// </summary>
        public MySqlAccess(string server, string database, string userid, string password, string? port)
        {
            // connectionString作成
            var builder = new MySqlConnectionStringBuilder
            {
                Server = server,
                Database = database,
                UserID = userid,
                Password = password,
                CharacterSet = "utf8mb4"
            };

            if (port != null || port != "")
            {
                builder.Port = uint.Parse(port!);
            }

            connectionString = builder.ConnectionString;

            mySqlconnection = new MySqlConnection(connectionString);
        }

        /// <summary>
        /// DB接続処理
        /// </summary>
        public void Open()
        {
            //if (mySqlconnection == null)
            //{
            //    mySqlconnection = new MySqlConnection(connectionString);
            //}

            if (mySqlconnection.State == ConnectionState.Closed)
            {
                mySqlconnection.Open();
            }
        }

        /// <summary>
        /// DB切断処理
        /// </summary>
        public void Close()
        {
            //if (mySqlconnection != null && mySqlconnection.State != ConnectionState.Closed)
            if (mySqlconnection.State != ConnectionState.Closed)
            {
                mySqlconnection.Close();
            }
        }

        /// <summary>
        /// トランザクション開始処理
        /// </summary>
        public void BeginTransaction()
        {
            mySqlTransaction = mySqlconnection.BeginTransaction();
        }

        /// <summary>
        /// コミット処理
        /// </summary>
        public void Commit()
        {
            if (mySqlTransaction != null)
            {
                mySqlTransaction.Commit();
                mySqlTransaction.Dispose();
                mySqlTransaction = null;
            }
        }

        /// <summary>
        /// ロールバック処理
        /// </summary>
        public void Rollback()
        {
            if (mySqlTransaction != null)
            {
                mySqlTransaction.Rollback();
                mySqlTransaction.Dispose();
                mySqlTransaction = null;
            }
        }

        /// <summary>
        /// Select系SQL実行処理
        /// </summary>
        /// <param name="sql">SQL</param>
        /// <param name="paramsList">パラメーターリスト</param>
        /// <returns>Selectデータ</returns>
        public DataTable Select(string sql, Dictionary<string, object>? paramsList = null)
        {
            using (var cmd = new MySqlCommand(sql, mySqlconnection))
            {
                if (mySqlTransaction != null)
                {
                    cmd.Transaction = mySqlTransaction;
                }

                if (paramsList != null)
                {
                    MySqlParameter mySqlParams = new MySqlParameter();

                    foreach (var param in paramsList)
                    {
                        mySqlParams = new MySqlParameter();
                        mySqlParams.ParameterName = param.Key;
                        mySqlParams.Value = param.Value ?? DBNull.Value;
                        cmd.Parameters.Add(mySqlParams);
                    }
                }

                using (var adapter = new MySqlDataAdapter(cmd))
                {
                    var dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
        }

        /// <summary>
        /// Update系SQL実行処理
        /// </summary>
        /// <param name="sql">SQL</param>
        /// <param name="paramsList">パラメーターリスト</param>
        /// <returns>Update結果</returns>
        public int Execute(string sql, Dictionary<string, object>? paramsList = null)
        {
            Open();

            using (var cmd = new MySqlCommand(sql, mySqlconnection))
            {
                if (mySqlTransaction != null)
                {
                    cmd.Transaction = mySqlTransaction;
                }

                if (paramsList != null)
                {
                    MySqlParameter mySqlParams = new MySqlParameter();

                    foreach (var param in paramsList)
                    {
                        mySqlParams = new MySqlParameter();
                        mySqlParams.ParameterName = param.Key;
                        mySqlParams.Value = param.Value ?? DBNull.Value;
                        cmd.Parameters.Add(mySqlParams);
                    }
                }

                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// ディスポート処理
        /// </summary>
        public void Dispose()
        {
            Rollback();
            Close();

            mySqlconnection.Dispose();
        }
    }
}
