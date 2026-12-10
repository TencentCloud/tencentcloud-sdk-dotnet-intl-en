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

    public class DescribeAppReportOverviewTrendChartRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Report ID.</p><p>Valid value: mnp_data_analysis.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReportId")]
        public string ReportId{ get; set; }

        /// <summary>
        /// <p>IDs of the metrics to query.</p><p>Valid values:</p><ul><li>app_overview_mau: Number of monthly active users (MAU)</li><li>app_overview_mnp_num: Number of created mini programs and mini games</li><li>app_overview_online_mnp_num: Number of released mini programs and mini games</li></ul><p>You can specify only one value per request.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexIds")]
        public string[] IndexIds{ get; set; }

        /// <summary>
        /// <p>Data query parameters. You must Base64-encode this parameter before passing it.</p><p>Example before Base64 encoding: {&quot;MNPEngineType&quot;:100,&quot;DataType&quot;:1}</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryData")]
        public string QueryData{ get; set; }

        /// <summary>
        /// <p>Superapp ID.</p><p>You can specify only one superapp ID per request.</p>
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

