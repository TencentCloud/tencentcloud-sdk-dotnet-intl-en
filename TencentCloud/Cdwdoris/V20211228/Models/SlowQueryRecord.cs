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

namespace TencentCloud.Cdwdoris.V20211228.Models
{
    using System.Collections.Generic;

    public class SlowQueryRecord : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// User query 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OsUser")]
        public string OsUser{ get; set; }

        /// <summary>
        /// ID query
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InitialQueryId")]
        public string InitialQueryId{ get; set; }

        /// <summary>
        /// SQL statement
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sql")]
        public string Sql{ get; set; }

        /// <summary>
        /// Start time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryStartTime")]
        public string QueryStartTime{ get; set; }

        /// <summary>
        /// Execution duration
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DurationMs")]
        public long? DurationMs{ get; set; }

        /// <summary>
        /// The number of read rows
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReadRows")]
        public long? ReadRows{ get; set; }

        /// <summary>
        /// Total number of read bytes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultRows")]
        public long? ResultRows{ get; set; }

        /// <summary>
        /// Result bytes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultBytes")]
        public ulong? ResultBytes{ get; set; }

        /// <summary>
        /// Memory
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemoryUsage")]
        public long? MemoryUsage{ get; set; }

        /// <summary>
        /// Initial query IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InitialAddress")]
        public string InitialAddress{ get; set; }

        /// <summary>
        /// Database name
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DbName")]
        public string DbName{ get; set; }

        /// <summary>
        /// Whether it is a query. 0 indicates no, and 1 indicates query statement.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsQuery")]
        public long? IsQuery{ get; set; }

        /// <summary>
        /// MB format of ResultBytes
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultBytesMB")]
        public float? ResultBytesMB{ get; set; }

        /// <summary>
        /// MemoryUsage, in MB
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemoryUsageMB")]
        public float? MemoryUsageMB{ get; set; }

        /// <summary>
        /// DurationMs, in seconds
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DurationSec")]
        public float? DurationSec{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OsUser", this.OsUser);
            this.SetParamSimple(map, prefix + "InitialQueryId", this.InitialQueryId);
            this.SetParamSimple(map, prefix + "Sql", this.Sql);
            this.SetParamSimple(map, prefix + "QueryStartTime", this.QueryStartTime);
            this.SetParamSimple(map, prefix + "DurationMs", this.DurationMs);
            this.SetParamSimple(map, prefix + "ReadRows", this.ReadRows);
            this.SetParamSimple(map, prefix + "ResultRows", this.ResultRows);
            this.SetParamSimple(map, prefix + "ResultBytes", this.ResultBytes);
            this.SetParamSimple(map, prefix + "MemoryUsage", this.MemoryUsage);
            this.SetParamSimple(map, prefix + "InitialAddress", this.InitialAddress);
            this.SetParamSimple(map, prefix + "DbName", this.DbName);
            this.SetParamSimple(map, prefix + "IsQuery", this.IsQuery);
            this.SetParamSimple(map, prefix + "ResultBytesMB", this.ResultBytesMB);
            this.SetParamSimple(map, prefix + "MemoryUsageMB", this.MemoryUsageMB);
            this.SetParamSimple(map, prefix + "DurationSec", this.DurationSec);
        }
    }
}

