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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class ModifyInspectionSettingsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Inspection type. Valid values: FixedTime and RealTime.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Task configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Settings")]
        public InspectionTaskSettings[] Settings{ get; set; }

        /// <summary>
        /// Start timestamp.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public long? StartTime{ get; set; }

        /// <summary>
        /// End timestamp.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public long? EndTime{ get; set; }

        /// <summary>
        /// Inspection cycle, such as EveryDay, EveryWeek or EveryMonth.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Strategy")]
        public string Strategy{ get; set; }

        /// <summary>
        /// Start time of each day.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Clock")]
        public string Clock{ get; set; }

        /// <summary>
        /// Day of the week.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DayOfWeek")]
        public string DayOfWeek{ get; set; }

        /// <summary>
        /// Day of the month.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DayOfMonth")]
        public string DayOfMonth{ get; set; }

        /// <summary>
        /// Inspection job ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobId")]
        public string JobId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArrayObj(map, prefix + "Settings.", this.Settings);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Strategy", this.Strategy);
            this.SetParamSimple(map, prefix + "Clock", this.Clock);
            this.SetParamSimple(map, prefix + "DayOfWeek", this.DayOfWeek);
            this.SetParamSimple(map, prefix + "DayOfMonth", this.DayOfMonth);
            this.SetParamSimple(map, prefix + "JobId", this.JobId);
        }
    }
}

