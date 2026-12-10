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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class AlertHistoryRecord : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Alarm record ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordId")]
        public string RecordId{ get; set; }

        /// <summary>
        /// Alarm policy ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmId")]
        public string AlarmId{ get; set; }

        /// <summary>
        /// Alarm policy name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmName")]
        public string AlarmName{ get; set; }

        /// <summary>
        /// ID of the monitored object
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicId")]
        public string TopicId{ get; set; }

        /// <summary>
        /// Name of the monitored object
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicName")]
        public string TopicName{ get; set; }

        /// <summary>
        /// Region of the monitored object
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// Trigger condition
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Trigger")]
        public string Trigger{ get; set; }

        /// <summary>
        /// Number of cycles for which the alarm lasts. An alarm will be triggered only after the trigger condition is met for the number of cycles specified by `TriggerCount`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TriggerCount")]
        public long? TriggerCount{ get; set; }

        /// <summary>
        /// Alert notification sent frequency, in minutes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmPeriod")]
        public long? AlarmPeriod{ get; set; }

        /// <summary>
        /// Notification group
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Notices")]
        public AlertHistoryNotice[] Notices{ get; set; }

        /// <summary>
        /// Duration of the alarm in minutes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public long? Duration{ get; set; }

        /// <summary>
        /// Alarm status. Valid values: `0` (uncleared), `1` (cleared), `2` (expired)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// Alarm occurrence time, Unix timestamp in milliseconds (ms)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public ulong? CreateTime{ get; set; }

        /// <summary>
        /// Corresponding group information when alarm grouping is triggered
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupTriggerCondition")]
        public GroupTriggerConditionInfo[] GroupTriggerCondition{ get; set; }

        /// <summary>
        /// Alarm level. 0: warning (Warn); 1: reminder (Info); 2: urgent (Critical).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmLevel")]
        public ulong? AlarmLevel{ get; set; }

        /// <summary>
        /// Monitored object type.
        /// `0`: The same object is specified for all statements. `1`: An object is separately specified for each statement.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonitorObjectType")]
        public ulong? MonitorObjectType{ get; set; }

        /// <summary>
        /// Notification channel type. 0 represents the internal notification channel of cls. 1 represents the Tencent Cloud observability platform notification channel.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SendType")]
        public ulong? SendType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RecordId", this.RecordId);
            this.SetParamSimple(map, prefix + "AlarmId", this.AlarmId);
            this.SetParamSimple(map, prefix + "AlarmName", this.AlarmName);
            this.SetParamSimple(map, prefix + "TopicId", this.TopicId);
            this.SetParamSimple(map, prefix + "TopicName", this.TopicName);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "Trigger", this.Trigger);
            this.SetParamSimple(map, prefix + "TriggerCount", this.TriggerCount);
            this.SetParamSimple(map, prefix + "AlarmPeriod", this.AlarmPeriod);
            this.SetParamArrayObj(map, prefix + "Notices.", this.Notices);
            this.SetParamSimple(map, prefix + "Duration", this.Duration);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamArrayObj(map, prefix + "GroupTriggerCondition.", this.GroupTriggerCondition);
            this.SetParamSimple(map, prefix + "AlarmLevel", this.AlarmLevel);
            this.SetParamSimple(map, prefix + "MonitorObjectType", this.MonitorObjectType);
            this.SetParamSimple(map, prefix + "SendType", this.SendType);
        }
    }
}

