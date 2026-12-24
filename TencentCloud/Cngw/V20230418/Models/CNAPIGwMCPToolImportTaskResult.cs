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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class CNAPIGwMCPToolImportTaskResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Number of failed imports.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailedCount")]
        public ulong? FailedCount{ get; set; }

        /// <summary>
        /// <p>Total number of processed imported tools.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcessedCount")]
        public ulong? ProcessedCount{ get; set; }

        /// <summary>
        /// <p>Number of successfully imported tools.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuccessCount")]
        public ulong? SuccessCount{ get; set; }

        /// <summary>
        /// <p>Task end time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskEndTime")]
        public string TaskEndTime{ get; set; }

        /// <summary>
        /// <p>Task ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// <p>Task start time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStartTime")]
        public string TaskStartTime{ get; set; }

        /// <summary>
        /// <p>Task status.</p><p>Enumeration values:</p><ul><li>Running: Running</li><li>End: Ended</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskStatus")]
        public string TaskStatus{ get; set; }

        /// <summary>
        /// <p>Import result details.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToolsImportResult")]
        public CNAPIGwMCPToolImportResult[] ToolsImportResult{ get; set; }

        /// <summary>
        /// <p>Total number of Tools to be imported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public ulong? TotalCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FailedCount", this.FailedCount);
            this.SetParamSimple(map, prefix + "ProcessedCount", this.ProcessedCount);
            this.SetParamSimple(map, prefix + "SuccessCount", this.SuccessCount);
            this.SetParamSimple(map, prefix + "TaskEndTime", this.TaskEndTime);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "TaskStartTime", this.TaskStartTime);
            this.SetParamSimple(map, prefix + "TaskStatus", this.TaskStatus);
            this.SetParamArrayObj(map, prefix + "ToolsImportResult.", this.ToolsImportResult);
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
        }
    }
}

