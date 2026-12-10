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

namespace TencentCloud.Config.V20220802.Models
{
    using System.Collections.Generic;

    public class AlarmPolicyRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Unique alarm policy ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmPolicyId")]
        public ulong? AlarmPolicyId{ get; set; }

        /// <summary>
        /// Policy name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Event type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// Valid values: 1 (current account) and 2 (multi-account).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EventScope")]
        public long?[] EventScope{ get; set; }

        /// <summary>
        /// Valid values: 1 (high risk), 2 (medium risk), and 3 (low risk).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskLevel")]
        public long?[] RiskLevel{ get; set; }

        /// <summary>
        /// Notification cycle. Value range: 1 to 7, representing Monday to Sunday respectively.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoticePeriod")]
        public long?[] NoticePeriod{ get; set; }

        /// <summary>
        /// Notification period
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoticeTime")]
        public string NoticeTime{ get; set; }

        /// <summary>
        /// Notification mechanism
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotificationMechanism")]
        public string NotificationMechanism{ get; set; }

        /// <summary>
        /// Policy status. Valid values: 1 (enabled) and 2 (disabled).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// Policy description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AlarmPolicyId", this.AlarmPolicyId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArraySimple(map, prefix + "EventScope.", this.EventScope);
            this.SetParamArraySimple(map, prefix + "RiskLevel.", this.RiskLevel);
            this.SetParamArraySimple(map, prefix + "NoticePeriod.", this.NoticePeriod);
            this.SetParamSimple(map, prefix + "NoticeTime", this.NoticeTime);
            this.SetParamSimple(map, prefix + "NotificationMechanism", this.NotificationMechanism);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Description", this.Description);
        }
    }
}

