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

namespace TencentCloud.Ccc.V20200210.Models
{
    using System.Collections.Generic;

    public class CreateAgentCruiseDialingCampaignRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Application id (required) can be found at https://console.cloud.tencent.com/ccc.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public ulong? SdkAppId{ get; set; }

        /// <summary>
        /// Task name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Agent account.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Agent")]
        public string Agent{ get; set; }

        /// <summary>
        /// Single-Round concurrent call volume 1-20.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConcurrencyNumber")]
        public long? ConcurrencyNumber{ get; set; }

        /// <summary>
        /// Task start time. unix timestamp. the task will automatically start after this time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public long? StartTime{ get; set; }

        /// <summary>
        /// Task termination time. unix timestamp. the task will automatically terminate after this time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public long? EndTime{ get; set; }

        /// <summary>
        /// Called list supporting e.164 or number formats without country code.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Callees")]
        public string[] Callees{ get; set; }

        /// <summary>
        /// Calling list using the number formats displayed on the management side.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Callers")]
        public string[] Callers{ get; set; }

        /// <summary>
        /// Being called sequence: 0 for random 1 for in order.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallOrder")]
        public long? CallOrder{ get; set; }

        /// <summary>
        /// Caller custom data, maximum length 1024.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UUI")]
        public string UUI{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Agent", this.Agent);
            this.SetParamSimple(map, prefix + "ConcurrencyNumber", this.ConcurrencyNumber);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamArraySimple(map, prefix + "Callees.", this.Callees);
            this.SetParamArraySimple(map, prefix + "Callers.", this.Callers);
            this.SetParamSimple(map, prefix + "CallOrder", this.CallOrder);
            this.SetParamSimple(map, prefix + "UUI", this.UUI);
        }
    }
}

