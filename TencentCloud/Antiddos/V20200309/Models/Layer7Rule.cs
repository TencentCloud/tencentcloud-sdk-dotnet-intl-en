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

namespace TencentCloud.Antiddos.V20200309.Models
{
    using System.Collections.Generic;

    public class Layer7Rule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Domain name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// List of forwarding types
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyTypeList")]
        public ProxyTypeInfo[] ProxyTypeList{ get; set; }

        /// <summary>
        /// List of real servers
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealServers")]
        public SourceServer[] RealServers{ get; set; }

        /// <summary>
        /// Information of the Anti-DDoS instance
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceDetails")]
        public InstanceRelation[] InstanceDetails{ get; set; }

        /// <summary>
        /// Information of the Anti-DDoS instance configured
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceDetailRule")]
        public RuleInstanceRelation[] InstanceDetailRule{ get; set; }

        /// <summary>
        /// Protocol
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// Port number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vport")]
        public long? Vport{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamArrayObj(map, prefix + "ProxyTypeList.", this.ProxyTypeList);
            this.SetParamArrayObj(map, prefix + "RealServers.", this.RealServers);
            this.SetParamArrayObj(map, prefix + "InstanceDetails.", this.InstanceDetails);
            this.SetParamArrayObj(map, prefix + "InstanceDetailRule.", this.InstanceDetailRule);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "Vport", this.Vport);
        }
    }
}

