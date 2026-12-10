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

namespace TencentCloud.Wedata.V20250806.Models
{
    using System.Collections.Generic;

    public class MetricData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Metric name
        /// 
        /// -ConcurrencyUsage --- concurrency usage rate.
        /// -CpuCoreUsage --- cpu utilization.
        /// -CpuLoad --- cpu load.
        /// -DevelopQueueTask --- number of tasks in the queue.
        /// -Number of running develop tasks.
        /// -DevelopSchedulingTask --- number of development tasks being scheduled.
        /// -DiskUsage --- disk usage.
        /// -DiskUsed --- disk used amount.
        /// -MaximumConcurrency --- maximum concurrency.
        /// -MemoryLoad --- memory load.
        /// -MemoryUsage --- memory usage.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetricName")]
        public string MetricName{ get; set; }

        /// <summary>
        /// Current value.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SnapshotValue")]
        public ulong? SnapshotValue{ get; set; }

        /// <summary>
        /// Metric trend.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrendList")]
        public TrendData[] TrendList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MetricName", this.MetricName);
            this.SetParamSimple(map, prefix + "SnapshotValue", this.SnapshotValue);
            this.SetParamArrayObj(map, prefix + "TrendList.", this.TrendList);
        }
    }
}

