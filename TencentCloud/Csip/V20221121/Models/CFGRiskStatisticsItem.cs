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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class CFGRiskStatisticsItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Total number of risks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalRiskCount")]
        public ulong? TotalRiskCount{ get; set; }

        /// <summary>
        /// <p>Number of newly-added risks in the past 7 days</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskAddCount")]
        public ulong? RiskAddCount{ get; set; }

        /// <summary>
        /// <p>All cloud resource configuration risk items to be fixed</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckViewCount")]
        public ulong? CheckViewCount{ get; set; }

        /// <summary>
        /// <p>High priority risk to be fixed</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighPriorityRiskCount")]
        public ulong? HighPriorityRiskCount{ get; set; }

        /// <summary>
        /// <p>Newly-added pending repair items in the last 7 days</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckViewAddCount")]
        public ulong? CheckViewAddCount{ get; set; }

        /// <summary>
        /// <p>All cloud resource configuration risk items to be fixed, with high priority first</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighPriorityCheckViewCount")]
        public ulong? HighPriorityCheckViewCount{ get; set; }

        /// <summary>
        /// <p>Display quantity from the asset perspective</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetViewCount")]
        public ulong? AssetViewCount{ get; set; }

        /// <summary>
        /// <p>Number of newly-added assets to be fixed in the last 7 days</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetViewAddCount")]
        public ulong? AssetViewAddCount{ get; set; }

        /// <summary>
        /// <p>Display quantity from asset perspective, number of high-priority fixes</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighPriorityAssetViewCount")]
        public ulong? HighPriorityAssetViewCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TotalRiskCount", this.TotalRiskCount);
            this.SetParamSimple(map, prefix + "RiskAddCount", this.RiskAddCount);
            this.SetParamSimple(map, prefix + "CheckViewCount", this.CheckViewCount);
            this.SetParamSimple(map, prefix + "HighPriorityRiskCount", this.HighPriorityRiskCount);
            this.SetParamSimple(map, prefix + "CheckViewAddCount", this.CheckViewAddCount);
            this.SetParamSimple(map, prefix + "HighPriorityCheckViewCount", this.HighPriorityCheckViewCount);
            this.SetParamSimple(map, prefix + "AssetViewCount", this.AssetViewCount);
            this.SetParamSimple(map, prefix + "AssetViewAddCount", this.AssetViewAddCount);
            this.SetParamSimple(map, prefix + "HighPriorityAssetViewCount", this.HighPriorityAssetViewCount);
        }
    }
}

