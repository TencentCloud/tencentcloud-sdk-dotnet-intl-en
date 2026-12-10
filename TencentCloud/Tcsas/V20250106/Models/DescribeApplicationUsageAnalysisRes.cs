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

    public class DescribeApplicationUsageAnalysisRes : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Number of active users.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveUsers")]
        public long? ActiveUsers{ get; set; }

        /// <summary>
        /// <p>Number of new devices.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewUsers")]
        public long? NewUsers{ get; set; }

        /// <summary>
        /// <p>Number of mini program launches.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartsNums")]
        public long? StartsNums{ get; set; }

        /// <summary>
        /// <p>Average usage duration per user.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvgUsageDuration")]
        public string AvgUsageDuration{ get; set; }

        /// <summary>
        /// <p>Number of valid ad impressions.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvertImpressions")]
        public long? AdvertImpressions{ get; set; }

        /// <summary>
        /// <p>Estimated ad earnings.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvertEstimatedEarnings")]
        public string AdvertEstimatedEarnings{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ActiveUsers", this.ActiveUsers);
            this.SetParamSimple(map, prefix + "NewUsers", this.NewUsers);
            this.SetParamSimple(map, prefix + "StartsNums", this.StartsNums);
            this.SetParamSimple(map, prefix + "AvgUsageDuration", this.AvgUsageDuration);
            this.SetParamSimple(map, prefix + "AdvertImpressions", this.AdvertImpressions);
            this.SetParamSimple(map, prefix + "AdvertEstimatedEarnings", this.AdvertEstimatedEarnings);
        }
    }
}

