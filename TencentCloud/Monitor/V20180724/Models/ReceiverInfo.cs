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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class ReceiverInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Start time of the alarm period. Value range: [0,86400). Convert the Unix timestamp to Beijing time and then remove the date. For example, 7200 indicates “10:0:0”.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public long? StartTime{ get; set; }

        /// <summary>
        /// End time of the alarm period. The meaning is the same as that of StartTime.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public long? EndTime{ get; set; }

        /// <summary>
        /// Alarm notification method. Valid values: "SMS", "SITE", "EMAIL", "CALL", and "WECHAT".
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NotifyWay")]
        public string[] NotifyWay{ get; set; }

        /// <summary>
        /// Recipient type. Valid values: group and user.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReceiverType")]
        public string ReceiverType{ get; set; }

        /// <summary>
        /// ReceiverId
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// Alarm call notification time. Valid values: OCCUR (indicating that a notice is sent when the alarm is triggered) and RECOVER (indicating that a notice is sent when the alarm is recovered).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SendFor")]
        public string[] SendFor{ get; set; }

        /// <summary>
        /// UID of the phone call alarm.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UidList")]
        public long?[] UidList{ get; set; }

        /// <summary>
        /// Number of alarm call rounds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoundNumber")]
        public long? RoundNumber{ get; set; }

        /// <summary>
        /// Alarm call intervals for individuals in seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PersonInterval")]
        public long? PersonInterval{ get; set; }

        /// <summary>
        /// Intervals of alarm call rounds in seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoundInterval")]
        public long? RoundInterval{ get; set; }

        /// <summary>
        /// Notification method when an alarm is recovered. Valid value: SMS.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecoverNotify")]
        public string[] RecoverNotify{ get; set; }

        /// <summary>
        /// Whether to send an alarm call delivery notice. The value 0 indicates that no notice needs to be sent. The value 1 indicates that a notice needs to be sent.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedSendNotice")]
        public long? NeedSendNotice{ get; set; }

        /// <summary>
        /// Recipient group list. The list of recipient group IDs that is queried by API.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReceiverGroupList")]
        public long?[] ReceiverGroupList{ get; set; }

        /// <summary>
        /// Recipient list. The list of recipient IDs that is queried by API.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReceiverUserList")]
        public long?[] ReceiverUserList{ get; set; }

        /// <summary>
        /// Language of received alarms. Enumerated values: zh-CN and en-US.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReceiveLanguage")]
        public string ReceiveLanguage{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamArraySimple(map, prefix + "NotifyWay.", this.NotifyWay);
            this.SetParamSimple(map, prefix + "ReceiverType", this.ReceiverType);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamArraySimple(map, prefix + "SendFor.", this.SendFor);
            this.SetParamArraySimple(map, prefix + "UidList.", this.UidList);
            this.SetParamSimple(map, prefix + "RoundNumber", this.RoundNumber);
            this.SetParamSimple(map, prefix + "PersonInterval", this.PersonInterval);
            this.SetParamSimple(map, prefix + "RoundInterval", this.RoundInterval);
            this.SetParamArraySimple(map, prefix + "RecoverNotify.", this.RecoverNotify);
            this.SetParamSimple(map, prefix + "NeedSendNotice", this.NeedSendNotice);
            this.SetParamArraySimple(map, prefix + "ReceiverGroupList.", this.ReceiverGroupList);
            this.SetParamArraySimple(map, prefix + "ReceiverUserList.", this.ReceiverUserList);
            this.SetParamSimple(map, prefix + "ReceiveLanguage", this.ReceiveLanguage);
        }
    }
}

