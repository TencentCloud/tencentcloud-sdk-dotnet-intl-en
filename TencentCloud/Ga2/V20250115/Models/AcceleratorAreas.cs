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

namespace TencentCloud.Ga2.V20250115.Models
{
    using System.Collections.Generic;

    public class AcceleratorAreas : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Acceleration region.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccelerateRegion")]
        public string AccelerateRegion{ get; set; }

        /// <summary>
        /// <p>Bandwidth.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bandwidth")]
        public ulong? Bandwidth{ get; set; }

        /// <summary>
        /// <p>Supports &#39;BGP&#39;, &#39;QUALITY_BGP&#39;, and &#39;STATIC_IP&#39;. Default: BGP.</p><p>Enumeration values:</p><ul><li>BGP: BGP</li><li>STATIC_IP: triple-network</li><li>QUALITY_BGP: dedicated BGP</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IspType")]
        public string IspType{ get; set; }

        /// <summary>
        /// <p>Only IPv4 is supported, and IPv4 is selected by default.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpVersion")]
        public string IpVersion{ get; set; }

        /// <summary>
        /// <p>Acceleration region ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AcceleratorAreaId")]
        public string AcceleratorAreaId{ get; set; }

        /// <summary>
        /// <p>IP.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpAddress")]
        public string[] IpAddress{ get; set; }

        /// <summary>
        /// <p>IP information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpAddressInfoSet")]
        public IpAddressInfoSet[] IpAddressInfoSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AccelerateRegion", this.AccelerateRegion);
            this.SetParamSimple(map, prefix + "Bandwidth", this.Bandwidth);
            this.SetParamSimple(map, prefix + "IspType", this.IspType);
            this.SetParamSimple(map, prefix + "IpVersion", this.IpVersion);
            this.SetParamSimple(map, prefix + "AcceleratorAreaId", this.AcceleratorAreaId);
            this.SetParamArraySimple(map, prefix + "IpAddress.", this.IpAddress);
            this.SetParamArrayObj(map, prefix + "IpAddressInfoSet.", this.IpAddressInfoSet);
        }
    }
}

