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

namespace TencentCloud.Mna.V20210119.Models
{
    using System.Collections.Generic;

    public class AccessPointInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Access point operator.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vendor")]
        public string Vendor{ get; set; }

        /// <summary>
        /// <p>Endpoint address.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicAddr")]
        public string PublicAddr{ get; set; }

        /// <summary>
        /// <p>Access point region.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>Access point region.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BigArea")]
        public string BigArea{ get; set; }

        /// <summary>
        /// <p>Whether the access point is available.</p><p>Enumeration value:</p><ul><li>true: The access point is available.</li><li>false: The access point is unavailable.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Available")]
        public bool? Available{ get; set; }

        /// <summary>
        /// <p>Cluster ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GwGroupId")]
        public string GwGroupId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Vendor", this.Vendor);
            this.SetParamSimple(map, prefix + "PublicAddr", this.PublicAddr);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "BigArea", this.BigArea);
            this.SetParamSimple(map, prefix + "Available", this.Available);
            this.SetParamSimple(map, prefix + "GwGroupId", this.GwGroupId);
        }
    }
}

