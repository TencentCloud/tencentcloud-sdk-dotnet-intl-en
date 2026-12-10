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

namespace TencentCloud.Gpm.V20200820.Models
{
    using System.Collections.Generic;

    public class MatchTicket : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// MatchTicket ID. It can contain up to 128 characters, supporting [a-zA-Z0-9-\.]*.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// MatchCode
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchCode")]
        public string MatchCode{ get; set; }

        /// <summary>
        /// Different structure serialized results will be returned according to the MatchType.
        /// Note: this field may return `null`, indicating that no valid value is obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchResult")]
        public string MatchResult{ get; set; }

        /// <summary>
        /// Matchmaking type. Valid values: NORMAL, GSE
        /// Note: this field may return `null`, indicating that no valid value is obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchType")]
        public string MatchType{ get; set; }

        /// <summary>
        /// Player information list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Players")]
        public Player[] Players{ get; set; }

        /// <summary>
        /// Matching status. Valid values: SEARCHING (matching), PLACING (pending match), COMPLETED (match completed), CANCELLED (match cancelled), TIMEDOUT (match timeouts), FAILED (match failed)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Matching status descriptions
        /// Note: this field may return `null`, indicating that no valid value is obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusMessage")]
        public string StatusMessage{ get; set; }

        /// <summary>
        /// Reason for the matching status
        /// Note: this field may return `null`, indicating that no valid value is obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusReason")]
        public string StatusReason{ get; set; }

        /// <summary>
        /// The time when the GPM received the matchmaking request, for example "2020-08-17T08:14:38.077Z".
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// The time when the matchmaking request stopped executing due to the completion, failure, timeout, or cancellation, for example "2020-08-17T08:14:38.077Z".
        /// Note: this field may return `null`, indicating that no valid value is obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "MatchCode", this.MatchCode);
            this.SetParamSimple(map, prefix + "MatchResult", this.MatchResult);
            this.SetParamSimple(map, prefix + "MatchType", this.MatchType);
            this.SetParamArrayObj(map, prefix + "Players.", this.Players);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "StatusMessage", this.StatusMessage);
            this.SetParamSimple(map, prefix + "StatusReason", this.StatusReason);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
        }
    }
}

