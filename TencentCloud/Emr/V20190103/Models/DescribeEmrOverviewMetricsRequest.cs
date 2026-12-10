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

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class DescribeEmrOverviewMetricsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// End time.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("End")]
        public long? End{ get; set; }

        /// <summary>
        /// Metric name. Valid values: NODE.CPU (average CPU utilization and number of cores of the node), NODE.CPU.SLHBASE (average CPU utilization and total number of CPU cores of the Serverless instance), and HDFS.NN.CAPACITY (storage capacity utilization and total capacity).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Metric")]
        public string Metric{ get; set; }

        /// <summary>
        /// Cluster ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Granularity, for example, 30s-max, 1m-max, and 1h-max.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Downsample")]
        public string Downsample{ get; set; }

        /// <summary>
        /// Start time, which is not required for pie charts.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Start")]
        public long? Start{ get; set; }

        /// <summary>
        /// Aggregation method, which is reserved for scale-out purposes. Currently, this parameter does not need to be passed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Aggregator")]
        public string Aggregator{ get; set; }

        /// <summary>
        /// Specific type of metrics to be queried, for example, "{"type":"CapacityTotal|CapacityRemaining"}".
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public string Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "End", this.End);
            this.SetParamSimple(map, prefix + "Metric", this.Metric);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Downsample", this.Downsample);
            this.SetParamSimple(map, prefix + "Start", this.Start);
            this.SetParamSimple(map, prefix + "Aggregator", this.Aggregator);
            this.SetParamSimple(map, prefix + "Tags", this.Tags);
        }
    }
}

