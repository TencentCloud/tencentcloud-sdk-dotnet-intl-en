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

namespace TencentCloud.Cdb.V20170320.Models
{
    using System.Collections.Generic;

    public class Outbound : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Policy, which can be ACCEPT or DROP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public string Action{ get; set; }

        /// <summary>
        /// Destination IP or IP range, such as 172.16.0.0/12
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CidrIp")]
        public string CidrIp{ get; set; }

        /// <summary>
        /// Port or port range
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortRange")]
        public string PortRange{ get; set; }

        /// <summary>
        /// Network protocol. UDP and TCP are supported
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpProtocol")]
        public string IpProtocol{ get; set; }

        /// <summary>
        /// The direction of the rule, which is OUTPUT for inbound rules
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Dir")]
        public string Dir{ get; set; }

        /// <summary>
        /// Address module
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AddressModule")]
        public string AddressModule{ get; set; }

        /// <summary>
        /// Rule description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Desc")]
        public string Desc{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamSimple(map, prefix + "CidrIp", this.CidrIp);
            this.SetParamSimple(map, prefix + "PortRange", this.PortRange);
            this.SetParamSimple(map, prefix + "IpProtocol", this.IpProtocol);
            this.SetParamSimple(map, prefix + "Dir", this.Dir);
            this.SetParamSimple(map, prefix + "AddressModule", this.AddressModule);
            this.SetParamSimple(map, prefix + "Desc", this.Desc);
        }
    }
}

