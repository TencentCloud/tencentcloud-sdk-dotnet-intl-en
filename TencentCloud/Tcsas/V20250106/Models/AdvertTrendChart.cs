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

    public class AdvertTrendChart : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Number of ad clicks.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClicksNumber")]
        public AnalysisDataData[] ClicksNumber{ get; set; }

        /// <summary>
        /// <p>Effective cost per mille (eCPM), which is the estimated earnings per 1,000 ad impressions.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ECPM")]
        public AnalysisDataData[] ECPM{ get; set; }

        /// <summary>
        /// <p>Estimated earnings.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EstimatedEarnings")]
        public AnalysisDataData[] EstimatedEarnings{ get; set; }

        /// <summary>
        /// <p>Number of ad impressions.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Impressions")]
        public AnalysisDataData[] Impressions{ get; set; }

        /// <summary>
        /// <p>Number of ad requests.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestsNumber")]
        public AnalysisDataData[] RequestsNumber{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "ClicksNumber.", this.ClicksNumber);
            this.SetParamArrayObj(map, prefix + "ECPM.", this.ECPM);
            this.SetParamArrayObj(map, prefix + "EstimatedEarnings.", this.EstimatedEarnings);
            this.SetParamArrayObj(map, prefix + "Impressions.", this.Impressions);
            this.SetParamArrayObj(map, prefix + "RequestsNumber.", this.RequestsNumber);
        }
    }
}

