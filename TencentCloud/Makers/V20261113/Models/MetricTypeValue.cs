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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class MetricTypeValue : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Metric name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricName")]
        public string MetricName{ get; set; }

        /// <summary>
        /// <p>Cumulative value over the interval.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sum")]
        public float? Sum{ get; set; }

        /// <summary>
        /// <p>Maximum value over the interval.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Max")]
        public float? Max{ get; set; }

        /// <summary>
        /// <p>Average value over the interval.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Avg")]
        public float? Avg{ get; set; }

        /// <summary>
        /// <p>Time series data points.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Detail")]
        public TimingDetail[] Detail{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MetricName", this.MetricName);
            this.SetParamSimple(map, prefix + "Sum", this.Sum);
            this.SetParamSimple(map, prefix + "Max", this.Max);
            this.SetParamSimple(map, prefix + "Avg", this.Avg);
            this.SetParamArrayObj(map, prefix + "Detail.", this.Detail);
        }
    }
}

