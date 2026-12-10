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

    public class MAUDetailData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Date.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataTime")]
        public string DataTime{ get; set; }

        /// <summary>
        /// Mini program name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPName")]
        public string MNPName{ get; set; }

        /// <summary>
        /// Mini program category.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPType")]
        public string MNPType{ get; set; }

        /// <summary>
        /// Estimated revenue.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EstimatedEarnings")]
        public string EstimatedEarnings{ get; set; }

        /// <summary>
        /// Number of requests.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestsNumber")]
        public long? RequestsNumber{ get; set; }

        /// <summary>
        /// Number of impressions.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Impressions")]
        public long? Impressions{ get; set; }

        /// <summary>
        /// eCPM (effective cost per mille).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ECPM")]
        public string ECPM{ get; set; }

        /// <summary>
        /// Number of taps.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClicksNumber")]
        public long? ClicksNumber{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "DataTime", this.DataTime);
            this.SetParamSimple(map, prefix + "MNPName", this.MNPName);
            this.SetParamSimple(map, prefix + "MNPType", this.MNPType);
            this.SetParamSimple(map, prefix + "EstimatedEarnings", this.EstimatedEarnings);
            this.SetParamSimple(map, prefix + "RequestsNumber", this.RequestsNumber);
            this.SetParamSimple(map, prefix + "Impressions", this.Impressions);
            this.SetParamSimple(map, prefix + "ECPM", this.ECPM);
            this.SetParamSimple(map, prefix + "ClicksNumber", this.ClicksNumber);
        }
    }
}

