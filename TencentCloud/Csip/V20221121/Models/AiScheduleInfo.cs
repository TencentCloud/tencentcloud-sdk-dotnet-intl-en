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

    public class AiScheduleInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>AI scheduled task ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleId")]
        public string ScheduleId{ get; set; }

        /// <summary>
        /// <p>Task name. Maximum 128 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>Execution prompt. Maximum 2048 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Prompts")]
        public string Prompts{ get; set; }

        /// <summary>
        /// <p>Status. Valid values: 1 (enabled) and 2 (disabled).</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>Trigger</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Triggers")]
        public AiScheduleTriggerInfo[] Triggers{ get; set; }

        /// <summary>
        /// <p>Maximum trigger count. 0 indicates unlimited.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxFireCount")]
        public long? MaxFireCount{ get; set; }

        /// <summary>
        /// <p>Triggered count.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentFireCount")]
        public long? CurrentFireCount{ get; set; }

        /// <summary>
        /// <p>Effective start time, Unix timestamp in milliseconds. 0 indicates immediate effect.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public long? StartTime{ get; set; }

        /// <summary>
        /// <p>Effective end time, Unix timestamp in milliseconds. 0 indicates never expires.</p>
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
        /// <p>Identity information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Identity")]
        public AIScheduleUserIdentity Identity{ get; set; }

        /// <summary>
        /// <p>Scheduled task type. HUNT: scheduled task for hunting analysis. This field is not returned for general tasks (general tasks are used by default).</p><p>Valid values:</p><ul><li>HUNT: scheduled task for hunting analysis</li></ul><p>Default value: GENERAL</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScheduleType")]
        public string ScheduleType{ get; set; }

        /// <summary>
        /// <p>Primary key of the configuration for the scheduled hunting analysis task. Returned only when ScheduleType=HUNT. Used for displaying and locating the configuration record in edit mode.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigId")]
        public string ConfigId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ScheduleId", this.ScheduleId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Prompts", this.Prompts);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamArrayObj(map, prefix + "Triggers.", this.Triggers);
            this.SetParamSimple(map, prefix + "MaxFireCount", this.MaxFireCount);
            this.SetParamSimple(map, prefix + "CurrentFireCount", this.CurrentFireCount);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamObj(map, prefix + "Identity.", this.Identity);
            this.SetParamSimple(map, prefix + "ScheduleType", this.ScheduleType);
            this.SetParamSimple(map, prefix + "ConfigId", this.ConfigId);
        }
    }
}

