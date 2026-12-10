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

namespace TencentCloud.Postgres.V20170312.Models
{
    using System.Collections.Generic;

    public class RegionInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Region abbreviation
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// Region name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionName")]
        public string RegionName{ get; set; }

        /// <summary>
        /// Region number
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionId")]
        public ulong? RegionId{ get; set; }

        /// <summary>
        /// Availability status. UNAVAILABLE: unavailable, AVAILABLE: available
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionState")]
        public string RegionState{ get; set; }

        /// <summary>
        /// Whether the international site is supported in this region. valid values: 0 (no support), 1 (support).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportInternational")]
        public ulong? SupportInternational{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "RegionName", this.RegionName);
            this.SetParamSimple(map, prefix + "RegionId", this.RegionId);
            this.SetParamSimple(map, prefix + "RegionState", this.RegionState);
            this.SetParamSimple(map, prefix + "SupportInternational", this.SupportInternational);
        }
    }
}

