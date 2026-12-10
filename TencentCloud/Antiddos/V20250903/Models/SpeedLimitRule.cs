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

    public class SpeedLimitRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>IP protocol number. For valid values, see <a href="https://en.wikipedia.org/wiki/List_of_IP_protocol_numbers">List of IP protocol numbers</a>.</p><p>Format: a number in the range of 0-255. A single IP protocol number or an IP protocol number range is supported.</p><p><code>0-255</code> indicates all protocols.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IPProtocolNumbers")]
        public string[] IPProtocolNumbers{ get; set; }

        /// <summary>
        /// <p>List of destination port ranges.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestinationPortRanges")]
        public PortRange[] DestinationPortRanges{ get; set; }

        /// <summary>
        /// <p>Rate limiting aggregation dimension.</p><p>Valid values:</p><ul><li>destination_ip: Aggregates by destination IP.</li><li>source_destination_ip: Aggregates by source IP + destination IP.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// <p>Traffic bandwidth limit.</p><p>Value range: [0, 4294967295]</p><p>Unit: bps</p><p>0 indicates no limit. At least one of BandwidthLimit and PacketRateLimit must be set to a value greater than 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BandwidthLimit")]
        public ulong? BandwidthLimit{ get; set; }

        /// <summary>
        /// <p>Packet rate limit.</p><p>Value range: [0, 4294967295]</p><p>Unit: pps</p><p>0 indicates no limit. At least one of BandwidthLimit and PacketRateLimit must be set to a value greater than 0.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PacketRateLimit")]
        public ulong? PacketRateLimit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "IPProtocolNumbers.", this.IPProtocolNumbers);
            this.SetParamArrayObj(map, prefix + "DestinationPortRanges.", this.DestinationPortRanges);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "BandwidthLimit", this.BandwidthLimit);
            this.SetParamSimple(map, prefix + "PacketRateLimit", this.PacketRateLimit);
        }
    }
}

