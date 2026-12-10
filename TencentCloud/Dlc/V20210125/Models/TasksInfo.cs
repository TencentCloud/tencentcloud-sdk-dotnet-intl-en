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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class TasksInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Task type. Valid values: `SQLTask` (SQL query task), `SparkSQLTask` (Spark SQL query task).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public string TaskType{ get; set; }

        /// <summary>
        /// Fault tolerance policy. `Proceed`: continues to execute subsequent tasks after the current task fails or is canceled. `Terminate`: terminates the execution of subsequent tasks after the current task fails or is canceled, and marks all subsequent tasks as canceled.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureTolerance")]
        public string FailureTolerance{ get; set; }

        /// <summary>
        /// Base64-encrypted SQL statements separated by ";". Up to 50 tasks can be submitted at a time, and they will be executed strictly in sequence.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SQL")]
        public string SQL{ get; set; }

        /// <summary>
        /// Configuration information of the task. Currently, only `SparkSQLTask` tasks are supported.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Config")]
        public KVPair[] Config{ get; set; }

        /// <summary>
        /// User-defined parameters of the task
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Params")]
        public KVPair[] Params{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskType", this.TaskType);
            this.SetParamSimple(map, prefix + "FailureTolerance", this.FailureTolerance);
            this.SetParamSimple(map, prefix + "SQL", this.SQL);
            this.SetParamArrayObj(map, prefix + "Config.", this.Config);
            this.SetParamArrayObj(map, prefix + "Params.", this.Params);
        }
    }
}

