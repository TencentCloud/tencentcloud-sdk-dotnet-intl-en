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

    public class PacketMatchContent : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Format type of the match Value.</p><p>Valid values:</p><ul><li>string: Plaintext string.</li><li>hex: Hexadecimal string.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// <p>Match value. When Type=string, it is a plaintext string, for example, <code>GET /index</code>; When Type=hex, it is a hexadecimal string, for example, <code>0x7e2f68656c6c6f</code>.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Value")]
        public string Value{ get; set; }

        /// <summary>
        /// <p>Match start offset, calculated from the match start position (MatchBegin).</p><p>Value range: [0, 1500]</p><p>Unit: byte</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// <p>Inspection depth, that is, the maximum number of bytes to inspect starting from Offset.</p><p>Value range: [0, 1500]</p><p>Unit: byte</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Depth")]
        public ulong? Depth{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Value", this.Value);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Depth", this.Depth);
        }
    }
}

