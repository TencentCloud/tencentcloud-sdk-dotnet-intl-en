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

namespace TencentCloud.Mongodb.V20190725.Models
{
    using System.Collections.Generic;

    public class DescribeDBInstanceNodePropertyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Instance ID. Log in to the [TencentDB for MongoDB console](https://console.cloud.tencent.com/mongodb), and copy the instance ID from the instance list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Node ID. Log in to the [TencentDB for MongoDB console](https://console.cloud.tencent.com/mongodb), go to Node Management, and copy the node ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeIds")]
        public string[] NodeIds{ get; set; }

        /// <summary>
        /// Node role. Valid values:
        /// - PRIMARY: primary node.
        /// - SECONDARY: secondary node.
        /// - READONLY: read-only node.
        /// - ARBITER: arbitration node.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Roles")]
        public string[] Roles{ get; set; }

        /// <summary>
        /// Whether the node is a hidden node. Default value: false.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OnlyHidden")]
        public bool? OnlyHidden{ get; set; }

        /// <summary>
        /// Priority of the node for electing it as the new primary node. Value range: [0, 100]. A larger value indicates a higher priority.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Priority")]
        public long? Priority{ get; set; }

        /// <summary>
        /// Node voting right.- 1: The node has the right to vote.
        /// - 0: The node does not have the right to vote.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Votes")]
        public long? Votes{ get; set; }

        /// <summary>
        /// Node tag.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public NodeTag[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamArraySimple(map, prefix + "NodeIds.", this.NodeIds);
            this.SetParamArraySimple(map, prefix + "Roles.", this.Roles);
            this.SetParamSimple(map, prefix + "OnlyHidden", this.OnlyHidden);
            this.SetParamSimple(map, prefix + "Priority", this.Priority);
            this.SetParamSimple(map, prefix + "Votes", this.Votes);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

