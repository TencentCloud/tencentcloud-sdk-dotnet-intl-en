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

namespace TencentCloud.Gaap.V20180529.Models
{
    using System.Collections.Generic;

    public class RealServerBindSetReq : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Origin server ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealServerId")]
        public string RealServerId{ get; set; }

        /// <summary>
        /// Origin server port
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealServerPort")]
        public ulong? RealServerPort{ get; set; }

        /// <summary>
        /// Origin server IP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealServerIP")]
        public string RealServerIP{ get; set; }

        /// <summary>
        /// Origin server weight
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealServerWeight")]
        public ulong? RealServerWeight{ get; set; }

        /// <summary>
        /// Role of the origin server. Values: `master` (primary origin server); `slave` (secondary origin server). This parameter only takes effect when origin failover is enabled for the listener.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealServerFailoverRole")]
        public string RealServerFailoverRole{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RealServerId", this.RealServerId);
            this.SetParamSimple(map, prefix + "RealServerPort", this.RealServerPort);
            this.SetParamSimple(map, prefix + "RealServerIP", this.RealServerIP);
            this.SetParamSimple(map, prefix + "RealServerWeight", this.RealServerWeight);
            this.SetParamSimple(map, prefix + "RealServerFailoverRole", this.RealServerFailoverRole);
        }
    }
}

