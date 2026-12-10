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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class DescribePolicyConditionListMetric : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Metric configuration.
        /// Note: This field may return null, indicating that no valid value was found.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigManual")]
        public DescribePolicyConditionListConfigManual ConfigManual{ get; set; }

        /// <summary>
        /// Metric ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricId")]
        public long? MetricId{ get; set; }

        /// <summary>
        /// Metric name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricShowName")]
        public string MetricShowName{ get; set; }

        /// <summary>
        /// Metric unit.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricUnit")]
        public string MetricUnit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "ConfigManual.", this.ConfigManual);
            this.SetParamSimple(map, prefix + "MetricId", this.MetricId);
            this.SetParamSimple(map, prefix + "MetricShowName", this.MetricShowName);
            this.SetParamSimple(map, prefix + "MetricUnit", this.MetricUnit);
        }
    }
}

