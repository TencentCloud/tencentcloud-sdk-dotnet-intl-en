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

namespace TencentCloud.Dayu.V20180709.Models
{
    using System.Collections.Generic;

    public class DescribeBaradDataRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Anti-DDoS service type. `bgpip`: Anti-DDoS Advanced; `net`: Anti-DDoS Ultimate
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Business")]
        public string Business{ get; set; }

        /// <summary>
        /// Anti-DDoS instance ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// Metric name. Valid values:
        /// connum: number of active TCP connections;
        /// new_conn: number of new TCP connections;
        /// inactive_conn: number of inactive connections;
        /// intraffic: inbound traffic;
        /// outtraffic: outbound traffic;
        /// alltraffic: sum of inbound and outbound traffic;
        /// inpkg: inbound packet rate;
        /// outpkg: outbound packet rate;
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricName")]
        public string MetricName{ get; set; }

        /// <summary>
        /// Statistical time granularity in seconds (300: 5-minute, 3600: hourly, 86400: daily)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Period")]
        public ulong? Period{ get; set; }

        /// <summary>
        /// Statistics start time. The second part is kept at 0, and the minute part is a multiple of 5
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// Statistics end time. The second part is kept at 0, and the minute part is a multiple of 5
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// Statistical method. Valid values:
        /// max: maximum value;
        /// min: minimum value;
        /// avg: average;
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Statistics")]
        public string Statistics{ get; set; }

        /// <summary>
        /// Protocol port array
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtocolPort")]
        public ProtocolPort[] ProtocolPort{ get; set; }

        /// <summary>
        /// Resource instance IP, which is required only if `Business` is `net` (Anti-DDoS Ultimate), because an Anti-DDoS Ultimate instance has multiple IPs;
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ip")]
        public string Ip{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Business", this.Business);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "MetricName", this.MetricName);
            this.SetParamSimple(map, prefix + "Period", this.Period);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "Statistics", this.Statistics);
            this.SetParamArrayObj(map, prefix + "ProtocolPort.", this.ProtocolPort);
            this.SetParamSimple(map, prefix + "Ip", this.Ip);
        }
    }
}

