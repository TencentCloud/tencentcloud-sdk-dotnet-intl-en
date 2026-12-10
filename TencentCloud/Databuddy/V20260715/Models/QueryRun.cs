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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class QueryRun : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>End timestamp (in milliseconds)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>Error message of the execution failure</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorMessage")]
        public string ErrorMessage{ get; set; }

        /// <summary>
        /// <p>Subquery execution records</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Executions")]
        public QueryRunExecution[] Executions{ get; set; }

        /// <summary>
        /// <p>SQL script ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryId")]
        public string QueryId{ get; set; }

        /// <summary>
        /// <p>Execution record ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunId")]
        public string RunId{ get; set; }

        /// <summary>
        /// <p>Execution record name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunName")]
        public string RunName{ get; set; }

        /// <summary>
        /// <p>Start timestamp (in milliseconds)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>Execution status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Execution duration (in milliseconds)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeCost")]
        public string TimeCost{ get; set; }

        /// <summary>
        /// <p>SQL syntax tag snapshot: SPARK_SQL-Spark SQL syntax (default), DORIS_SQL-Doris SQL syntax</p><p>Valid values:</p><ul><li>SPARK_SQL: Spark SQL syntax</li><li>DORIS_SQL: Doris SQL syntax</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SqlSyntax")]
        public string SqlSyntax{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "ErrorMessage", this.ErrorMessage);
            this.SetParamArrayObj(map, prefix + "Executions.", this.Executions);
            this.SetParamSimple(map, prefix + "QueryId", this.QueryId);
            this.SetParamSimple(map, prefix + "RunId", this.RunId);
            this.SetParamSimple(map, prefix + "RunName", this.RunName);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "TimeCost", this.TimeCost);
            this.SetParamSimple(map, prefix + "SqlSyntax", this.SqlSyntax);
        }
    }
}

