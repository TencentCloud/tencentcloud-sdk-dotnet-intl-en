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

    public class TrafficSignatureConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Switch for traffic signature configuration.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public string Switch{ get; set; }

        /// <summary>
        /// <p>Traffic signature key.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficSignatureKeys")]
        public string[] TrafficSignatureKeys{ get; set; }

        /// <summary>
        /// <p>Port range for UDP protocol verification. Multiple ports or port ranges are supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UdpCheckPortRanges")]
        public PortRange[] UdpCheckPortRanges{ get; set; }

        /// <summary>
        /// <p>Port range for TCP protocol verification. Multiple ports or port ranges are supported.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TcpCheckPortRanges")]
        public PortRange[] TcpCheckPortRanges{ get; set; }

        /// <summary>
        /// <p>Start offset of the signature in the packet payload for the UDP protocol. The offset ranges from 0 to 100 bytes. Default value: 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UdpTrafficSignatureOffset")]
        public ulong? UdpTrafficSignatureOffset{ get; set; }

        /// <summary>
        /// <p>Start offset of the signature in the packet payload for the TCP protocol. The offset ranges from 0 to 100 bytes. Default value: 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TcpTrafficSignatureOffset")]
        public long? TcpTrafficSignatureOffset{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamArraySimple(map, prefix + "TrafficSignatureKeys.", this.TrafficSignatureKeys);
            this.SetParamArrayObj(map, prefix + "UdpCheckPortRanges.", this.UdpCheckPortRanges);
            this.SetParamArrayObj(map, prefix + "TcpCheckPortRanges.", this.TcpCheckPortRanges);
            this.SetParamSimple(map, prefix + "UdpTrafficSignatureOffset", this.UdpTrafficSignatureOffset);
            this.SetParamSimple(map, prefix + "TcpTrafficSignatureOffset", this.TcpTrafficSignatureOffset);
        }
    }
}

