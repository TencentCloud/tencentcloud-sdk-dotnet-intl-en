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

    public class AiScheduleTaskInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Task ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// <p>ID of the associated AI scheduled task.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleId")]
        public string ScheduleId{ get; set; }

        /// <summary>
        /// <p>ID of the trigger that triggered this task.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerId")]
        public string TriggerId{ get; set; }

        /// <summary>
        /// <p>Unique session ID for the Agent call.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }

        /// <summary>
        /// <p>Execution status.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>Agent output or error details.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Result")]
        public string Result{ get; set; }

        /// <summary>
        /// <p>Scheduled trigger time, Unix timestamp in milliseconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduledTime")]
        public long? ScheduledTime{ get; set; }

        /// <summary>
        /// <p>Actual start time, Unix timestamp in milliseconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public long? StartTime{ get; set; }

        /// <summary>
        /// <p>Completion time, Unix timestamp in milliseconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public long? EndTime{ get; set; }

        /// <summary>
        /// <p>Creation time, Unix timestamp in milliseconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public long? CreateTime{ get; set; }

        /// <summary>
        /// <p>Update time, Unix timestamp in milliseconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public long? UpdateTime{ get; set; }

        /// <summary>
        /// <p>Scheduled task name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskName")]
        public string TaskName{ get; set; }

        /// <summary>
        /// <p>Scheduled task prompt</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prompts")]
        public string Prompts{ get; set; }

        /// <summary>
        /// <p>Task type</p><p>Enum values:</p><ul><li>HUNT: Hunting analysis scheduled task</li><li>SELFDEF: Custom scheduled task</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleType")]
        public string ScheduleType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "ScheduleId", this.ScheduleId);
            this.SetParamSimple(map, prefix + "TriggerId", this.TriggerId);
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Result", this.Result);
            this.SetParamSimple(map, prefix + "ScheduledTime", this.ScheduledTime);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "TaskName", this.TaskName);
            this.SetParamSimple(map, prefix + "Prompts", this.Prompts);
            this.SetParamSimple(map, prefix + "ScheduleType", this.ScheduleType);
        }
    }
}

