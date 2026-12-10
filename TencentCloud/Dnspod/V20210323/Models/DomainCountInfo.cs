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

namespace TencentCloud.Dnspod.V20210323.Models
{
    using System.Collections.Generic;

    public class DomainCountInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Number of eligible domains
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainTotal")]
        public ulong? DomainTotal{ get; set; }

        /// <summary>
        /// Number of all domains that can be viewed by the user
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllTotal")]
        public ulong? AllTotal{ get; set; }

        /// <summary>
        /// Number of domains added under the user account
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MineTotal")]
        public ulong? MineTotal{ get; set; }

        /// <summary>
        /// Number of domains shared with the user
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareTotal")]
        public ulong? ShareTotal{ get; set; }

        /// <summary>
        /// Number of paid domains
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VipTotal")]
        public ulong? VipTotal{ get; set; }

        /// <summary>
        /// Number of suspended domains
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PauseTotal")]
        public ulong? PauseTotal{ get; set; }

        /// <summary>
        /// Number of domains with a DNS configuration error
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorTotal")]
        public ulong? ErrorTotal{ get; set; }

        /// <summary>
        /// Number of locked domains
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LockTotal")]
        public ulong? LockTotal{ get; set; }

        /// <summary>
        /// Number of blocked domains
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpamTotal")]
        public ulong? SpamTotal{ get; set; }

        /// <summary>
        /// Number of domains that will expire within 30 days
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VipExpire")]
        public ulong? VipExpire{ get; set; }

        /// <summary>
        /// Number of domains shared with others
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareOutTotal")]
        public ulong? ShareOutTotal{ get; set; }

        /// <summary>
        /// Number of domains in the specified group
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupTotal")]
        public ulong? GroupTotal{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DomainTotal", this.DomainTotal);
            this.SetParamSimple(map, prefix + "AllTotal", this.AllTotal);
            this.SetParamSimple(map, prefix + "MineTotal", this.MineTotal);
            this.SetParamSimple(map, prefix + "ShareTotal", this.ShareTotal);
            this.SetParamSimple(map, prefix + "VipTotal", this.VipTotal);
            this.SetParamSimple(map, prefix + "PauseTotal", this.PauseTotal);
            this.SetParamSimple(map, prefix + "ErrorTotal", this.ErrorTotal);
            this.SetParamSimple(map, prefix + "LockTotal", this.LockTotal);
            this.SetParamSimple(map, prefix + "SpamTotal", this.SpamTotal);
            this.SetParamSimple(map, prefix + "VipExpire", this.VipExpire);
            this.SetParamSimple(map, prefix + "ShareOutTotal", this.ShareOutTotal);
            this.SetParamSimple(map, prefix + "GroupTotal", this.GroupTotal);
        }
    }
}

