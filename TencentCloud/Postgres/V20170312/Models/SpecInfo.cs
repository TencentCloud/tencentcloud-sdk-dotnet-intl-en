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

    public class SpecInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Region abbreviation, which corresponds to the `Region` field of `RegionSet`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// AZ abbreviate, which corresponds to the `Zone` field of `ZoneSet`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }

        /// <summary>
        /// Specification details list
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecItemInfoList")]
        public SpecItemInfo[] SpecItemInfoList{ get; set; }

        /// <summary>
        /// Specifies the region that supports KMS.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportKMSRegions")]
        public string[] SupportKMSRegions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
            this.SetParamArrayObj(map, prefix + "SpecItemInfoList.", this.SpecItemInfoList);
            this.SetParamArraySimple(map, prefix + "SupportKMSRegions.", this.SupportKMSRegions);
        }
    }
}

