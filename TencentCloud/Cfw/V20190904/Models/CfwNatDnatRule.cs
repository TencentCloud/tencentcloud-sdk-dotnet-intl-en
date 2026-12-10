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

namespace TencentCloud.Cfw.V20190904.Models
{
    using System.Collections.Generic;

    public class CfwNatDnatRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Network protocol. Valid values: TCP or UDP.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpProtocol")]
        public string IpProtocol{ get; set; }

        /// <summary>
        /// Elastic IP.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIpAddress")]
        public string PublicIpAddress{ get; set; }

        /// <summary>
        /// Public port.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicPort")]
        public long? PublicPort{ get; set; }

        /// <summary>
        /// Private address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIpAddress")]
        public string PrivateIpAddress{ get; set; }

        /// <summary>
        /// Private port.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivatePort")]
        public long? PrivatePort{ get; set; }

        /// <summary>
        /// The description of NAT firewall forwarding rules.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IpProtocol", this.IpProtocol);
            this.SetParamSimple(map, prefix + "PublicIpAddress", this.PublicIpAddress);
            this.SetParamSimple(map, prefix + "PublicPort", this.PublicPort);
            this.SetParamSimple(map, prefix + "PrivateIpAddress", this.PrivateIpAddress);
            this.SetParamSimple(map, prefix + "PrivatePort", this.PrivatePort);
            this.SetParamSimple(map, prefix + "Description", this.Description);
        }
    }
}

