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

namespace TencentCloud.Teo.V20220106.Models
{
    using System.Collections.Generic;

    public class DDoSAcl : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Destination port used as the end port
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DportEnd")]
        public long? DportEnd{ get; set; }

        /// <summary>
        /// Destination port used as the start port
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DportStart")]
        public long? DportStart{ get; set; }

        /// <summary>
        /// Source port used as the end port
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SportEnd")]
        public long? SportEnd{ get; set; }

        /// <summary>
        /// Source port used as the start port
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SportStart")]
        public long? SportStart{ get; set; }

        /// <summary>
        /// Protocol. Values: `tcp`, `udp`, and `all`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// Action. Values: `drop` (Drop the request); `transmit` (Allow the request); `forward` (Continue to offer protection).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Action")]
        public string Action{ get; set; }

        /// <summary>
        /// Whether it is a system configuration. Values: `0` (manual configuration); `1` (system configuration).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Default")]
        public long? Default{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DportEnd", this.DportEnd);
            this.SetParamSimple(map, prefix + "DportStart", this.DportStart);
            this.SetParamSimple(map, prefix + "SportEnd", this.SportEnd);
            this.SetParamSimple(map, prefix + "SportStart", this.SportStart);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "Action", this.Action);
            this.SetParamSimple(map, prefix + "Default", this.Default);
        }
    }
}

