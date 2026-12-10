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

namespace TencentCloud.Gaap.V20180529.Models
{
    using System.Collections.Generic;

    public class DescribeProxyGroupStatisticsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Connection group ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// Start time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// End time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public string EndTime{ get; set; }

        /// <summary>
        /// Statistical metric name list. Values: InBandwidth (inbound bandwidth); OutBandwidth (outbound bandwidth); Concurrent (concurrence); InPackets (inbound packets); OutPackets (outbound packets).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricNames")]
        public string[] MetricNames{ get; set; }

        /// <summary>
        /// Monitoring granularity (in seconds). Valid values: 60s, 300s, 3,600s, 86,400s.
        /// Time range: ≤ 1 day. Supported minimum granularity: 60 seconds;
        /// Time range: ≤ 7 days. Supported minimum granularity: 3,600 seconds;
        /// Time range: ≤ 30 days. Supported minimum granularity: 86,400 seconds;
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Granularity")]
        public ulong? Granularity{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamArraySimple(map, prefix + "MetricNames.", this.MetricNames);
            this.SetParamSimple(map, prefix + "Granularity", this.Granularity);
        }
    }
}

