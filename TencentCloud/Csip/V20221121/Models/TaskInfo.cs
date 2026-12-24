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

    public class TaskInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Detection time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanTime")]
        public string ScanTime{ get; set; }

        /// <summary>
        /// <p>Task ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskID")]
        public string TaskID{ get; set; }

        /// <summary>
        /// <p>Task status.</p><p>Valid values:</p><ul><li>completed: Task completed</li><li>failed: Task failed</li><li>running: Task in progress</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Task progress</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Progress")]
        public ulong? Progress{ get; set; }

        /// <summary>
        /// <p>Total number of subtasks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubTaskTotal")]
        public ulong? SubTaskTotal{ get; set; }

        /// <summary>
        /// <p>Number of completed subtasks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubTaskFinished")]
        public ulong? SubTaskFinished{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ScanTime", this.ScanTime);
            this.SetParamSimple(map, prefix + "TaskID", this.TaskID);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Progress", this.Progress);
            this.SetParamSimple(map, prefix + "SubTaskTotal", this.SubTaskTotal);
            this.SetParamSimple(map, prefix + "SubTaskFinished", this.SubTaskFinished);
        }
    }
}

