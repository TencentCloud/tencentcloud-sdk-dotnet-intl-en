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

namespace TencentCloud.Cfs.V20190719.Models
{
    using System.Collections.Generic;

    public class CreateAutoSnapshotPolicyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Snapshot repeat time point, 0-23, in hours.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Hour")]
        public string Hour{ get; set; }

        /// <summary>
        /// Policy name. It supports up to 64 characters and can only include Chinese characters, letters, digits, underscores (_), or hyphens (-).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyName")]
        public string PolicyName{ get; set; }

        /// <summary>
        /// Snapshot repeat day, from Monday to Sunday. 1 indicates Monday and 7 indicates Sunday. Choose one among this parameter, DayOfMonth, and IntervalDays.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DayOfWeek")]
        public string DayOfWeek{ get; set; }

        /// <summary>
        /// Snapshot retention period in days. Default value: 0, which indicates permanent retention.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AliveDays")]
        public ulong? AliveDays{ get; set; }

        /// <summary>
        /// Snapshot repeats monthly. Select a day from 1 to 31, and a snapshot will be automatically created on that day each month. For example, 1 indicates the 1st day. Choose one among this parameter, DayOfWeek, and IntervalDays.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DayOfMonth")]
        public string DayOfMonth{ get; set; }

        /// <summary>
        /// Interval in days. Choose one among this parameter, DayOfWeek, and DayOfMonth.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntervalDays")]
        public ulong? IntervalDays{ get; set; }

        /// <summary>
        /// Snapshot policy tag
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceTags")]
        public TagInfo[] ResourceTags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Hour", this.Hour);
            this.SetParamSimple(map, prefix + "PolicyName", this.PolicyName);
            this.SetParamSimple(map, prefix + "DayOfWeek", this.DayOfWeek);
            this.SetParamSimple(map, prefix + "AliveDays", this.AliveDays);
            this.SetParamSimple(map, prefix + "DayOfMonth", this.DayOfMonth);
            this.SetParamSimple(map, prefix + "IntervalDays", this.IntervalDays);
            this.SetParamArrayObj(map, prefix + "ResourceTags.", this.ResourceTags);
        }
    }
}

