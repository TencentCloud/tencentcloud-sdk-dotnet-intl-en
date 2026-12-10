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

namespace TencentCloud.Ckafka.V20190819.Models
{
    using System.Collections.Generic;

    public class ConsumerGroupResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Number of eligible consumer groups
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// Topic list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicList")]
        public ConsumerGroupTopic[] TopicList{ get; set; }

        /// <summary>
        /// Specifies the consumption group List.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupList")]
        public ConsumerGroup[] GroupList{ get; set; }

        /// <summary>
        /// Total number of partitions.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalPartition")]
        public long? TotalPartition{ get; set; }

        /// <summary>
        /// Monitored partition list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PartitionListForMonitor")]
        public Partition[] PartitionListForMonitor{ get; set; }

        /// <summary>
        /// Total number of topics.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalTopic")]
        public long? TotalTopic{ get; set; }

        /// <summary>
        /// Monitored topic list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicListForMonitor")]
        public ConsumerGroupTopic[] TopicListForMonitor{ get; set; }

        /// <summary>
        /// Monitored group list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupListForMonitor")]
        public Group[] GroupListForMonitor{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamArrayObj(map, prefix + "TopicList.", this.TopicList);
            this.SetParamArrayObj(map, prefix + "GroupList.", this.GroupList);
            this.SetParamSimple(map, prefix + "TotalPartition", this.TotalPartition);
            this.SetParamArrayObj(map, prefix + "PartitionListForMonitor.", this.PartitionListForMonitor);
            this.SetParamSimple(map, prefix + "TotalTopic", this.TotalTopic);
            this.SetParamArrayObj(map, prefix + "TopicListForMonitor.", this.TopicListForMonitor);
            this.SetParamArrayObj(map, prefix + "GroupListForMonitor.", this.GroupListForMonitor);
        }
    }
}

