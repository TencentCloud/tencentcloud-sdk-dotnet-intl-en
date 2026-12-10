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

    public class DescribeAppReportDetailedData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Number of active devices.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveDeviceNum")]
        public long? ActiveDeviceNum{ get; set; }

        /// <summary>
        /// <p>Number of valid ad impressions.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdEffectiveShowNum")]
        public string AdEffectiveShowNum{ get; set; }

        /// <summary>
        /// <p>Estimated ad earnings.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdEstimatedIncome")]
        public string AdEstimatedIncome{ get; set; }

        /// <summary>
        /// <p>Start date of the data to query.</p><p>Format: YYYYMMDD.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataTime")]
        public string DataTime{ get; set; }

        /// <summary>
        /// <p>Average usage duration per user of mini games.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNGAvgDuration")]
        public string MNGAvgDuration{ get; set; }

        /// <summary>
        /// <p>Number of mini game launches.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNGOpenNum")]
        public long? MNGOpenNum{ get; set; }

        /// <summary>
        /// <p>Average usage duration per user of mini programs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPAvgDuration")]
        public string MNPAvgDuration{ get; set; }

        /// <summary>
        /// <p>Number of mini program launches.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPOpenNum")]
        public long? MNPOpenNum{ get; set; }

        /// <summary>
        /// <p>Number of new devices.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewDeviceNum")]
        public long? NewDeviceNum{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ActiveDeviceNum", this.ActiveDeviceNum);
            this.SetParamSimple(map, prefix + "AdEffectiveShowNum", this.AdEffectiveShowNum);
            this.SetParamSimple(map, prefix + "AdEstimatedIncome", this.AdEstimatedIncome);
            this.SetParamSimple(map, prefix + "DataTime", this.DataTime);
            this.SetParamSimple(map, prefix + "MNGAvgDuration", this.MNGAvgDuration);
            this.SetParamSimple(map, prefix + "MNGOpenNum", this.MNGOpenNum);
            this.SetParamSimple(map, prefix + "MNPAvgDuration", this.MNPAvgDuration);
            this.SetParamSimple(map, prefix + "MNPOpenNum", this.MNPOpenNum);
            this.SetParamSimple(map, prefix + "NewDeviceNum", this.NewDeviceNum);
        }
    }
}

