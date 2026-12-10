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

namespace TencentCloud.Tcsas.V20250106.Models
{
    using System.Collections.Generic;

    public class DescribeApplicationUsageAnalysisRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Superapp ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationID")]
        public string ApplicationID{ get; set; }

        /// <summary>
        /// <p>Start date of the data to query.</p><p>Format: YYYYMMDD.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartDate")]
        public string StartDate{ get; set; }

        /// <summary>
        /// <p>End date of the data to query.</p><p>Format: YYYYMMDD.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndDate")]
        public string EndDate{ get; set; }

        /// <summary>
        /// <p>Mini program or mini game type.</p><p>Valid values:</p><ul><li>0: Mini program</li><li>1: Mini game</li><li>100: All.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPEngineType")]
        public long? MNPEngineType{ get; set; }

        /// <summary>
        /// <p>Data type.</p><p>Valid values:</p><ul><li>1: Production data</li><li>0: Non-production data.</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataType")]
        public long? DataType{ get; set; }

        /// <summary>
        /// <p>Type of the ad units to query.</p><p>Valid values:</p><ul><li>1: Banner ad</li><li>2: Rewarded ad</li></ul><p>If you pass an empty string, data of all ad unit types is queried by default.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdUnitType")]
        public string AdUnitType{ get; set; }

        /// <summary>
        /// <p>Platform ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlatformId")]
        public string PlatformId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApplicationID", this.ApplicationID);
            this.SetParamSimple(map, prefix + "StartDate", this.StartDate);
            this.SetParamSimple(map, prefix + "EndDate", this.EndDate);
            this.SetParamSimple(map, prefix + "MNPEngineType", this.MNPEngineType);
            this.SetParamSimple(map, prefix + "DataType", this.DataType);
            this.SetParamSimple(map, prefix + "AdUnitType", this.AdUnitType);
            this.SetParamSimple(map, prefix + "PlatformId", this.PlatformId);
        }
    }
}

