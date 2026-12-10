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

    public class CosOverview : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Total number of assets</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetCount")]
        public long? AssetCount{ get; set; }

        /// <summary>
        /// <p>Number of assets that need to be processed immediately</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmAssetCount")]
        public long? AlarmAssetCount{ get; set; }

        /// <summary>
        /// <p>Number of assets to be hardened</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskAssetCount")]
        public long? RiskAssetCount{ get; set; }

        /// <summary>
        /// <p>Total number of alarms</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmCount")]
        public long? AlarmCount{ get; set; }

        /// <summary>
        /// <p>Total number of new alarms on the day</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncrementAlarmCount")]
        public long? IncrementAlarmCount{ get; set; }

        /// <summary>
        /// <p>Total number of risks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskCount")]
        public long? RiskCount{ get; set; }

        /// <summary>
        /// <p>Total number of new alarms on the day</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncrementRiskCount")]
        public long? IncrementRiskCount{ get; set; }

        /// <summary>
        /// <p>Risk top details</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskTop")]
        public CosRiskInfo[] RiskTop{ get; set; }

        /// <summary>
        /// <p>top alarm risks</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmTop")]
        public CosRiskInfo[] AlarmTop{ get; set; }

        /// <summary>
        /// <p>Number of high-level sensitive files</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighLevelSensitiveFileCount")]
        public long? HighLevelSensitiveFileCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AssetCount", this.AssetCount);
            this.SetParamSimple(map, prefix + "AlarmAssetCount", this.AlarmAssetCount);
            this.SetParamSimple(map, prefix + "RiskAssetCount", this.RiskAssetCount);
            this.SetParamSimple(map, prefix + "AlarmCount", this.AlarmCount);
            this.SetParamSimple(map, prefix + "IncrementAlarmCount", this.IncrementAlarmCount);
            this.SetParamSimple(map, prefix + "RiskCount", this.RiskCount);
            this.SetParamSimple(map, prefix + "IncrementRiskCount", this.IncrementRiskCount);
            this.SetParamArrayObj(map, prefix + "RiskTop.", this.RiskTop);
            this.SetParamArrayObj(map, prefix + "AlarmTop.", this.AlarmTop);
            this.SetParamSimple(map, prefix + "HighLevelSensitiveFileCount", this.HighLevelSensitiveFileCount);
        }
    }
}

