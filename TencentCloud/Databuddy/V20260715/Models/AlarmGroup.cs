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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class AlarmGroup : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Notification channel ID, which can be obtained through the notification channel-related APIs of the basic platform.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public string ChannelId{ get; set; }

        /// <summary>
        /// <p>Notification channel name, which can be a user group name or an email address.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelName")]
        public string ChannelName{ get; set; }

        /// <summary>
        /// <p>Whether to enable the email channel. Default value: false.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsEmailChannel")]
        public bool? IsEmailChannel{ get; set; }

        /// <summary>
        /// <p>List of alarm conditions. Valid values: <br>START: Start<br>SUCCESS: Success<br>FAILURE: Failure<br>MONITOR_INDICATOR_ALARM: Monitoring indicator alarm</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmConditions")]
        public string[] AlarmConditions{ get; set; }

        /// <summary>
        /// <p>Notification channel type. Valid values: 0: Unspecified, 1: Email, 2: Webhook, 3: Teams, 4: Slack.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelType")]
        public long? ChannelType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "ChannelName", this.ChannelName);
            this.SetParamSimple(map, prefix + "IsEmailChannel", this.IsEmailChannel);
            this.SetParamArraySimple(map, prefix + "AlarmConditions.", this.AlarmConditions);
            this.SetParamSimple(map, prefix + "ChannelType", this.ChannelType);
        }
    }
}

