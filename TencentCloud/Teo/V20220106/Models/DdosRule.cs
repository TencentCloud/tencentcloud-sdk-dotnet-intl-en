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

    public class DdosRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// DDoS mitigation level
        /// Note: This field may return `null`, indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DdosStatusInfo")]
        public DDoSStatusInfo DdosStatusInfo{ get; set; }

        /// <summary>
        /// DDoS regional blocking
        /// Note: This field may return `null`, indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DdosGeoIp")]
        public DDoSGeoIp DdosGeoIp{ get; set; }

        /// <summary>
        /// DDoS blocklist/allowlist
        /// Note: This field may return `null`, indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DdosAllowBlock")]
        public DdosAllowBlock DdosAllowBlock{ get; set; }

        /// <summary>
        /// Protocol blocking and null session protection
        /// Note: This field may return `null`, indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DdosAntiPly")]
        public DDoSAntiPly DdosAntiPly{ get; set; }

        /// <summary>
        /// DDoS feature filtering
        /// Note: This field may return `null`, indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DdosPacketFilter")]
        public DdosPacketFilter DdosPacketFilter{ get; set; }

        /// <summary>
        /// DDoS port filtering
        /// Note: This field may return `null`, indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DdosAcl")]
        public DdosAcls DdosAcl{ get; set; }

        /// <summary>
        /// DDoS mitigation switch. `on`: Enable; `off`: Disable.
        /// Note: This field may return `null`, indicating that no valid value can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public string Switch{ get; set; }

        /// <summary>
        /// Whether to enable UDP fragmentation. `on`: Enable; `off`: Disable.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UdpShardOpen")]
        public string UdpShardOpen{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "DdosStatusInfo.", this.DdosStatusInfo);
            this.SetParamObj(map, prefix + "DdosGeoIp.", this.DdosGeoIp);
            this.SetParamObj(map, prefix + "DdosAllowBlock.", this.DdosAllowBlock);
            this.SetParamObj(map, prefix + "DdosAntiPly.", this.DdosAntiPly);
            this.SetParamObj(map, prefix + "DdosPacketFilter.", this.DdosPacketFilter);
            this.SetParamObj(map, prefix + "DdosAcl.", this.DdosAcl);
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamSimple(map, prefix + "UdpShardOpen", this.UdpShardOpen);
        }
    }
}

