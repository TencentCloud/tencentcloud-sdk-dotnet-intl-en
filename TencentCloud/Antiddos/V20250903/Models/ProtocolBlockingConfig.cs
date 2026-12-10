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

    public class ProtocolBlockingConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>TCP protocol blocking.</p><p>Valid values:</p><ul><li>on: Enable</li><li>off: Disable</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TCPProtocol")]
        public string TCPProtocol{ get; set; }

        /// <summary>
        /// <p>UDP protocol blocking.</p><p>Valid values:</p><ul><li>on: Enable</li><li>off: Disable</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UDPProtocol")]
        public string UDPProtocol{ get; set; }

        /// <summary>
        /// <p>ICMP protocol blocking.</p><p>Valid values:</p><ul><li>on: Enable</li><li>off: Disable</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ICMPProtocol")]
        public string ICMPProtocol{ get; set; }

        /// <summary>
        /// <p>Blocking of other protocols (protocols other than TCP/UDP/ICMP).</p><p>Valid values:</p><ul><li>on: Enable</li><li>off: Disable</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OtherProtocol")]
        public string OtherProtocol{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TCPProtocol", this.TCPProtocol);
            this.SetParamSimple(map, prefix + "UDPProtocol", this.UDPProtocol);
            this.SetParamSimple(map, prefix + "ICMPProtocol", this.ICMPProtocol);
            this.SetParamSimple(map, prefix + "OtherProtocol", this.OtherProtocol);
        }
    }
}

