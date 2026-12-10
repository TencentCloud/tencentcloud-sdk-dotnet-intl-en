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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class ScanTaskRecordItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Task ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskID")]
        public string TaskID{ get; set; }

        /// <summary>
        /// <p>Task status.</p><p>Valid values:</p><ul><li>completed: The task is completed.</li><li>failed: The task failed.</li><li>running: The task is running.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Task progress</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Progress")]
        public ulong? Progress{ get; set; }

        /// <summary>
        /// <p>Consumed quota.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CostQuota")]
        public ulong? CostQuota{ get; set; }

        /// <summary>
        /// <p>Task creation time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>Task end time.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// <p>Task source.</p><p>Valid values:</p><ul><li>cspm_cron: Scheduled detection task</li><li>cspm_manual: Manual detection task</li><li>cspm_increment_asset: Incremental asset detection task</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskSource")]
        public string TaskSource{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskID", this.TaskID);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Progress", this.Progress);
            this.SetParamSimple(map, prefix + "CostQuota", this.CostQuota);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "TaskSource", this.TaskSource);
        }
    }
}

