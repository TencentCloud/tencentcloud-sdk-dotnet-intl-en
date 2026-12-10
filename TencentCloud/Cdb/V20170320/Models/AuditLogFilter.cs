/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class AuditLogFilter : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Client address
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Host")]
        public string[] Host{ get; set; }

        /// <summary>
        /// Username
        /// </summary>
        [Newtonsoft.Json.JsonProperty("User")]
        public string[] User{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DBName")]
        public string[] DBName{ get; set; }

        /// <summary>
        /// Table name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableName")]
        public string[] TableName{ get; set; }

        /// <summary>
        /// Audit policy name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyName")]
        public string[] PolicyName{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sql")]
        public string Sql{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlType")]
        public string SqlType{ get; set; }

        /// <summary>
        /// Execution time in ms, which is used to filter the audit log with execution time greater than this value.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecTime")]
        public long? ExecTime{ get; set; }

        /// <summary>
        /// Number of affected rows, which is used to filter the audit log with affected rows greater than this value.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectRows")]
        public long? AffectRows{ get; set; }

        /// <summary>
        /// SQL type (Multiple types can be queried at same time). Valid values: `SELECT`, `INSERT`, `UPDATE`, `DELETE`, `CREATE`, `DROP`, `ALTER`, `SET`, `REPLACE`, `EXECUTE`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlTypes")]
        public string[] SqlTypes{ get; set; }

        /// <summary>
        /// SQL statement. Multiple SQL statements can be passed in.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sqls")]
        public string[] Sqls{ get; set; }

        /// <summary>
        /// Number of rows affected in the format of M-N, such as 10-200.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectRowsSection")]
        public string AffectRowsSection{ get; set; }

        /// <summary>
        /// Number of rows returned in the format of M-N, such as 10-200.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SentRowsSection")]
        public string SentRowsSection{ get; set; }

        /// <summary>
        /// Execution time in the format of M-N, such as 10-200.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecTimeSection")]
        public string ExecTimeSection{ get; set; }

        /// <summary>
        /// Lock wait time in the format of M-N, such as 10-200.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LockWaitTimeSection")]
        public string LockWaitTimeSection{ get; set; }

        /// <summary>
        /// IO wait time in the format of M-N, such as 10-200.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IoWaitTimeSection")]
        public string IoWaitTimeSection{ get; set; }

        /// <summary>
        /// Transaction duration in the format of M-N, such as 10-200.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TransactionLivingTimeSection")]
        public string TransactionLivingTimeSection{ get; set; }

        /// <summary>
        /// Thread ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThreadId")]
        public string[] ThreadId{ get; set; }

        /// <summary>
        /// Number of returned rows,  which is used to filter the audit log with affected rows greater than this value.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SentRows")]
        public long? SentRows{ get; set; }

        /// <summary>
        /// MySQL error codes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrCode")]
        public long?[] ErrCode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "Host.", this.Host);
            this.SetParamArraySimple(map, prefix + "User.", this.User);
            this.SetParamArraySimple(map, prefix + "DBName.", this.DBName);
            this.SetParamArraySimple(map, prefix + "TableName.", this.TableName);
            this.SetParamArraySimple(map, prefix + "PolicyName.", this.PolicyName);
            this.SetParamSimple(map, prefix + "Sql", this.Sql);
            this.SetParamSimple(map, prefix + "SqlType", this.SqlType);
            this.SetParamSimple(map, prefix + "ExecTime", this.ExecTime);
            this.SetParamSimple(map, prefix + "AffectRows", this.AffectRows);
            this.SetParamArraySimple(map, prefix + "SqlTypes.", this.SqlTypes);
            this.SetParamArraySimple(map, prefix + "Sqls.", this.Sqls);
            this.SetParamSimple(map, prefix + "AffectRowsSection", this.AffectRowsSection);
            this.SetParamSimple(map, prefix + "SentRowsSection", this.SentRowsSection);
            this.SetParamSimple(map, prefix + "ExecTimeSection", this.ExecTimeSection);
            this.SetParamSimple(map, prefix + "LockWaitTimeSection", this.LockWaitTimeSection);
            this.SetParamSimple(map, prefix + "IoWaitTimeSection", this.IoWaitTimeSection);
            this.SetParamSimple(map, prefix + "TransactionLivingTimeSection", this.TransactionLivingTimeSection);
            this.SetParamArraySimple(map, prefix + "ThreadId.", this.ThreadId);
            this.SetParamSimple(map, prefix + "SentRows", this.SentRows);
            this.SetParamArraySimple(map, prefix + "ErrCode.", this.ErrCode);
        }
    }
}

