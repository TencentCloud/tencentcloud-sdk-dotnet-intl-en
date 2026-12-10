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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class AuditLog : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Number of affected rows.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectRows")]
        public long? AffectRows{ get; set; }

        /// <summary>
        /// Error code.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrCode")]
        public long? ErrCode{ get; set; }

        /// <summary>
        /// SQL type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlType")]
        public string SqlType{ get; set; }

        /// <summary>
        /// Table name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableName")]
        public string TableName{ get; set; }

        /// <summary>
        /// Instance name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// Audit policy name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyName")]
        public string PolicyName{ get; set; }

        /// <summary>
        /// Database name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DBName")]
        public string DBName{ get; set; }

        /// <summary>
        /// SQL statement.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sql")]
        public string Sql{ get; set; }

        /// <summary>
        /// Client address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Host")]
        public string Host{ get; set; }

        /// <summary>
        /// Username.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("User")]
        public string User{ get; set; }

        /// <summary>
        /// Execution time, in microseconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecTime")]
        public long? ExecTime{ get; set; }

        /// <summary>
        /// Time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timestamp")]
        public string Timestamp{ get; set; }

        /// <summary>
        /// Number of rows returned.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SentRows")]
        public long? SentRows{ get; set; }

        /// <summary>
        /// Execution thread ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ThreadId")]
        public long? ThreadId{ get; set; }

        /// <summary>
        /// Number of scanned rows.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckRows")]
        public long? CheckRows{ get; set; }

        /// <summary>
        /// cpu execution time, in microseconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuTime")]
        public float? CpuTime{ get; set; }

        /// <summary>
        /// IO wait time, in microseconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IoWaitTime")]
        public long? IoWaitTime{ get; set; }

        /// <summary>
        /// Lock waiting time in microseconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LockWaitTime")]
        public long? LockWaitTime{ get; set; }

        /// <summary>
        /// Transaction continuous waiting time, in µs.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrxLivingTime")]
        public long? TrxLivingTime{ get; set; }

        /// <summary>
        /// Start time. Together with timestamp, it forms a nanosecond-precision time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NsTime")]
        public long? NsTime{ get; set; }

        /// <summary>
        /// Basic information of the log hit rule template
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateInfo")]
        public LogRuleTemplateInfo[] TemplateInfo{ get; set; }

        /// <summary>
        /// Transaction ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrxId")]
        public long? TrxId{ get; set; }

        /// <summary>
        /// Client port.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientPort")]
        public long? ClientPort{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AffectRows", this.AffectRows);
            this.SetParamSimple(map, prefix + "ErrCode", this.ErrCode);
            this.SetParamSimple(map, prefix + "SqlType", this.SqlType);
            this.SetParamSimple(map, prefix + "TableName", this.TableName);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "PolicyName", this.PolicyName);
            this.SetParamSimple(map, prefix + "DBName", this.DBName);
            this.SetParamSimple(map, prefix + "Sql", this.Sql);
            this.SetParamSimple(map, prefix + "Host", this.Host);
            this.SetParamSimple(map, prefix + "User", this.User);
            this.SetParamSimple(map, prefix + "ExecTime", this.ExecTime);
            this.SetParamSimple(map, prefix + "Timestamp", this.Timestamp);
            this.SetParamSimple(map, prefix + "SentRows", this.SentRows);
            this.SetParamSimple(map, prefix + "ThreadId", this.ThreadId);
            this.SetParamSimple(map, prefix + "CheckRows", this.CheckRows);
            this.SetParamSimple(map, prefix + "CpuTime", this.CpuTime);
            this.SetParamSimple(map, prefix + "IoWaitTime", this.IoWaitTime);
            this.SetParamSimple(map, prefix + "LockWaitTime", this.LockWaitTime);
            this.SetParamSimple(map, prefix + "TrxLivingTime", this.TrxLivingTime);
            this.SetParamSimple(map, prefix + "NsTime", this.NsTime);
            this.SetParamArrayObj(map, prefix + "TemplateInfo.", this.TemplateInfo);
            this.SetParamSimple(map, prefix + "TrxId", this.TrxId);
            this.SetParamSimple(map, prefix + "ClientPort", this.ClientPort);
        }
    }
}

