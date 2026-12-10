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

namespace TencentCloud.Dcdb.V20180411.Models
{
    using System.Collections.Generic;

    public class ShardBriefInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Shard serial ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShardSerialId")]
        public string ShardSerialId{ get; set; }

        /// <summary>
        /// Shard ID, such as shard-7vg1o339.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShardInstanceId")]
        public string ShardInstanceId{ get; set; }

        /// <summary>
        /// Shard running status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// Description of shard running status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StatusDesc")]
        public string StatusDesc{ get; set; }

        /// <summary>
        /// Shard creation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Shard memory size in GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public long? Memory{ get; set; }

        /// <summary>
        /// Shard disk size in GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Storage")]
        public long? Storage{ get; set; }

        /// <summary>
        /// Log disk space size of a shard in GB
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogDisk")]
        public long? LogDisk{ get; set; }

        /// <summary>
        /// Number of shard nodes
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeCount")]
        public long? NodeCount{ get; set; }

        /// <summary>
        /// Disk space utilization of a shard
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageUsage")]
        public float? StorageUsage{ get; set; }

        /// <summary>
        /// Version information of the shard proxy
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProxyVersion")]
        public string ProxyVersion{ get; set; }

        /// <summary>
        /// Source AZ of a shard
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShardMasterZone")]
        public string ShardMasterZone{ get; set; }

        /// <summary>
        /// Replica AZ of a shard
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShardSlaveZones")]
        public string[] ShardSlaveZones{ get; set; }

        /// <summary>
        /// Number of CPU cores
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public long? Cpu{ get; set; }

        /// <summary>
        /// Node information
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodesInfo")]
        public NodeInfo[] NodesInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ShardSerialId", this.ShardSerialId);
            this.SetParamSimple(map, prefix + "ShardInstanceId", this.ShardInstanceId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "StatusDesc", this.StatusDesc);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "Storage", this.Storage);
            this.SetParamSimple(map, prefix + "LogDisk", this.LogDisk);
            this.SetParamSimple(map, prefix + "NodeCount", this.NodeCount);
            this.SetParamSimple(map, prefix + "StorageUsage", this.StorageUsage);
            this.SetParamSimple(map, prefix + "ProxyVersion", this.ProxyVersion);
            this.SetParamSimple(map, prefix + "ShardMasterZone", this.ShardMasterZone);
            this.SetParamArraySimple(map, prefix + "ShardSlaveZones.", this.ShardSlaveZones);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamArrayObj(map, prefix + "NodesInfo.", this.NodesInfo);
        }
    }
}

