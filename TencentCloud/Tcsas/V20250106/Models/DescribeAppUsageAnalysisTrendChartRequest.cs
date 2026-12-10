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

    public class DescribeAppUsageAnalysisTrendChartRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Report ID.</p><p>Set this parameter to mnp_data_analysis.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportId")]
        public string ReportId{ get; set; }

        /// <summary>
        /// <p>IDs of the metrics to query.</p><p>Valid values:</p><ul><li>app_active_device_num_v2: Number of active devices</li><li>app_new_device_num_v2: Number of new devices</li><li>app_open_num: Number of mini program and mini game launches</li><li>app_avg_user_visit_duration: Average usage duration per user</li></ul><p>You can specify only one metric ID per request.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexIds")]
        public string[] IndexIds{ get; set; }

        /// <summary>
        /// <p>Query conditions. Convert the query conditions from JSON format to a Base64-encoded string before you pass them in.</p><p>Example of the query conditions before Base64 encoding: {&quot;BeginDate&quot;:&quot;20261027&quot;,&quot;EndDate&quot;:&quot;20261102&quot;,&quot;MNPEngineType&quot;:100,&quot;DataType&quot;:1}</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryData")]
        public string QueryData{ get; set; }

        /// <summary>
        /// <p>Superapp IDs.</p><p>You can specify only one superapp ID per request.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationIds")]
        public string[] ApplicationIds{ get; set; }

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
            this.SetParamSimple(map, prefix + "ReportId", this.ReportId);
            this.SetParamArraySimple(map, prefix + "IndexIds.", this.IndexIds);
            this.SetParamSimple(map, prefix + "QueryData", this.QueryData);
            this.SetParamArraySimple(map, prefix + "ApplicationIds.", this.ApplicationIds);
            this.SetParamSimple(map, prefix + "PlatformId", this.PlatformId);
        }
    }
}

