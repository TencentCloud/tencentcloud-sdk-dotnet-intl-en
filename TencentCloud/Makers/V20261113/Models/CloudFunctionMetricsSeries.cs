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

    public class CloudFunctionMetricsSeries : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Invocation count time series</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestCount")]
        public CloudFunctionRequestCountPoint[] RequestCount{ get; set; }

        /// <summary>
        /// <p>Execution duration (ms) time series</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public CloudFunctionMaxAvgPoint[] Duration{ get; set; }

        /// <summary>
        /// <p>Memory usage time series</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemUsage")]
        public CloudFunctionMaxAvgPoint[] MemUsage{ get; set; }

        /// <summary>
        /// <p>Resource usage time series</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemDuration")]
        public CloudFunctionMemDurationPoint[] MemDuration{ get; set; }

        /// <summary>
        /// <p>Status code distribution time series</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusCode")]
        public CloudFunctionStatusCodePoint[] StatusCode{ get; set; }

        /// <summary>
        /// <p>Top list of request paths</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PathTop")]
        public CloudFunctionPathTopItem[] PathTop{ get; set; }

        /// <summary>
        /// <p>Error rate time series</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrorRate")]
        public CloudFunctionErrorRatePoint[] ErrorRate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "RequestCount.", this.RequestCount);
            this.SetParamArrayObj(map, prefix + "Duration.", this.Duration);
            this.SetParamArrayObj(map, prefix + "MemUsage.", this.MemUsage);
            this.SetParamArrayObj(map, prefix + "MemDuration.", this.MemDuration);
            this.SetParamArrayObj(map, prefix + "StatusCode.", this.StatusCode);
            this.SetParamArrayObj(map, prefix + "PathTop.", this.PathTop);
            this.SetParamArrayObj(map, prefix + "ErrorRate.", this.ErrorRate);
        }
    }
}

