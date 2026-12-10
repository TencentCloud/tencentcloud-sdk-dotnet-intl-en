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

namespace TencentCloud.Pts.V20210728.Models
{
    using System.Collections.Generic;

    public class MetricInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Metric name in backend.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metric")]
        public string Metric{ get; set; }

        /// <summary>
        /// Metric name displayed in frontend.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Alias")]
        public string Alias{ get; set; }

        /// <summary>
        /// Metric description.
        /// 
        /// Note: This field may return null, indicating that no valid value is found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// Metric type.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricType")]
        public string MetricType{ get; set; }

        /// <summary>
        /// Default metric unit.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Unit")]
        public string Unit{ get; set; }

        /// <summary>
        /// Aggregation functions supported by the metric.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Aggregations")]
        public AggregationLegend[] Aggregations{ get; set; }

        /// <summary>
        /// Whether it is an internal metric, internal metrics cannot be freely selected by users on the frontend.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InnerMetric")]
        public bool? InnerMetric{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Metric", this.Metric);
            this.SetParamSimple(map, prefix + "Alias", this.Alias);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "MetricType", this.MetricType);
            this.SetParamSimple(map, prefix + "Unit", this.Unit);
            this.SetParamArrayObj(map, prefix + "Aggregations.", this.Aggregations);
            this.SetParamSimple(map, prefix + "InnerMetric", this.InnerMetric);
        }
    }
}

