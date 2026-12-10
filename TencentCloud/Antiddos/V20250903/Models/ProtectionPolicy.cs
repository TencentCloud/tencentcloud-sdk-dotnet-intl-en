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

namespace TencentCloud.Antiddos.V20250903.Models
{
    using System.Collections.Generic;

    public class ProtectionPolicy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Default protection configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultProtection")]
        public DefaultProtectionConfig DefaultProtection{ get; set; }

        /// <summary>
        /// <p>List of IP allowlist and blocklist rules.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IPACLRules")]
        public IPACLRules IPACLRules{ get; set; }

        /// <summary>
        /// <p>List of port filtering rules.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortACLRules")]
        public PortACLRules PortACLRules{ get; set; }

        /// <summary>
        /// <p>List of rate limiting rules.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpeedLimitRules")]
        public SpeedLimitRules SpeedLimitRules{ get; set; }

        /// <summary>
        /// <p>List of packet feature filtering rules.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PacketFilterRules")]
        public PacketFilterRules PacketFilterRules{ get; set; }

        /// <summary>
        /// <p>Region blocking configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GeoBlocking")]
        public GeoBlockingConfig GeoBlocking{ get; set; }

        /// <summary>
        /// <p>Protocol blocking configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtocolBlocking")]
        public ProtocolBlockingConfig ProtocolBlocking{ get; set; }

        /// <summary>
        /// <p>Connection attack protection configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnectionProtection")]
        public ConnectionProtectionConfig ConnectionProtection{ get; set; }

        /// <summary>
        /// <p>Traffic signature configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficSignature")]
        public TrafficSignatureConfig TrafficSignature{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "DefaultProtection.", this.DefaultProtection);
            this.SetParamObj(map, prefix + "IPACLRules.", this.IPACLRules);
            this.SetParamObj(map, prefix + "PortACLRules.", this.PortACLRules);
            this.SetParamObj(map, prefix + "SpeedLimitRules.", this.SpeedLimitRules);
            this.SetParamObj(map, prefix + "PacketFilterRules.", this.PacketFilterRules);
            this.SetParamObj(map, prefix + "GeoBlocking.", this.GeoBlocking);
            this.SetParamObj(map, prefix + "ProtocolBlocking.", this.ProtocolBlocking);
            this.SetParamObj(map, prefix + "ConnectionProtection.", this.ConnectionProtection);
            this.SetParamObj(map, prefix + "TrafficSignature.", this.TrafficSignature);
        }
    }
}

