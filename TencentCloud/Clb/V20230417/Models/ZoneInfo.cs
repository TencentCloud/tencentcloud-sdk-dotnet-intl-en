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

namespace TencentCloud.Clb.V20230417.Models
{
    using System.Collections.Generic;

    public class ZoneInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Unique ID of the AZ in numeric form, such as 100001
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public ulong? ZoneId{ get; set; }

        /// <summary>
        /// Unique ID of the AZ in string format, such as ap-guangzhou-1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// AZ name, such as Guangzhou 1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneName")]
        public string ZoneName{ get; set; }

        /// <summary>
        /// Region of the availability zone, such as ap-guangzhou.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneRegion")]
        public string ZoneRegion{ get; set; }

        /// <summary>
        /// Whether the availability zone is a local availability zone. For example, false.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalZone")]
        public bool? LocalZone{ get; set; }

        /// <summary>
        /// Whether the availability zone is an edge availability zone. For example, false.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EdgeZone")]
        public bool? EdgeZone{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamSimple(map, prefix + "ZoneName", this.ZoneName);
            this.SetParamSimple(map, prefix + "ZoneRegion", this.ZoneRegion);
            this.SetParamSimple(map, prefix + "LocalZone", this.LocalZone);
            this.SetParamSimple(map, prefix + "EdgeZone", this.EdgeZone);
        }
    }
}

